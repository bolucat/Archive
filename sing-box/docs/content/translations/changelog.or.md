---
title: ପରିବର୍ତ୍ତନ ତାଲିକା
---

#### 1.15.0-beta.1

* IKEv2 କ୍ଲାଏଣ୍ଟ ଓ ସର୍ଭର ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* MASQUE କ୍ଲାଏଣ୍ଟର ଅନ୍ୟ ସିଷ୍ଟମ୍ ସହ କାମ କରିବାର କ୍ଷମତା ଉନ୍ନତ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ [IKEv2 କ୍ଲାଏଣ୍ଟ](/configuration/endpoint/ikev2-client/) ଓ [IKEv2 ସର୍ଭର](/configuration/endpoint/ikev2-server/) ଏଣ୍ଡପଏଣ୍ଟ IKEv2/IPsec VPN ସମର୍ଥନ ଦିଅନ୍ତି। ନୂଆ [IKEv2 DNS ସର୍ଭର](/configuration/dns/server/ikev2/) VPN ସର୍ଭର ଦେଇଥିବା DNS ସେଟିଂସ୍ ବ୍ୟବହାର କରେ।

**2**:

ଅଧିକ ସର୍ଭର ସହ ସୁସଙ୍ଗତ ହେବା ପାଇଁ [MASQUE କ୍ଲାଏଣ୍ଟ](/configuration/endpoint/masque-client/) ଏବେ ସ୍ଥିର ଟନେଲ୍ ଠିକଣା ଓ ନୂଆ ପ୍ରୋଟୋକଲ୍ ବିକଳ୍ପ ସମର୍ଥନ କରେ।

#### 1.15.0-alpha.18

* Tailscale ଏଣ୍ଡପଏଣ୍ଟର ପୁନଃପ୍ରାମାଣୀକରଣ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଆପଣ ଏବେ ଲଗ୍ ଆଉଟ୍ ନକରି ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ, Dashboard କିମ୍ବା `sing-box api tailscale reauthenticate` ମାଧ୍ୟମରେ [Tailscale](/configuration/endpoint/tailscale/) ଏଣ୍ଡପଏଣ୍ଟର ପୁନଃପ୍ରାମାଣୀକରଣ କରିପାରିବେ।

#### 1.14.9

* iOS/tvOS: App Store ବିଲ୍ଡରେ `tun.loopback_address` କୁ ଗ୍ରହଣ କରାଯାଏ ନାହିଁ
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.15.0-alpha.17

* tailscale ର ସଂସ୍କରଣ v1.106.3 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.8

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.15.0-alpha.16

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.7

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.15.0-alpha.15

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.6

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.15.0-alpha.14

* go1.25 ପାଇଁ ସମର୍ଥନ ବନ୍ଦ କରାଯାଇଛି **1**
* Linux ଡେସ୍କଟପ୍ କ୍ଲାଏଣ୍ଟ ପ୍ୟାକେଜ୍ ଓ CLI ପ୍ୟାକେଜ୍ ମଧ୍ୟରେ ଥିବା ଦ୍ୱନ୍ଦ୍ୱ ସମାଧାନ କରାଯାଇଛି **2**
* quic-go ର ସଂସ୍କରଣ v0.66.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* tailscale ର ସଂସ୍କରଣ v1.106.1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ରକ୍ଷଣାବେକ୍ଷଣରେ ଅସୁବିଧା ଯୋଗୁଁ sing-box 1.15.0 କୁ କମ୍ପାଇଲ୍ କରିବା ପାଇଁ ଅତି କମ୍‌ରେ Go 1.26.11 ଆବଶ୍ୟକ।

**2**:

Linux [ଡେସ୍କଟପ୍ କ୍ଲାଏଣ୍ଟ](/clients/desktop/) (`SFL`) ପ୍ୟାକେଜ୍‌ର ନାମ `sing-box` ରୁ `sfl` କୁ ବଦଳାଯାଇଛି ଏବଂ ଏହା ଆଉ `/usr/bin/sing-box` ଇନଷ୍ଟଲ୍ କରେ ନାହିଁ। ବର୍ତ୍ତମାନର SFL ବ୍ୟବହାରକାରୀମାନେ ନୂଆ ପ୍ୟାକେଜ୍ ଇନଷ୍ଟଲ୍ କରିବା ପୂର୍ବରୁ ଥରେ ପୁରୁଣା `sing-box` ପ୍ୟାକେଜ୍ ହଟାଇବାକୁ ହେବ (`/var/lib/sing-box-daemon` ରେ ଥିବା ଡିମନ୍ ଡାଟା ସୁରକ୍ଷିତ ରହିବ)।

#### 1.14.5

* NaiveProxy ର ସଂସ୍କରଣ 154.0.8037.49-2 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* Linux ଡେସ୍କଟପ୍ କ୍ଲାଏଣ୍ଟ ପ୍ୟାକେଜ୍ ଓ CLI ପ୍ୟାକେଜ୍ ମଧ୍ୟରେ ଥିବା ଦ୍ୱନ୍ଦ୍ୱ ସମାଧାନ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

Linux [ଡେସ୍କଟପ୍ କ୍ଲାଏଣ୍ଟ](/clients/desktop/) (`SFL`) ପ୍ୟାକେଜ୍‌ର ନାମ `sing-box` ରୁ `sfl` କୁ ବଦଳାଯାଇଛି ଏବଂ ଏହା ଆଉ `/usr/bin/sing-box` ଇନଷ୍ଟଲ୍ କରେ ନାହିଁ। ବର୍ତ୍ତମାନର SFL ବ୍ୟବହାରକାରୀମାନେ ନୂଆ ପ୍ୟାକେଜ୍ ଇନଷ୍ଟଲ୍ କରିବା ପୂର୍ବରୁ ଥରେ ପୁରୁଣା `sing-box` ପ୍ୟାକେଜ୍ ହଟାଇବାକୁ ହେବ (`/var/lib/sing-box-daemon` ରେ ଥିବା ଡିମନ୍ ଡାଟା ସୁରକ୍ଷିତ ରହିବ)।

#### 1.15.0-alpha.13

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.4

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.15.0-alpha.12

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.15.0-alpha.11

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.3

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.15.0-alpha.10

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.15.0-alpha.9

* NaiveProxy ର ସଂସ୍କରଣ 154.0.8037.49-2 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.15.0-alpha.8

* `dns_server_address` ଓ `dns_search_domain` ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

DNS ସର୍ଭରଗୁଡ଼ିକ ସିଷ୍ଟମ୍, DHCP କିମ୍ବା VPN ରୁ ପାଉଥିବା ସର୍ଭର ଠିକଣା ଓ ସନ୍ଧାନ ଡୋମେନ୍ ମେଳାନ୍ତୁ।

[ରୁଟ୍ ନିୟମ](/configuration/route/rule/#dns_server_address) ଓ [DNS ନିୟମ](/configuration/dns/rule/#dns_server_address) ଦେଖନ୍ତୁ।

#### 1.14.2

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.15.0-alpha.7

* MASQUE କ୍ଲାଏଣ୍ଟ ଓ ସର୍ଭର ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* HTTP ପ୍ରକ୍ସିରେ HTTP/2, HTTP/3 ଓ UDP ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* TLS ପାଇଁ ସମ୍ପୂର୍ଣ୍ଣ ସାର୍ଟିଫିକେଟ୍ ପିନିଂ ଯୋଗ କରାଯାଇଛି **3**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ [MASQUE କ୍ଲାଏଣ୍ଟ](/configuration/endpoint/masque-client/) ଓ [MASQUE ସର୍ଭର](/configuration/endpoint/masque-server/) ଏଣ୍ଡପଏଣ୍ଟ HTTP ଉପରେ IP ପ୍ରକ୍ସି ସୁବିଧା (CONNECT-IP) ଦିଅନ୍ତି। ଏଗୁଡ଼ିକ HTTP/1.1, HTTP/2 ଓ HTTP/3, ଠିକଣା ଆବଣ୍ଟନ ଏବଂ ରୁଟ୍ ଘୋଷଣା ସମର୍ଥନ କରେ। ଏଗୁଡ଼ିକ ଆଭ୍ୟନ୍ତରୀଣ ନେଟୱର୍କ ଷ୍ଟ୍ୟାକ୍ କିମ୍ବା ସିଷ୍ଟମ୍ TUN ଇଣ୍ଟରଫେସ୍ ବ୍ୟବହାର କରିପାରେ।

**2**:

HTTP ପ୍ରକ୍ସିର କାର୍ଯ୍ୟାନ୍ୱୟନ ପୁଣି ଲେଖାଯାଇଛି। HTTP ଇନବାଉଣ୍ଡ ଓ ଆଉଟବାଉଣ୍ଡରେ HTTP/2, HTTP/3 ଏବଂ CONNECT-UDP ମାଧ୍ୟମରେ UDP ପ୍ରକ୍ସି ସୁବିଧା ଯୋଗ କରାଯାଇଛି।

HTTP ଆଉଟବାଉଣ୍ଡ ଏବେ ଡିଫଲ୍ଟ ଭାବରେ HTTP/2 ବ୍ୟବହାର କରେ ଏବଂ ଆବଶ୍ୟକ ହେଲେ ସ୍ୱୟଂଚାଳିତ ଭାବରେ HTTP/1.1 କୁ ଫେରିଯାଏ। `path` କିମ୍ବା `Host` ହେଡର୍ ବ୍ୟବହାର କରୁଥିବା କନଫିଗରେସନ୍‌ରେ HTTP/1.1 ବ୍ୟବହାର ଜାରି ରହିବ। `version` ବିକଳ୍ପ ମାଧ୍ୟମରେ HTTP/3 ସକ୍ରିୟ କରାଯାଇପାରିବ।

“MASQUE VPN” ସାଧାରଣତଃ CONNECT-IP କୁ ବୁଝାଏ। CONNECT ଓ CONNECT-UDP ର ମିଶ୍ରଣ HTTP ପ୍ରକ୍ସି ସୁବିଧାକୁ ଉନ୍ନତ କରେ, ତାହାକୁ “MASQUE VPN” କୁହାଯାଏ ନାହିଁ। IETF ରେ CONNECT-UDP ଓ CONNECT-IP କୁ ମିଳିତ ଭାବରେ [MASQUE](https://datatracker.ietf.org/wg/masque/about/) କୁହାଯାଏ। TCP ପ୍ରକ୍ସି ପାଇଁ ପାରମ୍ପରିକ CONNECT ପଦ୍ଧତି ନିଜେ MASQUE ପ୍ରୋଟୋକଲ୍ ନୁହେଁ।

[HTTP ଇନବାଉଣ୍ଡ](/configuration/inbound/http/) ଓ [HTTP ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/http/) ଦେଖନ୍ତୁ।

**3**:

ବର୍ତ୍ତମାନ ଥିବା ସାର୍ବଜନୀନ କୀ ପିନିଂ ବିକଳ୍ପ ସହିତ, ନୂଆ `certificate_sha256` ଓ `client_certificate_sha256` TLS ବିକଳ୍ପ ସମ୍ପୂର୍ଣ୍ଣ ସାର୍ଟିଫିକେଟ୍‌ର SHA-256 ହ୍ୟାଶ୍ ପିନ୍ କରନ୍ତି।

[TLS](/configuration/shared/tls/) ଦେଖନ୍ତୁ।

#### 1.15.0-alpha.6

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.15.0-alpha.5

* Tailcat ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[Tailcat](https://github.com/tailscale/tailcat) ହେଉଛି ନିୟନ୍ତ୍ରଣ ପ୍ଲେନ୍ ବିନା Tailscale ର ଡାଟା ପ୍ଲେନ୍। ଏଥିରେ NAT ଟ୍ରାଭର୍ସାଲ୍ ସହିତ DERP ମାଧ୍ୟମରେ ପଏଣ୍ଟ୍-ଟୁ-ପଏଣ୍ଟ୍ WireGuard ଟନେଲ୍ ଆରମ୍ଭ ହୁଏ।

[Tailcat ଇନବାଉଣ୍ଡ](/configuration/inbound/tailcat/) ଓ [Tailcat ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/tailcat/) ଦେଖନ୍ତୁ।

DERP ସେବା ନୂଆ `verify_client_inbound` ଓ `verify_client_key` ବିକଳ୍ପ ସାହାଯ୍ୟରେ Tailcat କ୍ଲାଏଣ୍ଟମାନଙ୍କୁ ଯାଞ୍ଚ କରିପାରେ। [DERP ସେବା](/configuration/service/derp/#verify_client_inbound) ଦେଖନ୍ତୁ।

#### 1.15.0-alpha.4

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.15.0-alpha.3

* ନୂଆ TCP/IP ଷ୍ଟ୍ୟାକ୍ ସାହାଯ୍ୟରେ TUN କାର୍ଯ୍ୟଦକ୍ଷତାରେ ଯଥେଷ୍ଟ ଉନ୍ନତି ଆଣାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

1.15.0 ଠାରୁ sing-tun ଏହାର ନିଜସ୍ୱ TCP/IP ଷ୍ଟ୍ୟାକ୍ ବ୍ୟବହାର କରେ। ସମସ୍ତ ପୂର୍ବ କାର୍ଯ୍ୟାନ୍ୱୟନ ତୁଳନାରେ ଏହା ସର୍ବାଧିକ କାର୍ଯ୍ୟଦକ୍ଷତା, ଶକ୍ତି ଦକ୍ଷତା ଓ ମେମୋରି ବ୍ୟବହାରରେ ଯଥେଷ୍ଟ ଉନ୍ନତି ଆଣିଛି। ଏହାକୁ ବ୍ୟବହାର କରିବା ପାଇଁ `stack` ବିକଳ୍ପ ହଟାନ୍ତୁ।

`stack` ବିକଳ୍ପ ଅପ୍ରଚଳିତ ଏବଂ sing-box 1.17.0 ରେ ହଟାଯିବ। [ମାଇଗ୍ରେସନ୍](/migration/#tun-ଷ୍ଟ୍ୟାକ୍-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-tun-stack) ଦେଖନ୍ତୁ।

#### 1.15.0-alpha.1

* Android ପାଇଁ `auto_redirect` କୁ ସମ୍ପୂର୍ଣ୍ଣ କାର୍ଯ୍ୟକ୍ଷମ କରାଯାଇଛି **1**
* `on_demand` ଏଣ୍ଡପଏଣ୍ଟ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **2**
* କ୍ୟାଶ୍ ଫାଇଲ୍‌ରେ ଲେଖିବା ବେଳେ ବଫରିଂ ସୁବିଧା ଯୋଗ କରାଯାଇଛି **3**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

Android ରେ ଏବେ ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟର ରୁଟ୍ ସେବା କିମ୍ବା ରୁଟ୍ ଶେଲ୍ ମାଧ୍ୟମରେ `auto_redirect` ପାଇଁ ସମ୍ପୂର୍ଣ୍ଣ ସମର୍ଥନ ରହିଛି।

[TUN](/configuration/inbound/tun/#auto_redirect) ଦେଖନ୍ତୁ।

**2**:

ଆବଶ୍ୟକ ହେଲେ ଏଣ୍ଡପଏଣ୍ଟର ସଂଯୋଗ ବିଚ୍ଛିନ୍ନ କରିବାକୁ ଅନୁମତି ଦିଆଯାଇଛି।

[WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [OpenVPN କ୍ଲାଏଣ୍ଟ](/configuration/endpoint/openvpn-client/#on_demand) ଓ [OpenConnect](/configuration/endpoint/openconnect/#on_demand) ଦେଖନ୍ତୁ।

**3**:

[କ୍ୟାଶ୍ ଫାଇଲ୍](/configuration/experimental/cache-file/#buffer_size) ଦେଖନ୍ତୁ।

#### 1.14.0

1.13 ପରଠାରୁ ଗୁରୁତ୍ୱପୂର୍ଣ୍ଣ ପରିବର୍ତ୍ତନଗୁଡ଼ିକ:

* iOS ଓ tvOS କ୍ଲାଏଣ୍ଟଗୁଡ଼ିକ [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) ରେ ପୁନର୍ବାର ଉପଲବ୍ଧ **1**
* OpenVPN କ୍ଲାଏଣ୍ଟ ଓ ସର୍ଭର ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* OpenConnect କ୍ଲାଏଣ୍ଟ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **3**
* Snell ପ୍ରୋଟୋକଲ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **4**
* L3 ଫରୱାର୍ଡିଂ ସମର୍ଥନ ଓ bridge ଆଉଟବାଉଣ୍ଡ ଯୋଗ କରାଯାଇଛି **5**
* ନେଟୱର୍କ ନେମସ୍ପେସ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **6**
* sing-box API ସେବା, Dashboard ଓ ରିମୋଟ୍ ନିୟନ୍ତ୍ରଣ ସୁବିଧା ଆରମ୍ଭ ହୋଇଛି **7**
* `api` କମାଣ୍ଡ ଯୋଗ କରାଯାଇଛି **8**
* USB/IP ସେବାଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **9**
* Hysteria Realm ସେବା ଏବଂ Hysteria2 NAT ଟ୍ରାଭର୍ସାଲ୍ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **10**
* Hysteria2 ପାଇଁ Chrome QUIC ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍ ଅନୁକରଣ, BBR ପ୍ରୋଫାଇଲ୍, ଅନିୟମିତ ହପ୍ ବ୍ୟବଧାନ ଓ gecko ଓବ୍‌ଫସ୍କେସନ୍ ଯୋଗ କରାଯାଇଛି **11**
* `evaluate` DNS ନିୟମ କାର୍ଯ୍ୟ, ଉତ୍ତର ମେଳାଇବା ପାଇଁ ଫିଲ୍ଡ ଏବଂ ସମାନ୍ତରାଳ DNS ଉତ୍ତର ମୂଲ୍ୟାଙ୍କନ ଯୋଗ କରାଯାଇଛି **12**
* ଆଭ୍ୟନ୍ତରୀଣ DNS ସନ୍ଧାନରେ ମଧ୍ୟ ଏବେ `ip_version` ଓ `query_type` କାର୍ଯ୍ୟକାରୀ ହୁଅନ୍ତି **13**
* ନିୟମ ସେଟ୍ ମେଳାଇବାର ଅସ୍ପଷ୍ଟ ଅର୍ଥ ସୁଧରାଯାଇଛି **14**
* ଅପ୍ଟିମିଷ୍ଟିକ୍ DNS କ୍ୟାଶ୍ ଯୋଗ କରାଯାଇଛି **15**
* DNS କ୍ୱେରି ଟାଇମ୍‌ଆଉଟ୍ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **16**
* mDNS DNS ସର୍ଭର ଏବଂ `preferred_by` DNS ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି **17**
* `source_mac_address` ଓ `source_hostname` ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି **18**
* TUN DNS ମୋଡ୍ ନିଜ ପସନ୍ଦ ଅନୁସାରେ ବଦଳାଇବାକୁ ଅନୁମତି ଦିଆଯାଇଛି ଏବଂ ଡିଫଲ୍ଟ ଭାବରେ ଇଣ୍ଟରଫେସ୍ DNS ହାଇଜ୍ୟାକ୍ ହୁଏ **19**
* ନୂଆ UDP NAT ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **20**
* ପ୍ରି-ମ୍ୟାଚ୍‌ରେ `sniff` ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **21**
* HTTP କ୍ଲାଏଣ୍ଟ ଏକୀକୃତ କରାଯାଇଛି **22**
* HTTP/2 ଓ QUIC ପାରାମିଟର୍ ଏକୀକୃତ କରାଯାଇଛି **23**
* ACME ସମର୍ଥନକୁ ସାର୍ଟିଫିକେଟ୍ ପ୍ରଦାନକାରୀ ବ୍ୟବସ୍ଥାରେ ପୁନର୍ଗଠନ କରାଯାଇଛି **24**
* Cloudflare Origin CA ଓ Tailscale ସାର୍ଟିଫିକେଟ୍ ପ୍ରଦାନକାରୀ ଯୋଗ କରାଯାଇଛି **25**
* TLS ସ୍ପୁଫିଂ ଯୋଗ କରାଯାଇଛି **26**
* Windows ଓ Apple TLS ଇଞ୍ଜିନ୍ ଏବଂ Apple HTTP ଇଞ୍ଜିନ୍ ଯୋଗ କରାଯାଇଛି **27**
* Tailscale SSH ସର୍ଭର ଓ Taildrop ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **28**
* JSON Schema ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **29**
* ନିୟମ ସେଟ୍‌ରେ ଏକାଧିକ ଟ୍ୟାଗ୍ ଓ `initial_path` ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **30**
* ରୁଟ୍, DNS ଓ ହେଡଲେସ୍ ନିୟମରେ `package_name_regex` ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି
* `query_client_subnet` ଓ `query_dnssec` DNS ନିୟମ ଆଇଟମ୍ ଏବଂ `remove_client_subnet` DNS ନିୟମ କାର୍ଯ୍ୟ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* SSH ଆଉଟବାଉଣ୍ଡ ପାଇଁ ସାଇଫର୍, MAC ଓ କୀ ବିନିମୟ ଆଲଗୋରିଦମ୍ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* cloudflared ଇନବାଉଣ୍ଡ ଯୋଗ କରାଯାଇଛି
* `include_mac_address` ଓ `exclude_mac_address` TUN ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* `handshake_timeout` TLS ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* Tailscale ପାଇଁ `listen_port` ଓ `accept_search_domain` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* ଫର୍ମାଟ୍ କଲାବେଳେ ମନ୍ତବ୍ୟଗୁଡ଼ିକ ସୁରକ୍ଷିତ ରହେ
* ପୂର୍ବ ନିଷ୍ପତ୍ତି ଅନୁସାରେ [ଅପ୍ରଚଳିତ ସୁବିଧାଗୁଡ଼ିକ](/deprecated/) ହଟାଯାଇଛି
* Windows ଓ Linux ପାଇଁ [sing-box for Desktop](/clients/desktop/) ଉପଲବ୍ଧ ହୋଇଛି **31**
* iOS ଜେଲ୍‌ବ୍ରେକ୍ ରିଲିଜ୍ ଯୋଗ କରାଯାଇଛି **32**
* Apple/Android/Desktop: JSON ଏଡିଟର୍‌ରେ ସ୍ୱୟଂପୂର୍ଣ୍ଣତା, ଶକ୍ତି ବ୍ୟବହାର ରିପୋର୍ଟ ଓ ରିପୋର୍ଟ ରପ୍ତାନିରେ ଏନକ୍ରିପ୍ସନ୍ ଯୋଗ କରାଯାଇଛି ଏବଂ ଅପ୍‌ଡେଟର୍ ଉନ୍ନତ କରାଯାଇଛି
* Linux ପ୍ୟାକେଜ୍ ଓ Docker ପାଇଁ beta, testing ଓ oldstable ରିଲିଜ୍ ଟ୍ରାକ୍ ଯୋଗ କରାଯାଇଛି **33**
* go1.24 ପାଇଁ ସମର୍ଥନ ବନ୍ଦ କରାଯାଇଛି **34**
* quic-go ର ସଂସ୍କରଣ v0.61.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* gVisor ର ସଂସ୍କରଣ 20260727.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* Tailscale ର ସଂସ୍କରଣ v1.102.1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* uTLS ର ସଂସ୍କରଣ v1.8.7 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* NaiveProxy ର ସଂସ୍କରଣ v150.0.7871.63-2 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

**1**:

Apple ପ୍ଲାଟଫର୍ମ କ୍ଲାଏଣ୍ଟଗୁଡ଼ିକ ନୂଆ Apple ଡେଭଲପର୍ ଆକାଉଣ୍ଟକୁ ସ୍ଥାନାନ୍ତରିତ ହୋଇଛି। iOS ଓ tvOS କ୍ଲାଏଣ୍ଟଗୁଡ଼ିକ App Store ରେ sing-box MT ନାଁରେ ପୁନର୍ବାର ଉପଲବ୍ଧ। ପୂର୍ବ App Store ସଂସ୍କରଣ (sing-box VT) ର ବ୍ୟବହାରକାରୀମାନେ ନୂଆ ଆପ୍ଲିକେସନ୍ ଇନଷ୍ଟଲ୍ କରିବା ଆବଶ୍ୟକ।

ଏଣ୍ଟାଇଟଲମେଣ୍ଟ୍ ସୀମାବଦ୍ଧତା ଯୋଗୁଁ macOS App Store ରେ SFM ଆଉ ଉପଲବ୍ଧ ନାହିଁ। ଏହା ବଦଳରେ [ସ୍ୱତନ୍ତ୍ର ସଂସ୍କରଣ](/clients/apple/#ଡାଉନଲୋଡ୍-macos-ସ୍ୱତନ୍ତ୍ର-ସଂସ୍କରଣ) ବ୍ୟବହାର କରନ୍ତୁ। ପୂର୍ବ ଆପ୍ଲିକେସନ୍‌ର ପ୍ରୋଫାଇଲ୍ ଓ ସେଟିଂସ୍ ସ୍ୱୟଂଚାଳିତ ଭାବରେ ଏଥିକୁ ଆସିବ ନାହିଁ। [ମାଇଗ୍ରେସନ୍](/migration/#macos-ସ୍ୱତନ୍ତ୍ର-କ୍ଲାଏଣ୍ଟ-ଡାଟା-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-the-macos-standalone-client-data) ଦେଖନ୍ତୁ।

**2**:

ନୂଆ [OpenVPN କ୍ଲାଏଣ୍ଟ](/configuration/endpoint/openvpn-client/) ଓ [OpenVPN ସର୍ଭର](/configuration/endpoint/openvpn-server/) ଏଣ୍ଡପଏଣ୍ଟ ମାନକ OpenVPN କ୍ଲାଏଣ୍ଟ ଓ ସର୍ଭର ସହ ସୁସଙ୍ଗତ। ଏଥିରେ ଷ୍ଟାଟିକ୍-କୀ ମୋଡ୍, ପୁରୁଣା ସାଇଫର୍ ଓ ଡାଇଜେଷ୍ଟ୍, OpenVPN ସହ ସୁସଙ୍ଗତ ସାର୍ଟିଫିକେଟ୍ ଯାଞ୍ଚ ଏବଂ ଟନେଲ୍ ଠିକଣା ନିର୍ଦ୍ଧାରଣ, MSS ଗଣନା, ରିପ୍ଲେ ୱିଣ୍ଡୋ, ଟାଇମର୍ ଓ TLS ପୁନଃଆଲୋଚନା ପାଇଁ ବିକଳ୍ପ ରହିଛି। ନୂଆ [OpenVPN DNS ସର୍ଭର](/configuration/dns/server/openvpn/) OpenVPN ସର୍ଭର ପଠାଇଥିବା DNS ବିକଳ୍ପ ବ୍ୟବହାର କରେ। sing-box ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ ଓ [Dashboard](https://github.com/SagerNet/sing-box-dashboard) ମାଧ୍ୟମରେ ଇଣ୍ଟରାକ୍ଟିଭ୍ କ୍ଲାଏଣ୍ଟ ପ୍ରାମାଣୀକରଣ ଉପଲବ୍ଧ।

**3**:

ନୂଆ [OpenConnect କ୍ଲାଏଣ୍ଟ](/configuration/endpoint/openconnect/) ଏଣ୍ଡପଏଣ୍ଟ Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure ଓ Juniper Network Connect VPN ସର୍ଭର ସମର୍ଥନ କରେ। ଏଥିରେ AnyConnect ପାଇଁ SSO (ସିଙ୍ଗଲ୍ ସାଇନ୍-ଅନ୍), ବିଦ୍ୟମାନ ପ୍ରାମାଣୀକରଣ ସେସନ୍, OIDC Bearer ପ୍ରାମାଣୀକରଣ, AnyConnect କମ୍ପ୍ରେସନ୍ ଏବଂ [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) ମାଧ୍ୟମରେ Fortinet ହୋଷ୍ଟ୍ ଯାଞ୍ଚ ସୁବିଧା ରହିଛି। ନୂଆ [OpenConnect DNS ସର୍ଭର](/configuration/dns/server/openconnect/) ସର୍ଭର ପଠାଇଥିବା split-DNS ରିଜଲ୍‌ଭର୍ ବ୍ୟବହାର କରେ। sing-box ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ ଓ [Dashboard](https://github.com/SagerNet/sing-box-dashboard) ମାଧ୍ୟମରେ ଇଣ୍ଟରାକ୍ଟିଭ୍ ପ୍ରାମାଣୀକରଣ ଉପଲବ୍ଧ।

**4**:

Surge ମତରେ ଉତ୍ସ କୋଡ୍ ଗୋପନ ରଖିଲେ ଓ ବ୍ୟାପକ ପ୍ରଚଳନ ନହେଲେ [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) କୁ ଲୁଚାଇ ରଖାଯାଇପାରେ। କିନ୍ତୁ 2026 ରେ ଏହା ଆଉ ସମ୍ଭବ ନୁହେଁ। ତଥାପି Snell ରେ ଏମିତି କିଛି ସୁବିଧା ଅଛି ଯାହା ଅନ୍ୟ ଅନିୟମିତ ଟ୍ରାଫିକ୍ ପ୍ରୋଟୋକଲ୍‌ରେ ନାହିଁ। ଉଦାହରଣ ସ୍ୱରୂପ, TCP ର ସମସ୍ତ ଆଚରଣ ବଜାୟ ରଖି ମଲ୍ଟିପ୍ଲେକ୍ସିଂ କରିବା ସୁବିଧା ଓ ଟ୍ରାଫିକ୍ ଲକ୍ଷଣରେ ବିବିଧତା। ତେଣୁ ନୂଆ କରି ସବୁ ତିଆରି କରିବା ବଦଳରେ ଆମେ [Go ରେ ଏହାକୁ କାର୍ଯ୍ୟକାରୀ କରିଛୁ](https://github.com/SagerNet/sing-snell)। v5 QUIC ପ୍ରକ୍ସି ବ୍ୟତୀତ ଏଥିରେ ସମସ୍ତ ସୁବିଧା ରହିଛି। ଏହାର ଆଚରଣ ଯଥାସମ୍ଭବ ଅଫିସିଆଲ୍ କାର୍ଯ୍ୟାନ୍ୱୟନ ସହ ମେଳ ଖାଏ ଓ କାର୍ଯ୍ୟଦକ୍ଷତା ଅତି କମ୍‌ରେ ତାହା ସହ ସମାନ।

[Snell ଇନବାଉଣ୍ଡ](/configuration/inbound/snell/) ଓ [Snell ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/snell/) ଦେଖନ୍ତୁ।

**5**:

sing-box 1.13.0 ରେ ଆସିଥିବା ICMP ପ୍ରକ୍ସି ସମର୍ଥନ ଆଧାରରେ ଏବେ L3 ଇନବାଉଣ୍ଡ (TUN, WireGuard ଓ Tailscale) ରୁ TCP ଓ UDP ଟ୍ରାଫିକ୍ L3 ରୁ L4 କୁ ରୂପାନ୍ତର ନକରି L3 ସ୍ତରରେ ସିଧାସଳଖ WireGuard ଓ Tailscale ଏଣ୍ଡପଏଣ୍ଟକୁ ପଠାଯାଇପାରିବ।

ନୂଆ [`bridge`](/configuration/outbound/bridge/) ଆଉଟବାଉଣ୍ଡ ହେଉଛି `direct` ର L3 ସମତୁଲ୍ୟ। ଏହା TUN କିମ୍ବା ଅନ୍ୟ L3 ଏଣ୍ଡପଏଣ୍ଟରୁ L3 ଟ୍ରାଫିକ୍ (TCP, UDP ଓ ICMP) ସିଧାସଳଖ ନେଟୱର୍କ ଇଣ୍ଟରଫେସ୍ ଦେଇ ବାହାରକୁ ପଠାଏ। ଏଥିପାଇଁ ସ୍ୱତନ୍ତ୍ର ଅଧିକାର ଆବଶ୍ୟକ। Linux, macOS, Windows (WinDivert ମାଧ୍ୟମରେ), ରୁଟ୍ ହୋଇଥିବା Android ଓ ଜେଲ୍‌ବ୍ରେକ୍ କରାଯାଇଥିବା iOS ରେ ଏହା ସମର୍ଥିତ। ଏହା [`preferred_by`](/configuration/route/rule/#preferred_by) ରୁଟ୍ ନିୟମ ଆଇଟମ୍ ସହିତ ମଧ୍ୟ କାମ କରେ।

[ପ୍ରି-ମ୍ୟାଚ୍](/configuration/shared/pre-match/) ଦେଖନ୍ତୁ।

**6**:

ନୂଆ [`network_namespaces`](/configuration/network-namespace/) ବିକଳ୍ପ ଇନବାଉଣ୍ଡ ଓ ଆଉଟବାଉଣ୍ଡ ପାଇଁ Linux ନେଟୱର୍କ ନେମସ୍ପେସ୍ ନିର୍ଦ୍ଧାରଣ କରେ। tun ର ନୂଆ [`netns`](/configuration/inbound/tun/#netns) ଫିଲ୍ଡ ଏବଂ [ଲିସେନ୍](/configuration/shared/listen/#netns) ଓ [ଡାଏଲ୍](/configuration/shared/dial/#netns) ର ବିଦ୍ୟମାନ `netns` ଫିଲ୍ଡରୁ ଟ୍ୟାଗ୍ ସାହାଯ୍ୟରେ ଏଗୁଡ଼ିକୁ ସୂଚିତ କରାଯାଏ।

[`unshare`](/configuration/network-namespace/unshare/) ପ୍ରକାର ରୁଟ୍ ଅଧିକାର ବିନା ଆରମ୍ଭ ସମୟରେ ନେମସ୍ପେସ୍ ତିଆରି କରେ। ରୁଟ୍ ଅଧିକାର ନଥିବା sing-box ନେମସ୍ପେସ୍ ଭିତରେ tun (`auto_route` ଓ `auto_redirect` ସମେତ) ଯୋଗାଇପାରେ। `nsenter` ସାହାଯ୍ୟରେ ଏହି ନେମସ୍ପେସ୍‌ରେ ପ୍ରବେଶ କରାଯାଇପାରିବ।

**7**:

ନୂଆ [sing-box API ସେବା](/configuration/service/api/) ଚାଲୁଥିବା sing-box ଇନଷ୍ଟାନ୍ସ୍‌ର ନିରୀକ୍ଷଣ ଓ ନିୟନ୍ତ୍ରଣ ପାଇଁ gRPC ସର୍ଭର। ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ ସ୍ଥାନୀୟ ଭାବରେ ବ୍ୟବହାର କରୁଥିବା ସମାନ ଇଣ୍ଟରଫେସ୍ ଏହା ପ୍ରଦାନ କରେ। ଏଥିରେ ସେବା ସ୍ଥିତି, ଲଗ୍, ଆଉଟବାଉଣ୍ଡ ଗ୍ରୁପ୍ (ଚୟନ ଓ URL ପରୀକ୍ଷା), Clash ମୋଡ୍, ସଂଯୋଗ ଟ୍ରାକିଂ ଏବଂ ନେଟୱର୍କ ଗୁଣବତ୍ତା ପରୀକ୍ଷା, STUN ପରୀକ୍ଷା ଓ Tailscale କାର୍ଯ୍ୟ ଭଳି ଟୁଲ୍ ରହିଛି। [`dashboard`](/configuration/service/api/#dashboard) ବିକଳ୍ପ ସାହାଯ୍ୟରେ ଏହା [sing-box-dashboard](/configuration/service/api/#dashboard) କୁ ଡାଉନଲୋଡ୍ ଓ ଅପ୍‌ଡେଟ୍ କରି ନିଜ ଲିସେନର୍ ଦେଇ ସିଧାସଳଖ ପରିବେଷଣ ମଧ୍ୟ କରିପାରେ।

ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ API ସେବା ଚଲାଉଥିବା ରିମୋଟ୍ sing-box ଇନଷ୍ଟାନ୍ସ୍‌ଗୁଡ଼ିକୁ ନିୟନ୍ତ୍ରଣ କରିପାରେ। [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) ହେଉଛି API ସେବା ପାଇଁ ନୂଆ ୱେବ୍ କ୍ଲାଏଣ୍ଟ, ଯାହା ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ ଭଳି ପ୍ରାୟ ସମାନ ଅନୁଭୂତି ଦିଏ। <http://sing-box-dashboard.sagernet.org> ରେ ସାର୍ବଜନୀନ ଇନଷ୍ଟାନ୍ସ୍ ଉପଲବ୍ଧ (ସର୍ଟକଟ୍: dash.sing-box.app)।

**8**:

ନୂଆ `sing-box api` କମାଣ୍ଡ ହେଉଛି [API ସେବା](/configuration/service/api/) ପାଇଁ CLI କ୍ଲାଏଣ୍ଟ। ଏଥିରେ ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ ଓ Dashboard ରେ ଉପଲବ୍ଧ ସମାନ କାର୍ଯ୍ୟଗୁଡ଼ିକ କରାଯାଇପାରିବ।

**9**:

ନୂଆ [USB/IP ସର୍ଭର](/configuration/service/usbip-server/) ଓ [USB/IP କ୍ଲାଏଣ୍ଟ](/configuration/service/usbip-client/) ସେବା [USB/IP](https://usbip.sourceforge.net/) ପ୍ରୋଟୋକଲ୍ ଦେଇ USB ଡିଭାଇସ୍ ରପ୍ତାନି ଓ ଆମଦାନି କରନ୍ତି। ଏଗୁଡ଼ିକ [sing-usbip](https://github.com/SagerNet/sing-usbip) ଉପରେ ଆଧାରିତ, ଯାହା ମାନକ USB/IP ସହ ସୁସଙ୍ଗତ ରହି ହଟ୍‌ପ୍ଲଗ୍ ସୁବିଧା ଦିଏ। କନଫିଗରେସନ୍‌ରେ ଚୟନ କରାଯାଇଥିବା ସ୍ଥାନୀୟ ଡିଭାଇସ୍ (`provider: default`) Linux, Windows ଓ macOS ରେ CLI ମାଧ୍ୟମରେ ରପ୍ତାନି ହୁଏ। ଏଥିପାଇଁ ସ୍ୱତନ୍ତ୍ର ଅଧିକାର ଆବଶ୍ୟକ (macOS ରେ ଏହା ସହିତ CGO ବିଲ୍ଡ ଏବଂ System Integrity Protection ନିଷ୍କ୍ରିୟ ଥିବା ଆବଶ୍ୟକ)। `provider: dynamic` ବ୍ୟବହାର କଲେ ଏହା ବଦଳରେ ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ କିମ୍ବା [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) ଚାଲୁଥିବା ସମୟରେ API ସେବା ମାଧ୍ୟମରେ ଡିଭାଇସ୍ ଯୋଗାଏ।

**10**:

ନୂଆ [Hysteria Realm ସେବା](/configuration/service/hysteria-realm/) Hysteria2 NAT ଟ୍ରାଭର୍ସାଲ୍ ପାଇଁ ମିଳନ କେନ୍ଦ୍ର ଭାବରେ କାମ କରେ। NAT ପଛରେ ଥିବା Hysteria2 ସର୍ଭରଗୁଡ଼ିକ ନୂଆ [`realm`](/configuration/inbound/hysteria2/#realm) ଇନବାଉଣ୍ଡ ଫିଲ୍ଡ ସାହାଯ୍ୟରେ ରେଲ୍ମରେ ପଞ୍ଜୀକରଣ କରନ୍ତି। କ୍ଲାଏଣ୍ଟଗୁଡ଼ିକ ନୂଆ [`realm`](/configuration/outbound/hysteria2/#realm) ଆଉଟବାଉଣ୍ଡ ଫିଲ୍ଡ ସାହାଯ୍ୟରେ ରେଲ୍ମ ଦେଇ ସେମାନଙ୍କ ସହ ସଂଯୁକ୍ତ ହୁଅନ୍ତି। [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) ରେଲ୍ମ ସଂଯୋଗକୁ ଗୋଟିଏ IP ସଂସ୍କରଣରେ ସୀମିତ ରଖେ। [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) UPnP କିମ୍ବା NAT-PMP ମାଧ୍ୟମରେ ସ୍ଥାନୀୟ ଗେଟ୍‌ୱେରେ UDP ପୋର୍ଟ୍ ମ୍ୟାପିଂ ବଜାୟ ରଖେ।

**11**:

Hysteria2 କ୍ଲାଏଣ୍ଟ ସଂଯୋଗ ଏବେ ଡିଫଲ୍ଟ ଭାବରେ Chrome ର QUIC ହ୍ୟାଣ୍ଡସେକ୍ ଅନୁକରଣ କରେ। ଏହା ଫଳରେ ହ୍ୟାଣ୍ଡସେକ୍ ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍‌ରୁ ଟ୍ରାଫିକ୍ ଚିହ୍ନିବା ଅଧିକ କଷ୍ଟକର ହୁଏ। Chrome Ed25519 ସମର୍ଥନ ଘୋଷଣା କରୁନଥିବାରୁ Ed25519 ସାର୍ଟିଫିକେଟ୍ ବ୍ୟବହାର କରୁଥିବା ସର୍ଭରର ହ୍ୟାଣ୍ଡସେକ୍ ବିଫଳ ହେବ। [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) ଦେଖନ୍ତୁ।

[`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) ଓ [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max) ମଧ୍ୟ ଯୋଗ କରାଯାଇଛି। `salamander` ସହିତ ନୂଆ QUIC ଟ୍ରାଫିକ୍ ଓବ୍‌ଫସ୍କେସନ୍ ପ୍ରକାର ଭାବରେ `gecko` ଯୋଗ କରାଯାଇଛି। [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) ଓ [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) କନଫିଗର୍ କରାଯାଇପାରିବ।

**12**:

ଉତ୍ତର ମେଳାଇବା ଫିଲ୍ଡଗୁଡ଼ିକ ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) ଓ [`response_extra`](/configuration/dns/rule/#response_extra)) ମୂଲ୍ୟାଙ୍କନ ହୋଇଥିବା DNS ଉତ୍ତର ସହ ମେଳ ଯାଞ୍ଚ କରନ୍ତି। ନୂଆ [`match_response`](/configuration/dns/rule/#match_response) ଫିଲ୍ଡ ଏଗୁଡ଼ିକୁ ନିୟନ୍ତ୍ରଣ କରେ ଏବଂ ପୂର୍ବରୁ ଚାଲିଥିବା [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS ନିୟମ କାର୍ଯ୍ୟ ଏଥିରେ ତଥ୍ୟ ଭରେ। ମୂଲ୍ୟାଙ୍କିତ ଉତ୍ତର ମଧ୍ୟ [`respond`](/configuration/dns/rule_action/#respond) କାର୍ଯ୍ୟ ଦ୍ୱାରା ସିଧାସଳଖ ଫେରାଇ ଦିଆଯାଇପାରିବ।

`evaluate` ପ୍ରତ୍ୟେକ ଉତ୍ତରକୁ `tag` ଦେଇପାରେ। ଫଳରେ ଏକାଧିକ ମୂଲ୍ୟାଙ୍କିତ ଉତ୍ତର ଏକାଠି ରହିପାରନ୍ତି ଏବଂ ଟ୍ୟାଗ୍ ଥିବା `match_response` ନିୟମ ଦ୍ୱାରା ସେଗୁଡ଼ିକୁ ବାଛିହୁଏ। ନୂଆ [`race`](/configuration/dns/rule_action/#race) ଫିଲ୍ଡ ଉତ୍ତର ଉପରେ ନିର୍ଭର କରୁଥିବା ନିୟମଗୁଡ଼ିକୁ ସମାନ୍ତରାଳ ଭାବରେ ପ୍ରତିଯୋଗିତା କରିବାକୁ ଦିଏ। ପ୍ରଥମେ ମେଳ ଖାଉଥିବା ନିୟମ କାର୍ଯ୍ୟକାରୀ ହୁଏ ଓ ବାକି କ୍ୱେରି ବାତିଲ ହୁଏ। ପ୍ରତିଯୋଗୀ ନିୟମର ଫଳ ଆସିବା ପୂର୍ବରୁ `speculative` ବିକଳ୍ପ `evaluate` ଓ `route` କ୍ୱେରି ଆରମ୍ଭ କରିପାରେ।

ଏହା ସହ DNS ନିୟମର ପୁରୁଣା ଠିକଣା ଫିଲ୍ଟର୍ ଫିଲ୍ଡ (`match_response` ବିନା `ip_cidr`, `ip_is_private`), ପୁରୁଣା `strategy` DNS ନିୟମ କାର୍ଯ୍ୟ ବିକଳ୍ପ ଓ ପୁରୁଣା `rule_set_ip_cidr_accept_empty` DNS ନିୟମ ଆଇଟମ୍ ଅପ୍ରଚଳିତ ହୋଇଛି। ତିନୋଟିଯାକ sing-box 1.16.0 ରେ ହଟାଯିବ। [ମାଇଗ୍ରେସନ୍](/migration/#ଠିକଣା-ଫିଲ୍ଟର୍-ଫିଲ୍ଡଗୁଡ଼ିକୁ-ଉତ୍ତର-ମ୍ୟାଚିଂକୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-address-filter-fields-to-response-matching) ଦେଖନ୍ତୁ।

**13**:

DNS ନିୟମର `ip_version` ଓ `query_type` ସହିତ ସୂଚିତ ନିୟମ ସେଟ୍‌ର `query_type` ଏବେ ପ୍ରତ୍ୟେକ DNS ନିୟମ ମୂଲ୍ୟାଙ୍କନ ସମୟରେ କାର୍ଯ୍ୟକାରୀ ହୁଏ। ନିର୍ଦ୍ଦିଷ୍ଟ DNS ସର୍ଭରକୁ ଲକ୍ଷ୍ୟ କରୁନଥିବା ଆଭ୍ୟନ୍ତରୀଣ ଡୋମେନ୍ ରିଜୋଲ୍ୟୁସନ୍‌ରୁ ମିଳୁଥିବା ମେଳ ମଧ୍ୟ ଏଥିରେ ଅନ୍ତର୍ଭୁକ୍ତ (ଉଦାହରଣ ପାଇଁ, `server` ସେଟ୍ ନଥିବା `resolve` ରୁଟ୍ ନିୟମ କାର୍ଯ୍ୟ)। ସମାନ DNS କନଫିଗରେସନ୍‌ରେ ଏହି ଫିଲ୍ଡ ସହ **12** ରେ ଅପ୍ରଚଳିତ ଘୋଷିତ ଯେକୌଣସି ପୁରୁଣା DNS ଫିଲ୍ଡ ବ୍ୟବହାର ଆଉ ସମର୍ଥିତ ନୁହେଁ ଏବଂ ଆରମ୍ଭ ସମୟରେ ଏପରି କନଫିଗରେସନ୍ ପ୍ରତ୍ୟାଖ୍ୟାନ ହୁଏ। [ମାଇଗ୍ରେସନ୍](/migration/#dns-ନିୟମରେ-ip_version-ଓ-query_type-ଆଚରଣ-ପରିବର୍ତ୍ତନ-ip_version-and-query_type-behavior-changes-in-dns-rules) ଦେଖନ୍ତୁ।

**14**:

ନିୟମ ସେଟ୍ ମେଳାଇବାକୁ ସବୁବେଳେ ମିଶ୍ରିତ ମେଳ ଭାବରେ ବର୍ଣ୍ଣନା କରାଯାଇଛି। ଅର୍ଥାତ୍ ନିୟମ ସେଟ୍‌ର ନିୟମଗୁଡ଼ିକର ଫିଲ୍ଡ ସେହି ସେଟ୍‌କୁ ସୂଚିତ କରୁଥିବା ନିୟମରେ ମିଶିଯାଇଛି ବୋଲି ଧରାଯାଏ। କିନ୍ତୁ ନିୟମ ସେଟ୍‌ରେ `invert` ବିନା କେବଳ ଗୋଟିଏ `default` ନିୟମ ଥିଲେ ହିଁ ଏହି ବର୍ଣ୍ଣନା ସହଜରେ ବୁଝିହୁଏ। ଏବେ ମିଶ୍ରିତ ମେଳ କେବଳ ଏହି କ୍ଷେତ୍ରରେ ସୀମିତ। ଅନ୍ୟ ସମସ୍ତ ସୂଚିତ ନିୟମ ସେଟ୍‌କୁ `other field` ଭାବରେ ମେଳାଯାଏ। ଏହାର ଯେକୌଣସି ନିୟମ ନିଜେ ମେଳ ଖାଇଲେ ସେଟ୍‌ଟି ମେଳ ଖାଏ। ସୁଧରାଯାଇଥିବା କ୍ଷେତ୍ରଗୁଡ଼ିକରେ ପୂର୍ବ ଆଚରଣ ଅସ୍ପଷ୍ଟ, ଆଶାର ବିପରୀତ ଓ ବୁଝିବା କଷ୍ଟକର ଥିଲା। ତେଣୁ ଆମେ ଏହାକୁ ସୁସଙ୍ଗତତା ଭାଙ୍ଗୁଥିବା ପରିବର୍ତ୍ତନ ଭାବରେ ଦେଖୁନାହୁଁ। ଏକମାତ୍ର ବ୍ୟତିକ୍ରମ ହେଉଛି ଏପରି କନଫିଗରେସନ୍ ଯାହା କାହିଁକି କାମ କରୁଥିଲା ତାହା ଲେଖକ ନିଜେ ବୁଝିନଥିଲେ।

**15**:

ଅପ୍ଟିମିଷ୍ଟିକ୍ DNS କ୍ୟାଶ୍ ମିଆଦ ସରିଥିବା କ୍ୟାଶ୍ ଉତ୍ତର ତୁରନ୍ତ ଫେରାଇ ଏହାକୁ ପୃଷ୍ଠଭୂମିରେ ଅପ୍‌ଡେଟ୍ କରେ। ଏଥିରେ ବାରମ୍ବାର ହେଉଥିବା କ୍ୱେରିର ଦୀର୍ଘ ବିଳମ୍ବ କମେ। DNS ବିକଳ୍ପରେ [`optimistic`](/configuration/dns/#optimistic) ଦ୍ୱାରା ଏହା ସକ୍ରିୟ ହୁଏ ଏବଂ ନୂଆ [`store_dns`](/configuration/experimental/cache-file/#store_dns) କ୍ୟାଶ୍ ଫାଇଲ୍ ବିକଳ୍ପ ଦ୍ୱାରା ପୁନଃଆରମ୍ଭ ପରେ ମଧ୍ୟ ରହିପାରେ। DNS ନିୟମ କାର୍ଯ୍ୟ ଓ `resolve` ରୁଟ୍ ନିୟମ କାର୍ଯ୍ୟରେ ପ୍ରତ୍ୟେକ କ୍ୱେରି ପାଇଁ [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) ଫିଲ୍ଡ ମଧ୍ୟ ଉପଲବ୍ଧ।

ଏଥିରେ `independent_cache` DNS ବିକଳ୍ପ ଓ `store_rdrc` କ୍ୟାଶ୍ ଫାଇଲ୍ ବିକଳ୍ପ (ଏହା ବଦଳରେ `store_dns`) ଅପ୍ରଚଳିତ ହୋଇଛି। ଉଭୟ sing-box 1.16.0 ରେ ହଟାଯିବ। [ମାଇଗ୍ରେସନ୍](/migration/#ସ୍ୱାଧୀନ-dns-କ୍ୟାଶ୍-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-independent-dns-cache) ଦେଖନ୍ତୁ।

**16**:

[`dns.timeout`](/configuration/dns/#timeout) ଯୋଗ କରାଯାଇଛି। [DNS ନିୟମ କାର୍ଯ୍ୟ](/configuration/dns/rule_action/#timeout) ଓ [`resolve` ରୁଟ୍ ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#timeout) ମାଧ୍ୟମରେ ପ୍ରତ୍ୟେକ କ୍ୱେରି ପାଇଁ ଏହାକୁ ବଦଳାଇହେବ। [`domain_resolver`](/configuration/shared/dial/#domain_resolver) ରେ `timeout` ଫିଲ୍ଡ ମଧ୍ୟ ଯୋଗ କରାଯାଇଛି।

**17**:

ନୂଆ [mDNS DNS ସର୍ଭର](/configuration/dns/server/mdns/) ସ୍ଥାନୀୟ ନେଟୱର୍କରେ ମଲ୍ଟିକାଷ୍ଟ୍ ମାଧ୍ୟମରେ କ୍ୱେରି ପଠାଏ। ଡିଫଲ୍ଟ [ସ୍ଥାନୀୟ DNS ସର୍ଭର](/configuration/dns/server/local/) ମଧ୍ୟ `*.local.` ଓ IPv4/IPv6 ଲିଙ୍କ୍-ଲୋକାଲ୍ ରିଭର୍ସ ଜୋନ୍ ରିଜଲ୍‌ଭ କରେ। ନୂଆ [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) ବିକଳ୍ପ [ପଡ଼ୋଶୀ ରିଜଲ୍‌ଭର୍](/configuration/shared/neighbor/) ରୁ ଗୋଟିଏ ଲେବଲ୍ ଥିବା ହୋଷ୍ଟ୍‌ର ଉତ୍ତର ଦିଏ।

ନୂଆ [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS ନିୟମ ଆଇଟମ୍ ତାଲିକାଭୁକ୍ତ DNS ସର୍ଭରଗୁଡ଼ିକ ପସନ୍ଦ କରୁଥିବା ଡୋମେନ୍ ନାମ ମେଳାଏ। ସମର୍ଥିତ ସର୍ଭର ପ୍ରକାର ହେଲା `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` ଓ `resolved`।

**18**:

[ପଡ଼ୋଶୀ ରିଜୋଲ୍ୟୁସନ୍](/configuration/shared/neighbor/) ମାଧ୍ୟମରେ MAC ଠିକଣା ଓ ହୋଷ୍ଟ୍ ନାମ ଅନୁସାରେ LAN ଡିଭାଇସ୍ ମେଳାଇବା ପାଇଁ ନୂଆ ନିୟମ ଆଇଟମ୍। Linux ଓ macOS ରେ ଏବଂ Android ଓ macOS ର ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟରେ ସମର୍ଥିତ।

[ରୁଟ୍ ନିୟମ](/configuration/route/rule/#source_mac_address) ଓ [DNS ନିୟମ](/configuration/dns/rule/#source_mac_address) ଦେଖନ୍ତୁ।

**19**:

TUN ଇନବାଉଣ୍ଡରେ [`dns_mode`](/configuration/inbound/tun/#dns_mode) ଓ [`dns_address`](/configuration/inbound/tun/#dns_address) ଯୋଗ କରାଯାଇଛି। ଡିଫଲ୍ଟ `hijack` ମୋଡ୍ ଏବେ ପ୍ଲାଟଫର୍ମର ନିଜସ୍ୱ ଇଣ୍ଟରଫେସ୍ DNS ସେଟ୍ କରେ (Linux ରେ `systemd-resolved`, Windows ଓ Apple ରେ ପ୍ରତ୍ୟେକ ଇଣ୍ଟରଫେସ୍ ପାଇଁ DNS) ଏବଂ ପ୍ଲାଟଫର୍ମ ସ୍ତରରେ DNS ହାଇଜ୍ୟାକିଂ ଇନଷ୍ଟଲ୍ କରେ (Linux ରେ `iproute2` ନିୟମ, `auto_redirect` ସକ୍ରିୟ ଥିଲେ nftables DNAT, Windows ରେ `strict_route` ସକ୍ରିୟ ଥିଲେ WFP ଫିଲ୍ଟର୍)।

**20**:

ନୂଆ [UDP NAT](/configuration/shared/udp-nat/) ଫିଲ୍ଡ [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) ଓ [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) TUN ଓ TProxy ଇନବାଉଣ୍ଡ ଏବଂ WireGuard ଏଣ୍ଡପଏଣ୍ଟ ପାଇଁ NAT ମ୍ୟାପିଂ ଓ ଫିଲ୍ଟରିଂ ଆଚରଣ ଏବଂ UDP NAT ସେସନ୍‌ର ସର୍ବାଧିକ ସଂଖ୍ୟା କନଫିଗର୍ କରନ୍ତି।

**21**:

UDP ସଂଯୋଗ ପାଇଁ `sniff` କାର୍ଯ୍ୟ ଏବେ ପ୍ରି-ମ୍ୟାଚ୍‌ରେ କାମ କରେ।

[ପ୍ରି-ମ୍ୟାଚ୍](/configuration/shared/pre-match/#sniff) ଦେଖନ୍ତୁ।

**22**:

ନୂଆ ଶୀର୍ଷ ସ୍ତରର [`http_clients`](/configuration/shared/http-client/) ବିକଳ୍ପ ପୁନଃବ୍ୟବହାରଯୋଗ୍ୟ HTTP କ୍ଲାଏଣ୍ଟ (ଇଞ୍ଜିନ୍, ସଂସ୍କରଣ, ଡାଏଲର୍, TLS, HTTP/2 ଓ QUIC ପାରାମିଟର୍) ନିର୍ଦ୍ଧାରଣ କରେ। ଆଉଟବାଉଣ୍ଡ HTTP ଅନୁରୋଧ କରୁଥିବା ଉପାଦାନଗୁଡ଼ିକ, ଯଥା ରିମୋଟ୍ ନିୟମ ସେଟ୍, ACME ଓ Cloudflare Origin CA ସାର୍ଟିଫିକେଟ୍ ପ୍ରଦାନକାରୀ ଏବଂ DERP `verify_client_url`, ଏବେ ପୂର୍ବର ଇନଲାଇନ୍ ଡାଏଲ୍ ଓ TLS ଫିଲ୍ଡ ବଦଳରେ ଇନଲାଇନ୍ HTTP କ୍ଲାଏଣ୍ଟ ଅବଜେକ୍ଟ୍ କିମ୍ବା `http_clients` ଏଣ୍ଟ୍ରିର ଟ୍ୟାଗ୍ ଗ୍ରହଣ କରନ୍ତି।

[`route.default_http_client`](/configuration/route/#default_http_client) ରିମୋଟ୍ ନିୟମ ସେଟ୍ ପାଇଁ ଡିଫଲ୍ଟ କ୍ଲାଏଣ୍ଟ ବାଛେ। ପୁରୁଣା ଫଲ୍‌ବ୍ୟାକ୍ (`http_clients` ସମ୍ପୂର୍ଣ୍ଣ ଭାବରେ ଖାଲି ଥିଲେ ଡିଫଲ୍ଟ ଆଉଟବାଉଣ୍ଡ ବ୍ୟବହାର) ଅପ୍ରଚଳିତ ହୋଇଛି। ପୁରୁଣା `download_detour` ରିମୋଟ୍ ନିୟମ ସେଟ୍ ବିକଳ୍ପ ସହ ଏହା sing-box 1.16.0 ରେ ହଟାଯିବ।

**23**:

QUIC ଆଧାରିତ ଆଉଟବାଉଣ୍ଡ ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) ଓ HTTP/2 କିମ୍ବା HTTP/3 ଚଲାଉଥିବା HTTP କ୍ଲାଏଣ୍ଟ ଏବେ ସମାନ [HTTP/2](/configuration/shared/http2/) ଓ [QUIC](/configuration/shared/quic/) ପାରାମିଟର୍ ବ୍ୟବହାର କରନ୍ତି।

ଏଥିରେ Hysteria v1 ର ଟ୍ୟୁନିଂ ଫିଲ୍ଡ `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` ଓ `disable_mtu_discovery` ଅପ୍ରଚଳିତ ହୋଇଛି। ଏଗୁଡ଼ିକ sing-box 1.16.0 ରେ ହଟାଯିବ।

**24**:

TLS ର ଇନଲାଇନ୍ ACME ବିକଳ୍ପଗୁଡ଼ିକ ଅପ୍ରଚଳିତ ହୋଇଛି। ଏହା ବଦଳରେ [ସାର୍ଟିଫିକେଟ୍ ପ୍ରଦାନକାରୀ](/configuration/shared/certificate-provider/) ବ୍ୟବସ୍ଥା ରହିଛି, ଯାହାକୁ ନୂଆ [`certificate_provider`](/configuration/shared/tls/#certificate_provider) TLS ଫିଲ୍ଡ ମାଧ୍ୟମରେ ସୂଚିତ କରାଯାଏ। [ACME](/configuration/shared/certificate-provider/acme/) ପ୍ରଦାନକାରୀରେ `account_key`, `key_type`, `profile` (IP ଠିକଣା ସାର୍ଟିଫିକେଟ୍ ସମେତ) ଓ `http_client` ବିକଳ୍ପ ଏବଂ [DNS-01 ଚ୍ୟାଲେଞ୍ଜ୍](/configuration/shared/dns01_challenge/) ପ୍ରଦାନକାରୀରେ `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` ଓ `override_domain` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି। [ମାଇଗ୍ରେସନ୍](/migration/#ଇନଲାଇନ୍-acme-କୁ-ସାର୍ଟିଫିକେଟ୍-ପ୍ରଦାନକାରୀକୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-inline-acme-to-certificate-provider) ଦେଖନ୍ତୁ।

**25**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) ଓ [Tailscale](/configuration/shared/certificate-provider/tailscale/) ଦେଖନ୍ତୁ।

**26**:

ଆଉଟବାଉଣ୍ଡ TLS ରେ [`spoof`](/configuration/shared/tls/#spoof) ଓ [`spoof_method`](/configuration/shared/tls/#spoof_method) ଫିଲ୍ଡ ଏବଂ ରୁଟ୍ ନିୟମ କାର୍ଯ୍ୟରେ [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) ଫିଲ୍ଡ ଯୋଗ କରାଯାଇଛି। ସକ୍ରିୟ ହେଲେ SNI ଫିଲ୍ଟର୍ କରୁଥିବା ମିଡଲ୍‌ବକ୍ସକୁ ଭ୍ରମିତ କରିବା ପାଇଁ ପ୍ରକୃତ ହ୍ୟାଣ୍ଡସେକ୍ ପୂର୍ବରୁ ଅନୁମୋଦିତ SNI ଥିବା ନକଲି ClientHello ପଠାଯାଏ। Linux ଓ macOS ରେ `CAP_NET_RAW` + `CAP_NET_ADMIN` କିମ୍ବା ରୁଟ୍ ଅଧିକାର ଏବଂ Windows ରେ Administrator ଅଧିକାର ଆବଶ୍ୟକ (ARM64 ସମର୍ଥିତ ନୁହେଁ)।

**27**:

Windows ବିଲ୍ଡ 17763 କିମ୍ବା ପରବର୍ତ୍ତୀ ସଂସ୍କରଣରେ ଆଉଟବାଉଣ୍ଡ TLS [`engine`](/configuration/shared/tls/#engine) ର ନୂଆ `windows` ମୂଲ୍ୟ SSPI ସାହାଯ୍ୟରେ Schannel ଦେଇ TLS ହ୍ୟାଣ୍ଡସେକ୍ ପଠାଏ।

ଆଉଟବାଉଣ୍ଡ TLS `engine` ର ନୂଆ `apple` ମୂଲ୍ୟ `Network.framework` ଦେଇ TLS ହ୍ୟାଣ୍ଡସେକ୍ ପଠାଏ। ନୂଆ `apple` [HTTP କ୍ଲାଏଣ୍ଟ `engine`](/configuration/shared/http-client/#engine) `NSURLSession` ଦେଇ HTTP ଅନୁରୋଧ ପଠାଏ।

**28**:

ନୂଆ [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) ଫିଲ୍ଡ tailnet ପୋର୍ଟ୍ 22 ରେ Tailscale SSH ସର୍ଭର ଚଲାଏ। Tailscale ଆଡମିନ୍ କନସୋଲ୍‌ର SSH ACL ଏହାର ଆକ୍ସେସ୍ ନିୟନ୍ତ୍ରଣ କରେ।

[Tailscale](/configuration/endpoint/tailscale/) ଏଣ୍ଡପଏଣ୍ଟ ଏବେ [Taildrop](https://tailscale.com/kb/1106/taildrop) ମଧ୍ୟ ସମର୍ଥନ କରେ। ମିଳିଥିବା ଫାଇଲ୍ [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) ରେ କନଫିଗର୍ ହୋଇଥିବା ଡିରେକ୍ଟୋରୀରେ ରଖାଯାଏ। ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ, Dashboard କିମ୍ବା `sing-box api` କମାଣ୍ଡ ମାଧ୍ୟମରେ ଫାଇଲ୍ ପଠାଯାଇପାରିବ ଓ ପରିଚାଳନା କରାଯାଇପାରିବ।

**29**:

sing-box ଏବେ ନିଜସ୍ୱ କନଫିଗରେସନ୍ ପାଇଁ [JSON Schema](/configuration/schema/) ପ୍ରଦାନ କରେ। ଏହା ସୁସଙ୍ଗତ ଏଡିଟର୍‌ରେ ସ୍ୱୟଂପୂର୍ଣ୍ଣତା ଓ ବୈଧତା ଯାଞ୍ଚ ସକ୍ରିୟ କରେ। ନୂଆ ଶୀର୍ଷ ସ୍ତରର `$schema` ଫିଲ୍ଡ ସାହାଯ୍ୟରେ ଡକ୍ୟୁମେଣ୍ଟେସନ୍ ସହିତ ପ୍ରକାଶିତ ସ୍କିମା ବାଛିହୁଏ। ନୂଆ `sing-box schema` କମାଣ୍ଡ ବର୍ତ୍ତମାନର ବାଇନାରୀ ଓ ଏହାର ବିଲ୍ଡ ଟ୍ୟାଗ୍ ସହ ମେଳ ଖାଉଥିବା ସ୍କିମା ତିଆରି କରେ।

**30**:

ନିୟମ ସେଟ୍‌ର [`tag`](/configuration/rule-set/#tag) ଫିଲ୍ଡ ଏବେ ଟ୍ୟାଗ୍ ତାଲିକା ଗ୍ରହଣ କରେ। ଏହା ଦ୍ୱାରା ଅନ୍ୟ ବିକଳ୍ପ ସମାନ ଥିବା ଏକାଧିକ ନିୟମ ସେଟ୍ ଏକାଥରେ ନିର୍ଦ୍ଧାରଣ କରିହୁଏ। `path` କିମ୍ବା `url` ରେ ଥିବା `{tag}` ପ୍ଲେସହୋଲ୍ଡର୍ ସ୍ଥାନରେ ପ୍ରତ୍ୟେକ ଟ୍ୟାଗ୍ ବସେ। ନୂଆ [`initial_path`](/configuration/rule-set/#initial_path) ବିକଳ୍ପ ରିମୋଟ୍ ନିୟମ ସେଟ୍ ପାଇଁ ପ୍ରାରମ୍ଭିକ ବିଷୟବସ୍ତୁ ଦିଏ।

**31**:

ନୂଆ [sing-box for Desktop](/clients/desktop/) କ୍ଲାଏଣ୍ଟ ଅନ୍ୟ ମାନକ sing-box ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ ଭଳି ସମାନ ଅନୁଭୂତି ଦିଏ। ଏହା Windows 10+ (x64 / x86 / arm64) ଓ Linux (x64 / arm64 / armv7l) ପାଇଁ ଉପଲବ୍ଧ ଏବଂ [GitHub Releases](https://github.com/SagerNet/sing-box/releases) ରୁ ବଣ୍ଟନ ହୁଏ।

**32**:

iOS [sing-box for Apple](/clients/apple/) କ୍ଲାଏଣ୍ଟର ନୂଆ ଜେଲ୍‌ବ୍ରେକ୍ ବିଲ୍ଡ ଉପଲବ୍ଧ। ରୁଟ୍‌ଲେସ୍ iOS 15.0+ ପାଇଁ ଏହା [GitHub Releases](https://github.com/SagerNet/sing-box/releases) ରୁ `.deb` ଭାବରେ ବଣ୍ଟନ ହୁଏ (`SFI-iphoneos-arm64.deb`)। App Store ଓ TestFlight ବିଲ୍ଡରେ ନଥିବା ଦୁଇଟି ସୁବିଧା ଏଥିରେ ଅଛି। ଏହା ଡିଭାଇସ୍‌ରେ [Tailscale SSH ସର୍ଭର](/configuration/endpoint/tailscale/#ssh_server) ଚଲାଇପାରେ ଏବଂ ରୁଟ୍ ଓ DNS ନିୟମରେ [ପ୍ରକ୍ରିୟା ମେଳ](/configuration/route/rule/#process_name) ସମର୍ଥନ କରେ।

**33**:

Linux ପ୍ୟାକେଜ୍ ଓ Docker ଇମେଜ୍ ଏବେ ଚାରିଟି ଟ୍ରାକ୍‌ରେ ପ୍ରକାଶ ପାଏ। `sing-box` / `latest` (ସ୍ଥିର ରିଲିଜ୍), `sing-box-beta` / `latest-beta` (ସ୍ଥିର ପ୍ରାକ୍-ରିଲିଜ୍), `sing-box-testing` / `latest-testing` (ପରୀକ୍ଷଣ ଶାଖା) ଏବଂ `sing-box-oldstable` / `latest-oldstable` (ପୂର୍ବ ସ୍ଥିର ଶାଖା)।

**34**:

ରକ୍ଷଣାବେକ୍ଷଣରେ ଅସୁବିଧା ଯୋଗୁଁ sing-box 1.14.0 କୁ କମ୍ପାଇଲ୍ କରିବା ପାଇଁ ଅତି କମ୍‌ରେ Go 1.25 ଆବଶ୍ୟକ।

#### 1.14.0-rc.5

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.21

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-rc.4

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.20

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-rc.2

* Apple ପ୍ଲାଟଫର୍ମ କ୍ଲାଏଣ୍ଟଗୁଡ଼ିକକୁ ନୂଆ Apple ଡେଭଲପର୍ ଆକାଉଣ୍ଟକୁ ସ୍ଥାନାନ୍ତର କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

macOS ସ୍ୱତନ୍ତ୍ର କ୍ଲାଏଣ୍ଟରେ ପୁରୁଣା ପ୍ରୋଫାଇଲ୍ ଓ ସେଟିଂସ୍ ସ୍ୱୟଂଚାଳିତ ଭାବରେ ଆସିବ ନାହିଁ। [ମାଇଗ୍ରେସନ୍](/migration/#macos-ସ୍ୱତନ୍ତ୍ର-କ୍ଲାଏଣ୍ଟ-ଡାଟା-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-the-macos-standalone-client-data) ଦେଖନ୍ତୁ।

#### 1.14.0-rc.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.19

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-beta.16

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-beta.15

* `api` କମାଣ୍ଡ ଯୋଗ କରାଯାଇଛି **1**
* Taildrop ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* Tailscale ଏଣ୍ଡପଏଣ୍ଟରେ `listen_port` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ `sing-box api` କମାଣ୍ଡ ହେଉଛି [API ସେବା](/configuration/service/api/) ପାଇଁ CLI କ୍ଲାଏଣ୍ଟ। ଏଥିରେ ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ ଓ Dashboard ରେ ଉପଲବ୍ଧ ସମାନ କାର୍ଯ୍ୟଗୁଡ଼ିକ କରାଯାଇପାରିବ।

**2**:

[Tailscale](/configuration/endpoint/tailscale/) ଏଣ୍ଡପଏଣ୍ଟ ଏବେ Tailscale ର ଫାଇଲ୍ ଶେୟାରିଂ ସୁବିଧା [Taildrop](https://tailscale.com/kb/1106/taildrop) ସମର୍ଥନ କରେ। ମିଳିଥିବା ଫାଇଲ୍ ନୂଆ [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) ବିକଳ୍ପରେ କନଫିଗର୍ ହୋଇଥିବା ଡିରେକ୍ଟୋରୀରେ ରଖାଯାଏ (ଡିଫଲ୍ଟ ଭାବରେ `Taildrop`)। ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ, Dashboard କିମ୍ବା ନୂଆ `sing-box api` କମାଣ୍ଡ ମାଧ୍ୟମରେ ଫାଇଲ୍ ପଠାଯାଇପାରିବ ଓ ପରିଚାଳନା କରାଯାଇପାରିବ।

#### 1.14.0-beta.14

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.18

* naiveproxy ର ସଂସ୍କରଣ v150.0.7871.63-1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-beta.10

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-beta.7

* Hysteria2 ରେ Chrome QUIC ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍ ଅନୁକରଣ ଯୋଗ କରାଯାଇଛି **1**
* quic-go ର ସଂସ୍କରଣ v0.61.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* tailscale ର ସଂସ୍କରଣ v1.102.1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* gvisor ର ସଂସ୍କରଣ 20260727.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

Hysteria2 କ୍ଲାଏଣ୍ଟ ସଂଯୋଗ ଏବେ ଡିଫଲ୍ଟ ଭାବରେ Chrome ର QUIC ହ୍ୟାଣ୍ଡସେକ୍ ଅନୁକରଣ କରେ। ଏହା ଫଳରେ ହ୍ୟାଣ୍ଡସେକ୍ ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍‌ରୁ ଟ୍ରାଫିକ୍ ଚିହ୍ନିବା ଅଧିକ କଷ୍ଟକର ହୁଏ। Chrome Ed25519 ସମର୍ଥନ ଘୋଷଣା କରୁନଥିବାରୁ Ed25519 ସାର୍ଟିଫିକେଟ୍ ବ୍ୟବହାର କରୁଥିବା ସର୍ଭରର ହ୍ୟାଣ୍ଡସେକ୍ ବିଫଳ ହେବ। [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot) ଦେଖନ୍ତୁ।

#### 1.14.0-beta.5

* AnyTLS ଅନୁରୋଧରୁ ଡିଫଲ୍ଟ ଭାବରେ କ୍ଲାଏଣ୍ଟ ମେଟାଡାଟା ହଟାଯାଇଛି **1**
* naiveproxy ର ସଂସ୍କରଣ v150.0.7871.63-1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଆମେ ଜାଣିଲୁ ଯେ AnyTLS କ୍ଲାଏଣ୍ଟ କାର୍ଯ୍ୟାନ୍ୱୟନ ଏପରି ମେଟାଡାଟା ଅପଲୋଡ୍ କରେ ଯାହା **ଓପନ୍-ସୋର୍ସ ସର୍ଭର ବ୍ୟବହାର କରେ ନାହିଁ**। କିଛି ବିକ୍ରେତା ଏହା ଦ୍ୱାରା ବ୍ୟବହାରକାରୀଙ୍କ ପ୍ରୋଫାଇଲ୍ ତିଆରି କରି ସେମାନଙ୍କ ପ୍ରତି ଭେଦଭାବ କରୁଥିବା ଅଭିଯୋଗ ମିଳିଛି। ଏବେ ଆମେ ଡିଫଲ୍ଟ ଭାବରେ ଏହାକୁ ଖାଲି ରଖୁଛୁ ଏବଂ ଆପଣ ଚାହିଁଲେ ଏହାକୁ ବଦଳାଇପାରିବେ। [AnyTLS କ୍ଲାଏଣ୍ଟ ମେଟାଡାଟା](/manual/misc/anytls-client-metadata/) ଦେଖନ୍ତୁ।

#### 1.13.16

* AnyTLS ଅନୁରୋଧରୁ ଡିଫଲ୍ଟ ଭାବରେ କ୍ଲାଏଣ୍ଟ ମେଟାଡାଟା ହଟାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଆମେ ଜାଣିଲୁ ଯେ AnyTLS କ୍ଲାଏଣ୍ଟ କାର୍ଯ୍ୟାନ୍ୱୟନ ଏପରି ମେଟାଡାଟା ଅପଲୋଡ୍ କରେ ଯାହା **ଓପନ୍-ସୋର୍ସ ସର୍ଭର ବ୍ୟବହାର କରେ ନାହିଁ**। କିଛି ବିକ୍ରେତା ଏହା ଦ୍ୱାରା ବ୍ୟବହାରକାରୀଙ୍କ ପ୍ରୋଫାଇଲ୍ ତିଆରି କରି ସେମାନଙ୍କ ପ୍ରତି ଭେଦଭାବ କରୁଥିବା ଅଭିଯୋଗ ମିଳିଛି। ଏବେ ଆମେ ଡିଫଲ୍ଟ ଭାବରେ ଏହାକୁ ଖାଲି ରଖୁଛୁ ଏବଂ ଆପଣ ଚାହିଁଲେ ଏହାକୁ ବଦଳାଇପାରିବେ। [AnyTLS କ୍ଲାଏଣ୍ଟ ମେଟାଡାଟା](/manual/misc/anytls-client-metadata/) ଦେଖନ୍ତୁ।

#### 1.14.0-beta.4

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.15

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-beta.2

* [JSON Schema](/configuration/schema/) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

sing-box ଏବେ ନିଜସ୍ୱ କନଫିଗରେସନ୍ ପାଇଁ JSON Schema ପ୍ରଦାନ କରେ। ଏହା ସୁସଙ୍ଗତ ଏଡିଟର୍‌ରେ ସ୍ୱୟଂପୂର୍ଣ୍ଣତା ଓ ବୈଧତା ଯାଞ୍ଚ ସକ୍ରିୟ କରେ। ନୂଆ ଶୀର୍ଷ ସ୍ତରର `$schema` ଫିଲ୍ଡ ସାହାଯ୍ୟରେ ଡକ୍ୟୁମେଣ୍ଟେସନ୍ ସହିତ ପ୍ରକାଶିତ ସ୍କିମା ବାଛିହୁଏ। ନୂଆ `sing-box schema` କମାଣ୍ଡ ବର୍ତ୍ତମାନର ବାଇନାରୀ ଓ ଏହାର ବିଲ୍ଡ ଟ୍ୟାଗ୍ ସହ ମେଳ ଖାଉଥିବା ସ୍କିମା ତିଆରି କରେ।

ଆମେ macOS, Android, Windows ଓ Linux ର ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟରେ JSON ଏଡିଟର୍ ବ୍ୟବହାର ଅନୁଭୂତିକୁ ମଧ୍ୟ ଉନ୍ନତ କରିଛୁ ଏବଂ ସ୍କିମା ଆଧାରିତ ସ୍ୱୟଂପୂର୍ଣ୍ଣତା ସମର୍ଥନ ଯୋଗ କରିଛୁ।

#### 1.14.0-beta.1

* ନିୟମ ସେଟ୍ ମେଳାଇବାର ଅସ୍ପଷ୍ଟ ଅର୍ଥ ସୁଧରାଯାଇଛି **1**
* ସମାନ୍ତରାଳ DNS ଉତ୍ତର ମୂଲ୍ୟାଙ୍କନ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନିୟମ ସେଟ୍ ମେଳାଇବାକୁ ସବୁବେଳେ ମିଶ୍ରିତ ମେଳ ଭାବରେ ବର୍ଣ୍ଣନା କରାଯାଇଛି। ଅର୍ଥାତ୍ ନିୟମ ସେଟ୍‌ର ନିୟମଗୁଡ଼ିକର ଫିଲ୍ଡ ସେହି ସେଟ୍‌କୁ ସୂଚିତ କରୁଥିବା ନିୟମରେ ମିଶିଯାଇଛି ବୋଲି ଧରାଯାଏ। କିନ୍ତୁ ନିୟମ ସେଟ୍‌ରେ `invert` ବିନା କେବଳ ଗୋଟିଏ `default` ନିୟମ ଥିଲେ ହିଁ ଏହି ବର୍ଣ୍ଣନା ସହଜରେ ବୁଝିହୁଏ। ଏବେ ମିଶ୍ରିତ ମେଳ କେବଳ ଏହି କ୍ଷେତ୍ରରେ ସୀମିତ। ଅନ୍ୟ ସମସ୍ତ ସୂଚିତ ନିୟମ ସେଟ୍‌କୁ `other field` ଭାବରେ ମେଳାଯାଏ। ଏହାର ଯେକୌଣସି ନିୟମ ନିଜେ ମେଳ ଖାଇଲେ ସେଟ୍‌ଟି ମେଳ ଖାଏ। ସୁଧରାଯାଇଥିବା କ୍ଷେତ୍ରଗୁଡ଼ିକରେ ପୂର୍ବ ଆଚରଣ ଅସ୍ପଷ୍ଟ, ଆଶାର ବିପରୀତ ଓ ବୁଝିବା କଷ୍ଟକର ଥିଲା। ତେଣୁ ଆମେ ଏହାକୁ ସୁସଙ୍ଗତତା ଭାଙ୍ଗୁଥିବା ପରିବର୍ତ୍ତନ ଭାବରେ ଦେଖୁନାହୁଁ। ଏକମାତ୍ର ବ୍ୟତିକ୍ରମ ହେଉଛି ଏପରି କନଫିଗରେସନ୍ ଯାହା କାହିଁକି କାମ କରୁଥିଲା ତାହା ଲେଖକ ନିଜେ ବୁଝିନଥିଲେ।

**2**:

[`evaluate`](/configuration/dns/rule_action/#evaluate) ପ୍ରତ୍ୟେକ ଉତ୍ତରକୁ `tag` ଦେଇପାରେ। ଫଳରେ ଏକାଧିକ ମୂଲ୍ୟାଙ୍କିତ ଉତ୍ତର ଏକାଠି ରହିପାରନ୍ତି ଏବଂ ଟ୍ୟାଗ୍ ଥିବା [`match_response`](/configuration/dns/rule/#match_response) ନିୟମ ଦ୍ୱାରା ସେଗୁଡ଼ିକୁ ବାଛିହୁଏ। ନୂଆ [`race`](/configuration/dns/rule_action/#race) ଫିଲ୍ଡ ଉତ୍ତର ଉପରେ ନିର୍ଭର କରୁଥିବା ନିୟମଗୁଡ଼ିକୁ ସମାନ୍ତରାଳ ଭାବରେ ପ୍ରତିଯୋଗିତା କରିବାକୁ ଦିଏ। ପ୍ରଥମେ ମେଳ ଖାଉଥିବା ନିୟମ କାର୍ଯ୍ୟକାରୀ ହୁଏ ଓ ବାକି କ୍ୱେରି ବାତିଲ ହୁଏ। ପ୍ରତିଯୋଗୀ ନିୟମର ଫଳ ଆସିବା ପୂର୍ବରୁ `speculative` ବିକଳ୍ପ `evaluate` ଓ `route` କ୍ୱେରି ଆରମ୍ଭ କରିପାରେ। ଏଥିରେ କିଛି କ୍ୱେରି ବ୍ୟବହାର ନହୋଇପାରେ, କିନ୍ତୁ ବିଳମ୍ବ କମେ।

#### 1.14.0-alpha.50

* OpenVPN ର ଆନ୍ତଃକାର୍ଯ୍ୟକ୍ଷମତା ଉନ୍ନତ କରାଯାଇଛି **1**
* OpenConnect ର ଆନ୍ତଃକାର୍ଯ୍ୟକ୍ଷମତା ଉନ୍ନତ କରାଯାଇଛି **2**
* Fortinet ହୋଷ୍ଟ୍ ଯାଞ୍ଚ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **3**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଷ୍ଟାଟିକ୍-କୀ ମୋଡ୍, ଅତିରିକ୍ତ ପୁରୁଣା ସାଇଫର୍ ଓ ଡାଇଜେଷ୍ଟ୍ ଏବଂ OpenVPN ସହ ସୁସଙ୍ଗତ ସାର୍ଟିଫିକେଟ୍ ଉଦ୍ଦେଶ୍ୟ, କୀ ବ୍ୟବହାର, ବିସ୍ତାରିତ କୀ ବ୍ୟବହାର ଓ ସାର୍ଟିଫିକେଟ୍ ପ୍ରୋଫାଇଲ୍ ଯାଞ୍ଚ ଦ୍ୱାରା OpenVPN କ୍ଲାଏଣ୍ଟ ଓ ସର୍ଭର ଏବେ ଅଧିକ ବିଦ୍ୟମାନ ବ୍ୟବସ୍ଥା ସହ କାମ କରେ। ଟନେଲ୍ ଠିକଣା ନିର୍ଦ୍ଧାରଣ, MSS ଗଣନା, ରିପ୍ଲେ ୱିଣ୍ଡୋ, ଟାଇମର୍ ଓ TLS ପୁନଃଆଲୋଚନା ପାଇଁ ଅଧିକ OpenVPN ବିକଳ୍ପ ମଧ୍ୟ ସମର୍ଥିତ। ନୂଆ [OpenVPN DNS ସର୍ଭର](/configuration/dns/server/openvpn/) OpenVPN ସର୍ଭର ପଠାଇଥିବା ଆଧୁନିକ ଓ ପୁରୁଣା ଉଭୟ DNS ବିକଳ୍ପ ବ୍ୟବହାର କରିପାରେ। sing-box ସର୍ଭର ଉଭୟ ପ୍ରକାର ପଠାଇପାରେ।

**2**:

OpenConnect କ୍ଲାଏଣ୍ଟ ଏବେ ବିଦ୍ୟମାନ ପ୍ରାମାଣୀକରଣ ସେସନ୍, OIDC Bearer ପ୍ରାମାଣୀକରଣ, ଅତିରିକ୍ତ ପ୍ଲାଟଫର୍ମ ଓ AnyConnect ମୋବାଇଲ୍ ପରିଚୟ ଫିଲ୍ଡ, AnyConnect କମ୍ପ୍ରେସନ୍ ଏବଂ MTU, DPD ଓ ପୁନଃସଂଯୋଗ ସମୟ, TCP କିପ୍-ଆଲାଇଭ୍, TLS ବିଶ୍ୱାସ ଓ ସାର୍ଟିଫିକେଟ୍ ପିନିଂ ପାଇଁ ନିୟନ୍ତ୍ରଣ ସମର୍ଥନ କରେ। ନୂଆ [OpenConnect DNS ସର୍ଭର](/configuration/dns/server/openconnect/) ସର୍ଭର ପଠାଇଥିବା split-DNS ରିଜଲ୍‌ଭର୍ ଏବଂ ସକ୍ରିୟ କଲେ ସାଧାରଣ ରିଜଲ୍‌ଭର୍ ମଧ୍ୟ ବ୍ୟବହାର କରିପାରେ।

**3**:

[OpenConnect କ୍ଲାଏଣ୍ଟ](/configuration/endpoint/openconnect/) ଏଣ୍ଡପଏଣ୍ଟ ଏବେ ନୂଆ [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check) ବିକଳ୍ପ ବ୍ୟବହାର କରି Fortinet ହୋଷ୍ଟ୍ ଯାଞ୍ଚ ଫଳାଫଳ ପଠାଇପାରେ।

#### 1.14.0-alpha.48

* AnyConnect ରେ SSO ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* [ଡେସ୍କଟପ୍ କ୍ଲାଏଣ୍ଟ ଆପ୍ଲିକେସନ୍](/clients/desktop/)ରେ Linux ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[OpenConnect କ୍ଲାଏଣ୍ଟ](/configuration/endpoint/openconnect/) ଏଣ୍ଡପଏଣ୍ଟ ଏବେ Cisco AnyConnect ସର୍ଭର ପାଇଁ SSO (ସିଙ୍ଗଲ୍ ସାଇନ୍-ଅନ୍) ପ୍ରାମାଣୀକରଣ ସମର୍ଥନ କରେ। ଏହା sing-box ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ ମାଧ୍ୟମରେ ଉପଲବ୍ଧ।

**2**:

Linux (x64 / arm64 / armv7l) ପାଇଁ [sing-box for Desktop](/clients/desktop/) କ୍ଲାଏଣ୍ଟ ଏବେ [GitHub Releases](https://github.com/SagerNet/sing-box/releases) ରୁ ଉପଲବ୍ଧ।

#### 1.14.0-alpha.47

* OpenVPN କ୍ଲାଏଣ୍ଟ ଓ ସର୍ଭର ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* OpenConnect କ୍ଲାଏଣ୍ଟ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ [OpenVPN କ୍ଲାଏଣ୍ଟ](/configuration/endpoint/openvpn-client/) ଓ [OpenVPN ସର୍ଭର](/configuration/endpoint/openvpn-server/) ଏଣ୍ଡପଏଣ୍ଟ ମାନକ OpenVPN କ୍ଲାଏଣ୍ଟ ଓ ସର୍ଭର ସହ ସୁସଙ୍ଗତ। sing-box ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ ଓ [Dashboard](https://github.com/SagerNet/sing-box-dashboard) ମାଧ୍ୟମରେ ଇଣ୍ଟରାକ୍ଟିଭ୍ କ୍ଲାଏଣ୍ଟ ପ୍ରାମାଣୀକରଣ ଉପଲବ୍ଧ।

**2**:

ନୂଆ [OpenConnect କ୍ଲାଏଣ୍ଟ](/configuration/endpoint/openconnect/) ଏଣ୍ଡପଏଣ୍ଟ Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure ଓ Juniper Network Connect VPN ସର୍ଭର ସମର୍ଥନ କରେ। sing-box ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ ଓ [Dashboard](https://github.com/SagerNet/sing-box-dashboard) ମାଧ୍ୟମରେ ଇଣ୍ଟରାକ୍ଟିଭ୍ ପ୍ରାମାଣୀକରଣ ଉପଲବ୍ଧ।

#### 1.14.0-alpha.46

* ନିୟମ ସେଟ୍‌ରେ ଏକାଧିକ ଟ୍ୟାଗ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ନୂଆ UDP NAT ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନିୟମ ସେଟ୍‌ର [`tag`](/configuration/rule-set/#tag) ଫିଲ୍ଡ ଏବେ ଟ୍ୟାଗ୍ ତାଲିକା ଗ୍ରହଣ କରେ। ଏହା ଦ୍ୱାରା ଅନ୍ୟ ବିକଳ୍ପ ସମାନ ଥିବା ଏକାଧିକ ନିୟମ ସେଟ୍ ଏକାଥରେ ନିର୍ଦ୍ଧାରଣ କରିହୁଏ। `path` କିମ୍ବା `url` ରେ ଥିବା `{tag}` ପ୍ଲେସହୋଲ୍ଡର୍ ସ୍ଥାନରେ ପ୍ରତ୍ୟେକ ଟ୍ୟାଗ୍ ବସେ।

**2**:

ନୂଆ [UDP NAT](/configuration/shared/udp-nat/) ଫିଲ୍ଡ [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_filtering) ଓ [`udp_nat_max`](/configuration/shared/udp-nat/#udp_nat_max) TUN ଓ TProxy ଇନବାଉଣ୍ଡ ଏବଂ WireGuard ଏଣ୍ଡପଏଣ୍ଟ ପାଇଁ NAT ମ୍ୟାପିଂ ଓ ଫିଲ୍ଟରିଂ ଆଚରଣ ଏବଂ UDP NAT ସେସନ୍‌ର ସର୍ବାଧିକ ସଂଖ୍ୟା କନଫିଗର୍ କରନ୍ତି।

#### 1.14.0-alpha.45

* Windows କ୍ଲାଏଣ୍ଟ ଆପ୍ଲିକେସନ୍ ଉନ୍ନତ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[Windows କ୍ଲାଏଣ୍ଟ](/clients/desktop/)ରେ ଏବେ ଅପ୍‌ଡେଟର୍ ରହିଛି। sing-box ପ୍ରୋଫାଇଲ୍ ଓ JSON ଫାଇଲ୍ ପାଇଁ Windows ର ନିଜସ୍ୱ ଶେୟାରିଂ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି ଓ Tailscale SSH ଟର୍ମିନାଲ୍ ସୁଧରାଯାଇଛି। [Tailscale SSH ସର୍ଭର](/configuration/endpoint/tailscale/#ssh_server) ଏବେ ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟରେ ଯେକୌଣସି ସ୍ଥାନୀୟ ବ୍ୟବହାରକାରୀ ପାଇଁ ସେସନ୍ ଖୋଲିପାରେ। କମାଣ୍ଡ ଲାଇନ୍ କ୍ଲାଏଣ୍ଟ କେବଳ sing-box ଚଲାଉଥିବା ବ୍ୟବହାରକାରୀଙ୍କ ମଧ୍ୟରେ ସୀମିତ। ଏହା ସହିତ ନେଟୱର୍କ ସହ ଅସମ୍ପର୍କିତ ସ୍ୱତନ୍ତ୍ର ଅଧିକାର ବ୍ୟବହାର କରୁଥିବା କନଫିଗରେସନ୍ ଏବେ ଡିଫଲ୍ଟ ଭାବରେ ପ୍ରତ୍ୟାଖ୍ୟାନ କରାଯାଏ। ଏଗୁଡ଼ିକୁ ଅନୁମତି ଦେବାକୁ ଅସୁରକ୍ଷିତ ମୋଡ୍ ଉପଲବ୍ଧ।

#### 1.14.0-alpha.44

* ଆମର [ନୂଆ Windows କ୍ଲାଏଣ୍ଟ ଆପ୍ଲିକେସନ୍](/clients/desktop/) ଉପଲବ୍ଧ ହୋଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ [Windows କ୍ଲାଏଣ୍ଟ](/clients/desktop/) ଅନ୍ୟ ମାନକ sing-box ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ ଭଳି ସମାନ ଅନୁଭୂତି ଦିଏ। ଏହା Windows 10+ (x64 / x86 / arm64) ପାଇଁ ଉପଲବ୍ଧ ଏବଂ [GitHub Releases](https://github.com/SagerNet/sing-box/releases) ରୁ ଇନଷ୍ଟଲର୍ ଭାବରେ ବଣ୍ଟନ ହୁଏ (`SFW-<version>-<architecture>.exe`)।

#### 1.14.0-alpha.43

* ନେଟୱର୍କ ନେମସ୍ପେସ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ [`network_namespaces`](/configuration/network-namespace/) ବିକଳ୍ପ ଇନବାଉଣ୍ଡ ଓ ଆଉଟବାଉଣ୍ଡ ପାଇଁ Linux ନେଟୱର୍କ ନେମସ୍ପେସ୍ ନିର୍ଦ୍ଧାରଣ କରେ। tun ର ନୂଆ [`netns`](/configuration/inbound/tun/#netns) ଫିଲ୍ଡ ଏବଂ [ଲିସେନ୍](/configuration/shared/listen/#netns) ଓ [ଡାଏଲ୍](/configuration/shared/dial/#netns) ର ବିଦ୍ୟମାନ `netns` ଫିଲ୍ଡରୁ ଟ୍ୟାଗ୍ ସାହାଯ୍ୟରେ ଏଗୁଡ଼ିକୁ ସୂଚିତ କରାଯାଏ।

[`unshare`](/configuration/network-namespace/unshare/) ପ୍ରକାର ରୁଟ୍ ଅଧିକାର ବିନା ଆରମ୍ଭ ସମୟରେ ନେମସ୍ପେସ୍ ତିଆରି କରେ। ରୁଟ୍ ଅଧିକାର ନଥିବା sing-box ନେମସ୍ପେସ୍ ଭିତରେ tun (`auto_route` ଓ `auto_redirect` ସମେତ) ଯୋଗାଇପାରେ। `nsenter` ସାହାଯ୍ୟରେ ଏହି ନେମସ୍ପେସ୍‌ରେ ପ୍ରବେଶ କରାଯାଇପାରିବ।

#### 1.14.0-alpha.42

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-alpha.41

* Windows ରେ bridge ଯୋଗ କରାଯାଇଛି **1**
* bridge ରେ `preferred_by` ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* Hysteria2 ରେଲ୍ମ ପାଇଁ IP ସଂସ୍କରଣ ସୀମିତ କରିବା ସୁବିଧା ଯୋଗ କରାଯାଇଛି **3**
* Hysteria2 ରେଲ୍ମ ପୋର୍ଟ୍ ମ୍ୟାପିଂ ଯୋଗ କରାଯାଇଛି **4**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[`bridge`](/configuration/outbound/bridge/) ଆଉଟବାଉଣ୍ଡ ଏବେ Windows ରେ ସମର୍ଥିତ। ଏହା WinDivert ମାଧ୍ୟମରେ କାର୍ଯ୍ୟକାରୀ ହୁଏ ଓ ଏଥିପାଇଁ Administrator ଅଧିକାର ଆବଶ୍ୟକ।

**2**:

[`bridge`](/configuration/outbound/bridge/) ଆଉଟବାଉଣ୍ଡ ଏବେ [`preferred_by`](/configuration/route/rule/#preferred_by) ରୁଟ୍ ନିୟମ ଆଇଟମ୍ ସହ କାମ କରେ। `route` ନିୟମରେ `preferred_by` କୁ ପ୍ରାଥମିକ ସର୍ତ୍ତ ଭାବରେ ବ୍ୟବହାର କରିବାକୁ ସୁପାରିସ କରାଯାଏ। ଏହା କେବଳ [ପ୍ରି-ମ୍ୟାଚ୍](/configuration/shared/pre-match/)ରେ ମେଳ ଖାଏ ଓ ରୁଟ୍ କରିହେଉନଥିବା ସ୍ଥାନୀୟ ଠିକଣା ବାଦ ଦିଏ।

**3**:

ନୂଆ [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) ଇନବାଉଣ୍ଡ ଓ ଆଉଟବାଉଣ୍ଡ ଫିଲ୍ଡ ରେଲ୍ମ ସଂଯୋଗ (STUN, ହୋଲ୍ ପଞ୍ଚିଂ ଓ ତାହାରୁ ମିଳୁଥିବା QUIC ପାଥ୍) କୁ ଗୋଟିଏ IP ସଂସ୍କରଣରେ ସୀମିତ ରଖେ।

**4**:

ନୂଆ [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) ଇନବାଉଣ୍ଡ ଓ ଆଉଟବାଉଣ୍ଡ ଫିଲ୍ଡ UPnP କିମ୍ବା NAT-PMP ମାଧ୍ୟମରେ ସ୍ଥାନୀୟ ଗେଟ୍‌ୱେରେ UDP ପୋର୍ଟ୍ ମ୍ୟାପିଂ ବଜାୟ ରଖେ। ଏହାକୁ ସମର୍ଥନ କରୁଥିବା ଗେଟ୍‌ୱେ ପଛରେ ହୋଲ୍ ପଞ୍ଚିଂ ଅଧିକ ନିର୍ଭରଯୋଗ୍ୟ ହୁଏ।

#### 1.14.0-alpha.40

* bridge ଆଉଟବାଉଣ୍ଡ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ `bridge` ଆଉଟବାଉଣ୍ଡ ହେଉଛି `direct` ର L3 ସମତୁଲ୍ୟ। ଏହା TUN କିମ୍ବା ଅନ୍ୟ L3 ଏଣ୍ଡପଏଣ୍ଟରୁ L3 ଟ୍ରାଫିକ୍ (TCP, UDP ଓ ICMP) L3 ରୁ L4 କୁ ରୂପାନ୍ତର ନକରି ସିଧାସଳଖ ନେଟୱର୍କ ଇଣ୍ଟରଫେସ୍ ଦେଇ ବାହାରକୁ ପଠାଏ। ଏଥିପାଇଁ ସ୍ୱତନ୍ତ୍ର ଅଧିକାର ଆବଶ୍ୟକ। Linux, macOS, ରୁଟ୍ ହୋଇଥିବା Android ଓ ଜେଲ୍‌ବ୍ରେକ୍ କରାଯାଇଥିବା iOS ରେ ଏହା ସମର୍ଥିତ।

[Bridge](/configuration/outbound/bridge/) ଦେଖନ୍ତୁ।

#### 1.14.0-alpha.39

* L3 ଫରୱାର୍ଡିଂ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

sing-box 1.13.0 ରେ ଆସିଥିବା ICMP ପ୍ରକ୍ସି ସମର୍ଥନ ଆଧାରରେ ଏବେ L3 ଇନବାଉଣ୍ଡ (TUN, WireGuard ଓ Tailscale) ରୁ TCP ଓ UDP ଟ୍ରାଫିକ୍ L3 ରୁ L4 କୁ ରୂପାନ୍ତର ନକରି L3 ସ୍ତରରେ ସିଧାସଳଖ WireGuard ଓ Tailscale ଏଣ୍ଡପଏଣ୍ଟକୁ ପଠାଯାଇପାରିବ।

[ପ୍ରି-ମ୍ୟାଚ୍](/configuration/shared/pre-match/) ଦେଖନ୍ତୁ।

#### 1.14.0-alpha.38

* Snell ପ୍ରୋଟୋକଲ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

Surge ମତରେ ଉତ୍ସ କୋଡ୍ ଗୋପନ ରଖିଲେ ଓ ବ୍ୟାପକ ପ୍ରଚଳନ ନହେଲେ [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) କୁ ଲୁଚାଇ ରଖାଯାଇପାରେ। କିନ୍ତୁ 2026 ରେ ଏହା ଆଉ ସମ୍ଭବ ନୁହେଁ। ତଥାପି Snell ରେ ଏମିତି କିଛି ସୁବିଧା ଅଛି ଯାହା ଅନ୍ୟ ଅନିୟମିତ ଟ୍ରାଫିକ୍ ପ୍ରୋଟୋକଲ୍‌ରେ ନାହିଁ। ଉଦାହରଣ ସ୍ୱରୂପ, TCP ର ସମସ୍ତ ଆଚରଣ ବଜାୟ ରଖି ମଲ୍ଟିପ୍ଲେକ୍ସିଂ କରିବା ସୁବିଧା ଓ ଟ୍ରାଫିକ୍ ଲକ୍ଷଣରେ ବିବିଧତା। ତେଣୁ ନୂଆ କରି ସବୁ ତିଆରି କରିବା ବଦଳରେ ଆମେ [Go ରେ ଏହାକୁ କାର୍ଯ୍ୟକାରୀ କରିଛୁ](https://github.com/SagerNet/sing-snell)। v5 QUIC ପ୍ରକ୍ସି ବ୍ୟତୀତ ଏଥିରେ ସମସ୍ତ ସୁବିଧା ରହିଛି। ଏହାର ଆଚରଣ ଯଥାସମ୍ଭବ ଅଫିସିଆଲ୍ କାର୍ଯ୍ୟାନ୍ୱୟନ ସହ ମେଳ ଖାଏ ଓ କାର୍ଯ୍ୟଦକ୍ଷତା ଅତି କମ୍‌ରେ ତାହା ସହ ସମାନ।

[Snell ଇନବାଉଣ୍ଡ](/configuration/inbound/snell/) ଓ [Snell ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/snell/) ଦେଖନ୍ତୁ।

#### 1.13.14

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-alpha.33

* iOS ଜେଲ୍‌ବ୍ରେକ୍ ରିଲିଜ୍ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

iOS [sing-box for Apple](/clients/apple/) କ୍ଲାଏଣ୍ଟର ନୂଆ ଜେଲ୍‌ବ୍ରେକ୍ ବିଲ୍ଡ ଉପଲବ୍ଧ। ରୁଟ୍‌ଲେସ୍ iOS 15.0+ ପାଇଁ ଏହା [GitHub Releases](https://github.com/SagerNet/sing-box/releases) ରୁ `.deb` ଭାବରେ ବଣ୍ଟନ ହୁଏ (`SFI-iphoneos-arm64.deb`)। App Store ଓ TestFlight ବିଲ୍ଡରେ ନଥିବା ଦୁଇଟି ସୁବିଧା ଏଥିରେ ଅଛି। ଏହା ଡିଭାଇସ୍‌ରେ [Tailscale SSH ସର୍ଭର](/configuration/endpoint/tailscale/#ssh_server) ଚଲାଇପାରେ ଏବଂ ରୁଟ୍ ଓ DNS ନିୟମରେ [ପ୍ରକ୍ରିୟା ମେଳ](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` ଇତ୍ୟାଦି) ସମର୍ଥନ କରେ।

#### 1.14.0-alpha.32

* API ସେବାରେ ଡ୍ୟାସବୋର୍ଡ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* USB/IP ସେବା ଯୋଗ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ [`dashboard`](/configuration/service/api/#dashboard) ବିକଳ୍ପ ସାହାଯ୍ୟରେ କନଫିଗର୍ କଲେ [sing-box API ସେବା](/configuration/service/api/) ଏବେ [sing-box-dashboard](/configuration/service/api/#dashboard) କୁ ଡାଉନଲୋଡ୍ ଓ ଅପ୍‌ଡେଟ୍ କରି ନିଜସ୍ୱ ଲିସେନର୍ ଦେଇ ସିଧାସଳଖ ପରିବେଷଣ କରିପାରେ।

**2**:

ନୂଆ [USB/IP ସର୍ଭର](/configuration/service/usbip-server/) ଓ [USB/IP କ୍ଲାଏଣ୍ଟ](/configuration/service/usbip-client/) ସେବା [USB/IP](https://usbip.sourceforge.net/) ପ୍ରୋଟୋକଲ୍ ଦେଇ USB ଡିଭାଇସ୍ ରପ୍ତାନି ଓ ଆମଦାନି କରନ୍ତି। ଏଗୁଡ଼ିକ [sing-usbip](https://github.com/SagerNet/sing-usbip) ଉପରେ ଆଧାରିତ, ଯାହା ମାନକ USB/IP ସହ ସୁସଙ୍ଗତ ରହି ହଟ୍‌ପ୍ଲଗ୍ ସୁବିଧା ଦିଏ। କନଫିଗରେସନ୍‌ରେ ଚୟନ କରାଯାଇଥିବା ସ୍ଥାନୀୟ ଡିଭାଇସ୍ (`provider: default`) Linux, Windows ଓ macOS ରେ CLI ମାଧ୍ୟମରେ ରପ୍ତାନି ହୁଏ। ଏଥିପାଇଁ ସ୍ୱତନ୍ତ୍ର ଅଧିକାର ଆବଶ୍ୟକ (macOS ରେ ଏହା ସହିତ CGO ବିଲ୍ଡ ଏବଂ System Integrity Protection ନିଷ୍କ୍ରିୟ ଥିବା ଆବଶ୍ୟକ)। `provider: dynamic` ବ୍ୟବହାର କଲେ ଏହା ବଦଳରେ macOS ଓ Android ର ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ କିମ୍ବା [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) ଚାଲୁଥିବା ସମୟରେ API ସେବା ମାଧ୍ୟମରେ ଡିଭାଇସ୍ ଯୋଗାଏ।

#### 1.14.0-alpha.31

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-alpha.30

* sing-box API ସେବା ଆରମ୍ଭ ହୋଇଛି **1**
* Apple/Android: ରିମୋଟ୍ ନିୟନ୍ତ୍ରଣ ସୁବିଧା ଆରମ୍ଭ ହୋଇଛି **2**
* sing-box Dashboard ଉପଲବ୍ଧ ହୋଇଛି **3**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ [sing-box API ସେବା](/configuration/service/api/) ଚାଲୁଥିବା sing-box ଇନଷ୍ଟାନ୍ସ୍‌ର ନିରୀକ୍ଷଣ ଓ ନିୟନ୍ତ୍ରଣ ପାଇଁ gRPC ସର୍ଭର। ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ ସ୍ଥାନୀୟ ଭାବରେ ବ୍ୟବହାର କରୁଥିବା ସମାନ ଇଣ୍ଟରଫେସ୍ ଏହା ପ୍ରଦାନ କରେ। ଏଥିରେ ସେବା ସ୍ଥିତି, ଲଗ୍, ଆଉଟବାଉଣ୍ଡ ଗ୍ରୁପ୍ (ଚୟନ ଓ URL ପରୀକ୍ଷା), Clash ମୋଡ୍, ସଂଯୋଗ ଟ୍ରାକିଂ ଏବଂ ନେଟୱର୍କ ଗୁଣବତ୍ତା ପରୀକ୍ଷା, STUN ପରୀକ୍ଷା ଓ Tailscale କାର୍ଯ୍ୟ ଭଳି ଟୁଲ୍ ରହିଛି।

**2**:

Apple ପ୍ଲାଟଫର୍ମ ଓ Android ର ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ ଏବେ API ସେବା ଚଲାଉଥିବା ରିମୋଟ୍ sing-box ଇନଷ୍ଟାନ୍ସ୍‌ଗୁଡ଼ିକୁ ନିୟନ୍ତ୍ରଣ କରିପାରେ। ସେଟିଂସ୍‌ରେ ରିମୋଟ୍ ସର୍ଭର (URL ଓ ଗୁପ୍ତ କୋଡ୍) ପରିଚାଳନା କରାଯାଏ। ତାପରେ ଡ୍ୟାସବୋର୍ଡ୍, ଲଗ୍, ସଂଯୋଗ, ଗ୍ରୁପ୍ ଓ ଟୁଲ୍ ପୃଷ୍ଠାରେ ସ୍ଥାନୀୟ ସେବା ଓ ରିମୋଟ୍ ଇନଷ୍ଟାନ୍ସ୍ ମଧ୍ୟରେ ବଦଳାଇହୁଏ।

**3**:

[sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) ହେଉଛି API ସେବା ପାଇଁ ନୂଆ ୱେବ୍ କ୍ଲାଏଣ୍ଟ, ଯାହା ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ ଭଳି ପ୍ରାୟ ସମାନ ଅନୁଭୂତି ଦିଏ। <http://sing-box-dashboard.sagernet.org> ରେ ସାର୍ବଜନୀନ ଇନଷ୍ଟାନ୍ସ୍ ଉପଲବ୍ଧ (ସର୍ଟକଟ୍: dash.sing-box.app)।

#### 1.14.0-alpha.29

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.13

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-alpha.27

* Tailscale SSH ସର୍ଭର ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[Tailscale](/configuration/endpoint/tailscale/#ssh_server) ଏଣ୍ଡପଏଣ୍ଟରେ [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) ଫିଲ୍ଡ ଯୋଗ କରାଯାଇଛି, ଯାହା tailnet ପୋର୍ଟ୍ 22 ରେ Tailscale SSH ସର୍ଭର ଚଲାଏ। Tailscale ଆଡମିନ୍ କନସୋଲ୍‌ର SSH ACL ଆକ୍ସେସ୍ ନିୟନ୍ତ୍ରଣ କରେ ଓ ପ୍ରତ୍ୟେକ ସଂଯୋଗକୁ ସ୍ଥାନୀୟ ବ୍ୟବହାରକାରୀଙ୍କ ସହ ମ୍ୟାପ୍ କରେ (ଆଚରଣ ପ୍ଲାଟଫର୍ମ ଅନୁସାରେ ଭିନ୍ନ, iOS ଓ tvOS ଏଯାଏଁ ସମର୍ଥିତ ନୁହେଁ)। ମୂଲ୍ୟ `true` (`{ "enabled": true }` ସହ ସମାନ) କିମ୍ବା [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) ଓ [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding) ଅତିରିକ୍ତ ଭାବରେ ସେଟ୍ କରୁଥିବା ଅବଜେକ୍ଟ୍ ହୋଇପାରେ।

#### 1.14.0-alpha.26

* Hysteria2 ପାଇଁ gecko ଓବ୍‌ଫସ୍କେସନ୍ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[Hysteria2 ଇନବାଉଣ୍ଡ](/configuration/inbound/hysteria2/#obfstype) ଓ [ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/hysteria2/#obfstype) ପାଇଁ ବିଦ୍ୟମାନ `salamander` ସହିତ ନୂଆ QUIC ଟ୍ରାଫିକ୍ ଓବ୍‌ଫସ୍କେସନ୍ ପ୍ରକାର ଭାବରେ `gecko` ଯୋଗ କରାଯାଇଛି। Gecko ରେ [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (ଡିଫଲ୍ଟ 512) ଓ [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (ଡିଫଲ୍ଟ 1200) ଫିଲ୍ଡ କନଫିଗର୍ କରିହୁଏ।

#### 1.14.0-alpha.25

* Tailscale ଏଣ୍ଡପଏଣ୍ଟ ଡାଏଲ୍ ଫିଲ୍ଡର ଅପ୍ରଚଳନ ପ୍ରତ୍ୟାହାର କରାଯାଇଛି ଓ `control_http_client` ହଟାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

`1.14.0-alpha.13` ରେ ଆସିଥିବା [Tailscale](/configuration/endpoint/tailscale/) ଏଣ୍ଡପଏଣ୍ଟର `control_http_client` ଫିଲ୍ଡ ହଟାଯାଇଛି ଏବଂ [ଡାଏଲ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/endpoint/tailscale/#ଡାଏଲ୍-ଫିଲ୍ଡଗୁଡ଼ିକ)ର ଅପ୍ରଚଳନ ପ୍ରତ୍ୟାହାର କରାଯାଇଛି।

#### 1.13.12

* naiveproxy ର ସଂସ୍କରଣ v148.0.7778.96-1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-alpha.22

* Hysteria Realm ସେବା ଏବଂ Hysteria2 NAT ଟ୍ରାଭର୍ସାଲ୍ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ [Hysteria Realm ସେବା](/configuration/service/hysteria-realm/) Hysteria2 NAT ଟ୍ରାଭର୍ସାଲ୍ ପାଇଁ ମିଳନ କେନ୍ଦ୍ର ଭାବରେ କାମ କରେ। NAT ପଛରେ ଥିବା Hysteria2 ସର୍ଭରଗୁଡ଼ିକ ନୂଆ [`realm`](/configuration/inbound/hysteria2/#realm) ଇନବାଉଣ୍ଡ ଫିଲ୍ଡ ସାହାଯ୍ୟରେ ରେଲ୍ମରେ ପଞ୍ଜୀକରଣ କରନ୍ତି। କ୍ଲାଏଣ୍ଟଗୁଡ଼ିକ ନୂଆ [`realm`](/configuration/outbound/hysteria2/#realm) ଆଉଟବାଉଣ୍ଡ ଫିଲ୍ଡ ସାହାଯ୍ୟରେ ରେଲ୍ମ ଦେଇ ସେମାନଙ୍କ ସହ ସଂଯୁକ୍ତ ହୁଅନ୍ତି।

#### 1.14.0-alpha.21

* TUN DNS ମୋଡ୍ ନିଜ ପସନ୍ଦ ଅନୁସାରେ ବଦଳାଇବାକୁ ଅନୁମତି ଦିଆଯାଇଛି ଏବଂ ଡିଫଲ୍ଟ ଭାବରେ ଇଣ୍ଟରଫେସ୍ DNS ହାଇଜ୍ୟାକ୍ ହୁଏ **1**
* mDNS DNS ସର୍ଭର ଯୋଗ କରାଯାଇଛି **2**
* `preferred_by` DNS ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି **3**
* ସ୍ଥାନୀୟ DNS ସର୍ଭର ପାଇଁ ପଡ଼ୋଶୀ ଆଧାରିତ ହୋଷ୍ଟ୍ ନାମ ରିଜୋଲ୍ୟୁସନ୍ ଯୋଗ କରାଯାଇଛି **4**
* NaiveProxy ର ସଂସ୍କରଣ 148.0.7778.96-1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ଅଧିକ TLS ସ୍ପୁଫିଂ ପଦ୍ଧତି ଓ ରୁଟ୍ ନିୟମ କାର୍ଯ୍ୟ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **5**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

TUN ଇନବାଉଣ୍ଡରେ [`dns_mode`](/configuration/inbound/tun/#dns_mode) ଓ [`dns_address`](/configuration/inbound/tun/#dns_address) ଯୋଗ କରାଯାଇଛି। ଡିଫଲ୍ଟ `hijack` ମୋଡ୍ ଏବେ ପ୍ଲାଟଫର୍ମର ନିଜସ୍ୱ ଇଣ୍ଟରଫେସ୍ DNS ସେଟ୍ କରେ (Linux ରେ `systemd-resolved`, Windows ଓ Apple ରେ ପ୍ରତ୍ୟେକ ଇଣ୍ଟରଫେସ୍ ପାଇଁ DNS) ଏବଂ ପ୍ଲାଟଫର୍ମ ସ୍ତରରେ DNS ହାଇଜ୍ୟାକିଂ ଇନଷ୍ଟଲ୍ କରେ (Linux ରେ `iproute2` ନିୟମ, `auto_redirect` ସକ୍ରିୟ ଥିଲେ nftables DNAT, Windows ରେ `strict_route` ସକ୍ରିୟ ଥିଲେ WFP ଫିଲ୍ଟର୍)।

**2**:

ନୂଆ [mDNS DNS ସର୍ଭର](/configuration/dns/server/mdns/) ସ୍ଥାନୀୟ ନେଟୱର୍କରେ ମଲ୍ଟିକାଷ୍ଟ୍ ମାଧ୍ୟମରେ କ୍ୱେରି ପଠାଏ। ଡିଫଲ୍ଟ [ସ୍ଥାନୀୟ DNS ସର୍ଭର](/configuration/dns/server/local/) ମଧ୍ୟ `*.local.` ଓ IPv4/IPv6 ଲିଙ୍କ୍-ଲୋକାଲ୍ ରିଭର୍ସ ଜୋନ୍ ରିଜଲ୍‌ଭ କରେ।

**3**:

ନୂଆ [`preferred_by`](/configuration/dns/rule/#preferred_by) DNS ନିୟମ ଆଇଟମ୍ ତାଲିକାଭୁକ୍ତ DNS ସର୍ଭରଗୁଡ଼ିକ ପସନ୍ଦ କରୁଥିବା ଡୋମେନ୍ ନାମ ମେଳାଏ। ସମର୍ଥିତ ସର୍ଭର ପ୍ରକାର ହେଲା `hosts`, `local`, `mdns`, `tailscale` ଓ `resolved`। [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) ଓ [Resolved](/configuration/dns/server/resolved/) ଉଦାହରଣ ପୃଷ୍ଠାରେ ପୂର୍ବ `evaluate` + `ip_accept_any` + `respond` ଢାଞ୍ଚା ବଦଳରେ ଏହି ନିୟମ ଆଇଟମ୍ ବ୍ୟବହାର କରିବାକୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି।

**4**:

ସ୍ଥାନୀୟ DNS ସର୍ଭରରେ [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) ଯୋଗ କରାଯାଇଛି। ତାଲିକାଭୁକ୍ତ ସଫିକ୍ସ (ପ୍ରତ୍ୟେକ `.` ରୁ ଆରମ୍ଭ) ଅଧୀନରେ ଗୋଟିଏ ଲେବଲ୍ ଥିବା ହୋଷ୍ଟ୍ ପାଇଁ A/AAAA କ୍ୱେରିର ଉତ୍ତର ଅପଷ୍ଟ୍ରିମ୍ ବଦଳରେ [ପଡ଼ୋଶୀ ରିଜଲ୍‌ଭର୍](/configuration/shared/neighbor/) ରୁ ମିଳେ (ଉଦାହରଣ `[".", ".lan"]`)।

**5**:

`wrong-ack`, `wrong-md5` ଓ `wrong-timestamp` [ସ୍ପୁଫିଂ ପଦ୍ଧତି](/configuration/shared/tls/#spoof_method) ଯୋଗ କରାଯାଇଛି। ଆଉଟବାଉଣ୍ଡ TLS ସେଟିଂସ୍ ବିନା ପ୍ରତ୍ୟେକ ନିୟମରେ TLS ସ୍ପୁଫିଂ କରିବାକୁ ରୁଟ୍ ନିୟମ କାର୍ଯ୍ୟରେ [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) / [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) ମଧ୍ୟ ଯୋଗ କରାଯାଇଛି।

#### 1.14.0-alpha.20

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-alpha.19

* ଫର୍ମାଟ୍ କଲାବେଳେ ମନ୍ତବ୍ୟଗୁଡ଼ିକ ସୁରକ୍ଷିତ ରହେ
* SSH ଆଉଟବାଉଣ୍ଡ ପାଇଁ ସାଇଫର୍, MAC ଓ କୀ ବିନିମୟ ଆଲଗୋରିଦମ୍ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **1**
* DNS କ୍ୱେରି ଟାଇମ୍‌ଆଉଟ୍ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[SSH](/configuration/outbound/ssh/#cipher) ଦେଖନ୍ତୁ।

**2**:

[`dns.timeout`](/configuration/dns/#timeout) ଯୋଗ କରାଯାଇଛି। [DNS ନିୟମ କାର୍ଯ୍ୟ](/configuration/dns/rule_action/#timeout) ଓ [`resolve` ରୁଟ୍ ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#timeout) ମାଧ୍ୟମରେ ପ୍ରତ୍ୟେକ କ୍ୱେରି ପାଇଁ ଏହାକୁ ବଦଳାଇହେବ। [`domain_resolver`](/configuration/shared/dial/#domain_resolver) ରେ `timeout` ଫିଲ୍ଡ ମଧ୍ୟ ଯୋଗ କରାଯାଇଛି।

#### 1.14.0-alpha.18

* Windows TLS ଇଞ୍ଜିନ୍ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଆଉଟବାଉଣ୍ଡ TLS [`engine`](/configuration/shared/tls/#engine) ର ନୂଆ `windows` ମୂଲ୍ୟ SSPI ସାହାଯ୍ୟରେ Schannel ଦେଇ TLS ହ୍ୟାଣ୍ଡସେକ୍ ପଠାଏ। କେବଳ Windows ବିଲ୍ଡ 17763 କିମ୍ବା ପରବର୍ତ୍ତୀ ସଂସ୍କରଣରେ ଉପଲବ୍ଧ (Windows 10 ସଂସ୍କରଣ 1809, Windows Server 2019 କିମ୍ବା ପରବର୍ତ୍ତୀ ସଂସ୍କରଣ)। TLS 1.3 କେବଳ Windows 11 କିମ୍ବା Windows Server 2022 ଓ ପରବର୍ତ୍ତୀ ସଂସ୍କରଣରେ ନିର୍ଦ୍ଧାରିତ ହୁଏ।

#### 1.13.11

* 1.13.9 ରେ ଦେଖାଦେଇଥିବା ପ୍ରକ୍ରିୟା ସନ୍ଧାନ ବିଫଳ ହେବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-alpha.16

* IP ଠିକଣା ସାର୍ଟିଫିକେଟ୍ ପାଇଁ ACME ପ୍ରୋଫାଇଲ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[ACME ସାର୍ଟିଫିକେଟ୍ ପ୍ରଦାନକାରୀ](/configuration/shared/certificate-provider/acme/#profile) ଦେଖନ୍ତୁ।

#### 1.13.10

* 1.13.9 ରେ ଦେଖାଦେଇଥିବା ପ୍ରକ୍ରିୟା ସନ୍ଧାନ ବିଫଳ ହେବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

#### 1.14.0-alpha.15

* Tailscale DNS ରେ ସନ୍ଧାନ ଡୋମେନ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[Tailscale DNS ସର୍ଭର](/configuration/dns/server/tailscale/#accept_search_domain) ଦେଖନ୍ତୁ।

#### 1.13.9

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-alpha.13

* HTTP କ୍ଲାଏଣ୍ଟ ଏକୀକୃତ କରାଯାଇଛି **1**
* Apple HTTP ଓ TLS ଇଞ୍ଜିନ୍ ଯୋଗ କରାଯାଇଛି **2**
* HTTP/2 ଓ QUIC ପାରାମିଟର୍ ଏକୀକୃତ କରାଯାଇଛି **3**
* TLS ସ୍ପୁଫିଂ ଯୋଗ କରାଯାଇଛି **4**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ ଶୀର୍ଷ ସ୍ତରର [`http_clients`](/configuration/shared/http-client/) ବିକଳ୍ପ ପୁନଃବ୍ୟବହାରଯୋଗ୍ୟ HTTP କ୍ଲାଏଣ୍ଟ (ଇଞ୍ଜିନ୍, ସଂସ୍କରଣ, ଡାଏଲର୍, TLS, HTTP/2 ଓ QUIC ପାରାମିଟର୍) ନିର୍ଦ୍ଧାରଣ କରେ। ଆଉଟବାଉଣ୍ଡ HTTP ଅନୁରୋଧ କରୁଥିବା ଉପାଦାନଗୁଡ଼ିକ, ଯଥା ରିମୋଟ୍ ନିୟମ ସେଟ୍, ACME ଓ Cloudflare Origin CA ସାର୍ଟିଫିକେଟ୍ ପ୍ରଦାନକାରୀ DERP `verify_client_url` ଏବଂ Tailscale `control_http_client`, ଏବେ ପୂର୍ବର ଇନଲାଇନ୍ ଡାଏଲ୍ ଓ TLS ଫିଲ୍ଡ ବଦଳରେ ଇନଲାଇନ୍ HTTP କ୍ଲାଏଣ୍ଟ ଅବଜେକ୍ଟ୍ କିମ୍ବା `http_clients` ଏଣ୍ଟ୍ରିର ଟ୍ୟାଗ୍ ଗ୍ରହଣ କରନ୍ତି।

[`route.default_http_client`](/configuration/route/#default_http_client) ରିମୋଟ୍ ନିୟମ ସେଟ୍ ପାଇଁ ଡିଫଲ୍ଟ HTTP କ୍ଲାଏଣ୍ଟ ବାଛେ। ଖାଲି ଥିଲେ ପ୍ରଥମ `http_clients` ଏଣ୍ଟ୍ରି ବ୍ୟବହାର କରାଯାଏ। ପୁରୁଣା ଫଲ୍‌ବ୍ୟାକ୍ (`http_clients` ସମ୍ପୂର୍ଣ୍ଣ ଭାବରେ ଖାଲି ଥିଲେ ଡିଫଲ୍ଟ ଆଉଟବାଉଣ୍ଡ ବ୍ୟବହାର) ଅପ୍ରଚଳିତ ହୋଇଛି। ପୁରୁଣା `download_detour` ରିମୋଟ୍ ନିୟମ ସେଟ୍ ବିକଳ୍ପ ଓ Tailscale ଏଣ୍ଡପଏଣ୍ଟର ପୁରୁଣା ଡାଏଲର୍ ଫିଲ୍ଡ ସହ ଏହା sing-box 1.16.0 ରେ ହଟାଯିବ।

**2**:

Apple ପ୍ଲାଟଫର୍ମରେ ଦୁଇଟି ସ୍ୱତନ୍ତ୍ର ସ୍ଥାନରେ ନୂଆ `apple` ଇଞ୍ଜିନ୍ ଉପଲବ୍ଧ:

* [HTTP କ୍ଲାଏଣ୍ଟ `engine`](/configuration/shared/http-client/#engine) — `NSURLSession` ଦେଇ HTTP ଅନୁରୋଧ ପଠାଏ।
* ଆଉଟବାଉଣ୍ଡ TLS [`engine`](/configuration/shared/tls/#engine) — ସିଧା TCP TLS କ୍ଲାଏଣ୍ଟ ସଂଯୋଗ ପାଇଁ `Network.framework` ଦେଇ TLS ହ୍ୟାଣ୍ଡସେକ୍ ପଠାଏ।

ଉଭୟ ଇଞ୍ଜିନ୍‌ର ପ୍ଲାଟଫର୍ମ ସମ୍ବନ୍ଧୀୟ ସୀମାବଦ୍ଧତା ପ୍ରତ୍ୟେକ ଫିଲ୍ଡର ବିବରଣୀରେ ଦିଆଯାଇଛି।

**3**:

QUIC ଆଧାରିତ ଆଉଟବାଉଣ୍ଡ ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/), [TUIC](/configuration/outbound/tuic/)) ଓ HTTP/2 କିମ୍ବା HTTP/3 ଚଲାଉଥିବା HTTP କ୍ଲାଏଣ୍ଟ ଏବେ ସମାନ [HTTP/2](/configuration/shared/http2/) ଓ [QUIC](/configuration/shared/quic/) ପାରାମିଟର୍ (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`) ବ୍ୟବହାର କରନ୍ତି।

ଏଥିରେ Hysteria v1 ର ଟ୍ୟୁନିଂ ଫିଲ୍ଡ `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` ଓ `disable_mtu_discovery` ଅପ୍ରଚଳିତ ହୋଇଛି। ଏଗୁଡ଼ିକ sing-box 1.16.0 ରେ ହଟାଯିବ।

**4**:

ଆଉଟବାଉଣ୍ଡ TLS ରେ [`spoof`](/configuration/shared/tls/#spoof) ଓ [`spoof_method`](/configuration/shared/tls/#spoof_method) ଫିଲ୍ଡ ଯୋଗ କରାଯାଇଛି। ସକ୍ରିୟ ହେଲେ SNI ଫିଲ୍ଟର୍ କରୁଥିବା ମିଡଲ୍‌ବକ୍ସକୁ ଭ୍ରମିତ କରିବା ପାଇଁ ପ୍ରକୃତ ହ୍ୟାଣ୍ଡସେକ୍ ପୂର୍ବରୁ ଅନୁମୋଦିତ SNI ଥିବା ନକଲି ClientHello ପଠାଯାଏ। Linux ଓ macOS ରେ `CAP_NET_RAW` + `CAP_NET_ADMIN` କିମ୍ବା ରୁଟ୍ ଅଧିକାର ଏବଂ Windows ରେ Administrator ଅଧିକାର ଆବଶ୍ୟକ (ARM64 ସମର୍ଥିତ ନୁହେଁ)। ସର୍ଭର ନାମ ଭାବରେ ସିଧା IP ଠିକଣା ଦେଲେ ପ୍ରତ୍ୟାଖ୍ୟାନ କରାଯାଏ।

#### 1.14.0-alpha.12

* ଠିକଣା ପ୍ରକାର କନଫିଗର୍ ହୋଇନଥିଲେ fake-ip DNS ସର୍ଭର ଏବେ ଠିକ୍‌ଭାବରେ SUCCESS ଫେରାଏ
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.8

* naiveproxy ର ସଂସ୍କରଣ v147.0.7727.49-1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ଠିକଣା ପ୍ରକାର କନଫିଗର୍ ହୋଇନଥିଲେ fake-ip DNS ସର୍ଭର ଏବେ ଠିକ୍‌ଭାବରେ SUCCESS ଫେରାଏ
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-alpha.11

* ଅପ୍ଟିମିଷ୍ଟିକ୍ DNS କ୍ୟାଶ୍ ଯୋଗ କରାଯାଇଛି **1**
* NaiveProxy ର ସଂସ୍କରଣ 147.0.7727.49 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଅପ୍ଟିମିଷ୍ଟିକ୍ DNS କ୍ୟାଶ୍ ମିଆଦ ସରିଥିବା କ୍ୟାଶ୍ ଉତ୍ତର ତୁରନ୍ତ ଫେରାଇ ଏହାକୁ ପୃଷ୍ଠଭୂମିରେ ଅପ୍‌ଡେଟ୍ କରେ। ଏଥିରେ ବାରମ୍ବାର ହେଉଥିବା କ୍ୱେରିର ଦୀର୍ଘ ବିଳମ୍ବ କମେ। DNS ବିକଳ୍ପରେ [`optimistic`](/configuration/dns/#optimistic) ଦ୍ୱାରା ଏହା ସକ୍ରିୟ ହୁଏ ଏବଂ ନୂଆ [`store_dns`](/configuration/experimental/cache-file/#store_dns) କ୍ୟାଶ୍ ଫାଇଲ୍ ବିକଳ୍ପ ଦ୍ୱାରା ପୁନଃଆରମ୍ଭ ପରେ ମଧ୍ୟ ରହିପାରେ। DNS ନିୟମ କାର୍ଯ୍ୟ ଓ `resolve` ରୁଟ୍ ନିୟମ କାର୍ଯ୍ୟରେ ପ୍ରତ୍ୟେକ କ୍ୱେରି ପାଇଁ [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) ଫିଲ୍ଡ ମଧ୍ୟ ଉପଲବ୍ଧ।

ଏଥିରେ `independent_cache` DNS ବିକଳ୍ପ ଓ `store_rdrc` କ୍ୟାଶ୍ ଫାଇଲ୍ ବିକଳ୍ପ (ଏହା ବଦଳରେ `store_dns`) ଅପ୍ରଚଳିତ ହୋଇଛି। ଉଭୟ sing-box 1.16.0 ରେ ହଟାଯିବ। [ମାଇଗ୍ରେସନ୍](/migration/#ସ୍ୱାଧୀନ-dns-କ୍ୟାଶ୍-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-independent-dns-cache) ଦେଖନ୍ତୁ।

#### 1.14.0-alpha.10

* `evaluate` DNS ନିୟମ କାର୍ଯ୍ୟ ଓ ଉତ୍ତର ମେଳାଇବା ପାଇଁ ଫିଲ୍ଡ ଯୋଗ କରାଯାଇଛି **1**
* ଆଭ୍ୟନ୍ତରୀଣ DNS ସନ୍ଧାନରେ ମଧ୍ୟ ଏବେ `ip_version` ଓ `query_type` କାର୍ଯ୍ୟକାରୀ ହୁଅନ୍ତି **2**
* ରୁଟ୍, DNS ଓ ହେଡଲେସ୍ ନିୟମରେ `package_name_regex` ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି **3**
* cloudflared ଇନବାଉଣ୍ଡ ଯୋଗ କରାଯାଇଛି **4**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଉତ୍ତର ମେଳାଇବା ଫିଲ୍ଡଗୁଡ଼ିକ ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) ଓ [`response_extra`](/configuration/dns/rule/#response_extra)) ମୂଲ୍ୟାଙ୍କନ ହୋଇଥିବା DNS ଉତ୍ତର ସହ ମେଳ ଯାଞ୍ଚ କରନ୍ତି। ନୂଆ [`match_response`](/configuration/dns/rule/#match_response) ଫିଲ୍ଡ ଏଗୁଡ଼ିକୁ ନିୟନ୍ତ୍ରଣ କରେ ଏବଂ ପୂର୍ବରୁ ଚାଲିଥିବା [`evaluate`](/configuration/dns/rule_action/#evaluate) DNS ନିୟମ କାର୍ଯ୍ୟ ଏଥିରେ ତଥ୍ୟ ଭରେ। ମୂଲ୍ୟାଙ୍କିତ ଉତ୍ତର ମଧ୍ୟ [`respond`](/configuration/dns/rule_action/#respond) କାର୍ଯ୍ୟ ଦ୍ୱାରା ସିଧାସଳଖ ଫେରାଇ ଦିଆଯାଇପାରିବ।

ଏହା ସହ DNS ନିୟମର ପୁରୁଣା ଠିକଣା ଫିଲ୍ଟର୍ ଫିଲ୍ଡ (`match_response` ବିନା `ip_cidr`, `ip_is_private`), ପୁରୁଣା `strategy` DNS ନିୟମ କାର୍ଯ୍ୟ ବିକଳ୍ପ ଓ ପୁରୁଣା `rule_set_ip_cidr_accept_empty` DNS ନିୟମ ଆଇଟମ୍ ଅପ୍ରଚଳିତ ହୋଇଛି। ତିନୋଟିଯାକ sing-box 1.16.0 ରେ ହଟାଯିବ। [ମାଇଗ୍ରେସନ୍](/migration/#ଠିକଣା-ଫିଲ୍ଟର୍-ଫିଲ୍ଡଗୁଡ଼ିକୁ-ଉତ୍ତର-ମ୍ୟାଚିଂକୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-address-filter-fields-to-response-matching) ଦେଖନ୍ତୁ।

**2**:

DNS ନିୟମର `ip_version` ଓ `query_type` ସହିତ ସୂଚିତ ନିୟମ ସେଟ୍‌ର `query_type` ଏବେ ପ୍ରତ୍ୟେକ DNS ନିୟମ ମୂଲ୍ୟାଙ୍କନ ସମୟରେ କାର୍ଯ୍ୟକାରୀ ହୁଏ। ନିର୍ଦ୍ଦିଷ୍ଟ DNS ସର୍ଭରକୁ ଲକ୍ଷ୍ୟ କରୁନଥିବା ଆଭ୍ୟନ୍ତରୀଣ ଡୋମେନ୍ ରିଜୋଲ୍ୟୁସନ୍‌ରୁ ମିଳୁଥିବା ମେଳ ମଧ୍ୟ ଏଥିରେ ଅନ୍ତର୍ଭୁକ୍ତ (ଉଦାହରଣ ପାଇଁ, `server` ସେଟ୍ ନଥିବା `resolve` ରୁଟ୍ ନିୟମ କାର୍ଯ୍ୟ)। ସମାନ DNS କନଫିଗରେସନ୍‌ରେ ଏହି ଫିଲ୍ଡ ସହ **1** ରେ ଅପ୍ରଚଳିତ ଘୋଷିତ ଯେକୌଣସି ପୁରୁଣା DNS ଫିଲ୍ଡ ବ୍ୟବହାର ଆଉ ସମର୍ଥିତ ନୁହେଁ ଏବଂ ଆରମ୍ଭ ସମୟରେ ଏପରି କନଫିଗରେସନ୍ ପ୍ରତ୍ୟାଖ୍ୟାନ ହୁଏ। [ମାଇଗ୍ରେସନ୍](/migration/#dns-ନିୟମରେ-ip_version-ଓ-query_type-ଆଚରଣ-ପରିବର୍ତ୍ତନ-ip_version-and-query_type-behavior-changes-in-dns-rules) ଦେଖନ୍ତୁ।

**3**:

[ରୁଟ୍ ନିୟମ](/configuration/route/rule/#package_name_regex), [DNS ନିୟମ](/configuration/dns/rule/#package_name_regex) ଓ [ହେଡଲେସ୍ ନିୟମ](/configuration/rule-set/headless-rule/#package_name_regex) ଦେଖନ୍ତୁ।

**4**:

[Cloudflared](/configuration/inbound/cloudflared/) ଦେଖନ୍ତୁ।

#### 1.13.7

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.6

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-alpha.8

* Hysteria2 ପାଇଁ BBR ପ୍ରୋଫାଇଲ୍ ଓ ଅନିୟମିତ ହପ୍ ବ୍ୟବଧାନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[Hysteria2 ଇନବାଉଣ୍ଡ](/configuration/inbound/hysteria2/#bbr_profile) ଓ [Hysteria2 ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/hysteria2/#bbr_profile) ଦେଖନ୍ତୁ।

#### 1.13.5

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-alpha.7

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.4

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-alpha.4

* ACME ସମର୍ଥନକୁ ସାର୍ଟିଫିକେଟ୍ ପ୍ରଦାନକାରୀ ବ୍ୟବସ୍ଥାରେ ପୁନର୍ଗଠନ କରାଯାଇଛି **1**
* Cloudflare Origin CA ସାର୍ଟିଫିକେଟ୍ ପ୍ରଦାନକାରୀ ଯୋଗ କରାଯାଇଛି **2**
* Tailscale ସାର୍ଟିଫିକେଟ୍ ପ୍ରଦାନକାରୀ ଯୋଗ କରାଯାଇଛି **3**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[ସାର୍ଟିଫିକେଟ୍ ପ୍ରଦାନକାରୀ](/configuration/shared/certificate-provider/) ଓ [ମାଇଗ୍ରେସନ୍](/migration/#ଇନଲାଇନ୍-acme-କୁ-ସାର୍ଟିଫିକେଟ୍-ପ୍ରଦାନକାରୀକୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-inline-acme-to-certificate-provider) ଦେଖନ୍ତୁ।

**2**:

[Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca) ଦେଖନ୍ତୁ।

**3**:

[Tailscale](/configuration/shared/certificate-provider/tailscale) ଦେଖନ୍ତୁ।

#### 1.13.3

* ରିଲିଜ୍‌ରେ OpenWrt ଓ Alpine APK ପ୍ୟାକେଜ୍ ଯୋଗ କରାଯାଇଛି **1**
* macOS 10.13 High Sierra କୁ ବ୍ୟାକ୍‌ପୋର୍ଟ୍ କରାଯାଇଛି **2**
* OCM ସେବା: Responses API ରେ WebSocket ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **3**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

`openwrt` ପ୍ରିଫିକ୍ସ ଥିବା OpenWrt APK ଠାରୁ ଅଲଗା ଚିହ୍ନିବାକୁ Alpine APK ଫାଇଲ୍ ନାମରେ `linux` ବ୍ୟବହାର କରାଯାଏ:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

ପୁରୁଣା macOS ବାଇନାରୀ (`-legacy-macos-10.13` ସଫିକ୍ସ ସହିତ) ଏବେ macOS 10.13 High Sierra ସମର୍ଥନ କରେ। ଏହା [SagerNet/go](https://github.com/SagerNet/go) ର ପ୍ୟାଚ୍ ସହିତ Go 1.25 ବ୍ୟବହାର କରି ବିଲ୍ଡ ହୋଇଛି।

**3**:

[OCM](/configuration/service/ocm) ଦେଖନ୍ତୁ।

#### 1.12.24

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.14.0-alpha.2

* ରିଲିଜ୍‌ରେ OpenWrt ଓ Alpine APK ପ୍ୟାକେଜ୍ ଯୋଗ କରାଯାଇଛି **1**
* macOS 10.13 High Sierra କୁ ବ୍ୟାକ୍‌ପୋର୍ଟ୍ କରାଯାଇଛି **2**
* OCM ସେବା: Responses API ରେ WebSocket ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **3**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

`openwrt` ପ୍ରିଫିକ୍ସ ଥିବା OpenWrt APK ଠାରୁ ଅଲଗା ଚିହ୍ନିବାକୁ Alpine APK ଫାଇଲ୍ ନାମରେ `linux` ବ୍ୟବହାର କରାଯାଏ:

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

ପୁରୁଣା macOS ବାଇନାରୀ (`-legacy-macos-10.13` ସଫିକ୍ସ ସହିତ) ଏବେ macOS 10.13 High Sierra ସମର୍ଥନ କରେ। ଏହା [SagerNet/go](https://github.com/SagerNet/go) ର ପ୍ୟାଚ୍ ସହିତ Go 1.25 ବ୍ୟବହାର କରି ବିଲ୍ଡ ହୋଇଛି।

**3**:

[OCM](/configuration/service/ocm) ଦେଖନ୍ତୁ।

#### 1.14.0-alpha.1

* `source_mac_address` ଓ `source_hostname` ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି **1**
* `include_mac_address` ଓ `exclude_mac_address` TUN ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **2**
* NaiveProxy ର ସଂସ୍କରଣ 145.0.7632.159 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **3**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ପଡ଼ୋଶୀ ରିଜୋଲ୍ୟୁସନ୍ ମାଧ୍ୟମରେ MAC ଠିକଣା ଓ ହୋଷ୍ଟ୍ ନାମ ଅନୁସାରେ LAN ଡିଭାଇସ୍ ମେଳାଇବା ପାଇଁ ନୂଆ ନିୟମ ଆଇଟମ୍। Linux ଓ macOS ରେ ଏବଂ Android ଓ macOS ର ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟରେ ସମର୍ଥିତ।

[ରୁଟ୍ ନିୟମ](/configuration/route/rule/#source_mac_address), [DNS ନିୟମ](/configuration/dns/rule/#source_mac_address) ଓ [ପଡ଼ୋଶୀ ରିଜୋଲ୍ୟୁସନ୍](/configuration/shared/neighbor/) ଦେଖନ୍ତୁ।

**2**:

MAC ଠିକଣା ଅନୁସାରେ TUN ରୁଟିଂରେ ଡିଭାଇସ୍ ସୀମିତ ରଖନ୍ତୁ କିମ୍ବା ବାଦ ଦିଅନ୍ତୁ। କେବଳ Linux ରେ `auto_route` ଓ `auto_redirect` ସକ୍ରିୟ ଥିଲେ ସମର୍ଥିତ।

[TUN](/configuration/inbound/tun/#include_mac_address) ଦେଖନ୍ତୁ।

**3**:

ଏହା NaiveProxy ର ଅଫିସିଆଲ୍ ଅପ୍‌ଡେଟ୍ ନୁହେଁ। ଏହା Project S ରକ୍ଷଣାବେକ୍ଷଣ କରୁଥିବା Chromium କୋଡ୍‌ବେସ୍‌ର ଅପ୍‌ଡେଟ୍।

#### 1.13.2

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.14

* ତ୍ରୁଟି ସୁଧାରଗୁଡ଼ିକ ବ୍ୟାକ୍‌ପୋର୍ଟ୍ କରାଯାଇଛି

#### 1.13.0

1.12 ପରଠାରୁ ଗୁରୁତ୍ୱପୂର୍ଣ୍ଣ ପରିବର୍ତ୍ତନଗୁଡ଼ିକ:

* NaiveProxy ଆଉଟବାଉଣ୍ଡ ଯୋଗ କରାଯାଇଛି **1**
* `auto_redirect` ରେ ପ୍ରି-ମ୍ୟାଚ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* `auto_redirect` ଉନ୍ନତ କରାଯାଇଛି **3**
* Chrome Root Store ସାର୍ଟିଫିକେଟ୍ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **4**
* ACME DNS-01 ଚ୍ୟାଲେଞ୍ଜ୍ ପ୍ରଦାନକାରୀ ପାଇଁ ନୂଆ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **5**
* Linux ଓ Windows ରେ Wi-Fi ସ୍ଥିତି ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **6**
* TLS ବିକଳ୍ପରେ କର୍ଭ୍ ପସନ୍ଦ, ପିନ୍ ହୋଇଥିବା ସାର୍ବଜନୀନ କୀ SHA256, mTLS ଓ ECH `query_server_name` ଯୋଗ କରାଯାଇଛି **7**
* kTLS ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **8**
* ICMP ଇକୋ (ping) ପ୍ରକ୍ସି ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **9**
* `interface_address`, `network_interface_address` ଓ `default_interface_address` ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି **10**
* `preferred_by` ରୁଟ୍ ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି **11**
* `local` DNS ସର୍ଭର ଉନ୍ନତ କରାଯାଇଛି **12**
* ଲିସେନ୍ ଓ ଡାଏଲ୍ ଫିଲ୍ଡରେ `disable_tcp_keep_alive`, `tcp_keep_alive` ଓ `tcp_keep_alive_interval` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **13**
* ଡାଏଲ୍ ଫିଲ୍ଡରେ `bind_address_no_port` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **14**
* Tailscale ଏଣ୍ଡପଏଣ୍ଟରେ ସିଷ୍ଟମ୍ ଇଣ୍ଟରଫେସ୍, ରିଲେ ସର୍ଭର ଓ ଟ୍ୟାଗ୍ ଘୋଷଣା ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **15**
* Claude Code Multiplexer ସେବା ଯୋଗ କରାଯାଇଛି **16**
* OpenAI Codex Multiplexer ସେବା ଯୋଗ କରାଯାଇଛି **17**
* Apple/Android: GUI ପୁନର୍ଗଠନ କରାଯାଇଛି
* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) ମାଧ୍ୟମରେ କନଫିଗରେସନ୍ ଶେୟାର କରିବା ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* Android: Xposed ମାଧ୍ୟମରେ VPN ଚିହ୍ନଟ ରୋକିବା ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* go1.23 ପାଇଁ ସମର୍ଥନ ବନ୍ଦ କରାଯାଇଛି **18**
* Android 5.0 ପାଇଁ ସମର୍ଥନ ବନ୍ଦ କରାଯାଇଛି **19**
* uTLS ର ସଂସ୍କରଣ v1.8.2 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **20**
* quic-go ର ସଂସ୍କରଣ v0.59.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* gVisor ର ସଂସ୍କରଣ v20250811 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* Tailscale ର ସଂସ୍କରଣ v1.92.4 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

**1**:

NaiveProxy ଆଉଟବାଉଣ୍ଡ ଏବେ QUIC, ECH, TCP ଉପରେ UDP ଏବଂ କନଫିଗର୍ କରିହେଉଥିବା QUIC କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ ସମର୍ଥନ କରେ।

କେବଳ Apple ପ୍ଲାଟଫର୍ମ, Android, Windows ଓ କିଛି Linux ଆର୍କିଟେକ୍ଚର୍‌ରେ ଉପଲବ୍ଧ। ପ୍ରତ୍ୟେକ Windows ରିଲିଜ୍‌ରେ `libcronet.dll` ରହିଛି। ଫାଇଲ୍‌ଟି `sing-box.exe` ଥିବା ଡିରେକ୍ଟୋରୀରେ କିମ୍ବା `PATH` ରେ ତାଲିକାଭୁକ୍ତ ଡିରେକ୍ଟୋରୀରେ ଅଛି ବୋଲି ନିଶ୍ଚିତ କରନ୍ତୁ।

[NaiveProxy ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/naive/) ଦେଖନ୍ତୁ।

**2**:

`auto_redirect` ସାହାଯ୍ୟରେ ଆପଣ ଏବେ ରୁଟିଂ ନିୟମ ଅନୁସାରେ ସଂଯୋଗ ପାଇଁ sing-box କୁ ବାଇପାସ୍ କରିପାରିବେ।

ଏହି ସୁବିଧା ପାଇଁ ନୂଆ `bypass` ନିୟମ କାର୍ଯ୍ୟ ଯୋଗ କରାଯାଇଛି। ପ୍ରି-ମ୍ୟାଚ୍ ସମୟରେ ମେଳ ଖାଇଲେ ସଂଯୋଗ sing-box କୁ ବାଇପାସ୍ କରି ସିଧାସଳଖ ସ୍ଥାପିତ ହେବ।

ଏହି ସୁବିଧା ପାଇଁ `auto_redirect` ସକ୍ରିୟ ଥିବା Linux ଆବଶ୍ୟକ।

[ପ୍ରି-ମ୍ୟାଚ୍](/configuration/shared/pre-match/) ଓ [ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#bypass) ଦେଖନ୍ତୁ।

**3**:

ସୁସଙ୍ଗତତା ସମସ୍ୟା ସମାଧାନ କରିବାକୁ `auto_redirect` ଏବେ ଡିଫଲ୍ଟ ଭାବରେ MPTCP ସଂଯୋଗ ପ୍ରତ୍ୟାଖ୍ୟାନ କରେ। ନୂଆ `exclude_mptcp` ବିକଳ୍ପ ମାଧ୍ୟମରେ ଆପଣ ଏହାକୁ ବଦଳାଇ sing-box ବାଇପାସ୍ କରିପାରିବେ।

ସିଷ୍ଟମ୍ ଡିଫଲ୍ଟ ନିୟମ (32766: main, 32767: default) ପରେ ଯାଞ୍ଚ ହେଉଥିବା ଫଲ୍‌ବ୍ୟାକ୍ iproute2 ନିୟମ ଯୋଗ କରାଯାଇଛି। ସିଷ୍ଟମ୍ ଟେବୁଲ୍‌ରେ କୌଣସି ରୁଟ୍ ନମିଳିଲେ ଏହା ଟ୍ରାଫିକ୍ sing-box ଟେବୁଲ୍‌କୁ ପଠାଇବା ସୁନିଶ୍ଚିତ କରେ। `auto_redirect_iproute2_fallback_rule_index` ମାଧ୍ୟମରେ ନିୟମ ଇଣ୍ଡେକ୍ସ ବଦଳାଇହୁଏ (ଡିଫଲ୍ଟ: 32768)।

[TUN](/configuration/inbound/tun/#exclude_mptcp) ଦେଖନ୍ତୁ।

**4**:

`mozilla` ସହିତ ନୂଆ ସାର୍ଟିଫିକେଟ୍ ଷ୍ଟୋର୍ ବିକଳ୍ପ ଭାବରେ `chrome` ଯୋଗ କରାଯାଇଛି। ଉଭୟ ଷ୍ଟୋର୍ ଚୀନ୍‌ରେ ଥିବା CA ର ସାର୍ଟିଫିକେଟ୍ ବାଦ ଦିଅନ୍ତି।

[ସାର୍ଟିଫିକେଟ୍](/configuration/certificate/#store) ଦେଖନ୍ତୁ।

**5**:

[DNS-01 ଚ୍ୟାଲେଞ୍ଜ୍](/configuration/shared/dns01_challenge/) ଦେଖନ୍ତୁ।

**6**:

`wifi_ssid` ଓ `wifi_bssid` ଆଧାରିତ ରୁଟିଂ ନିୟମ ସକ୍ରିୟ କରିବାକୁ sing-box ଏବେ Linux ଓ Windows ରେ Wi-Fi ସ୍ଥିତି ଉପରେ ନଜର ରଖିପାରେ।

[Wi-Fi ସ୍ଥିତି](/configuration/shared/wifi-state/) ଦେଖନ୍ତୁ।

**7**:

[TLS](/configuration/shared/tls/) ଦେଖନ୍ତୁ।

**8**:

TLS ଇନବାଉଣ୍ଡରେ `kernel_tx` ଓ `kernel_rx` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି। TLS 1.3 ସହ Linux 5.1+ ରେ `splice(2)` ମାଧ୍ୟମରେ କର୍ଣ୍ଣେଲ୍ ସ୍ତରର TLS ଅଫଲୋଡିଂ ସକ୍ରିୟ ହୁଏ।

[TLS](/configuration/shared/tls/) ଦେଖନ୍ତୁ।

**9**:

sing-box ଏବେ ICMP ଇକୋ (ping) ଅନୁରୋଧ ପ୍ରକ୍ସି କରିପାରେ। ରୁଟ୍ ନିୟମ ପାଇଁ ନୂଆ `icmp` ନେଟୱର୍କ ପ୍ରକାର ଉପଲବ୍ଧ। TUN, WireGuard ଓ Tailscale ଇନବାଉଣ୍ଡରୁ Direct, WireGuard ଓ Tailscale ଆଉଟବାଉଣ୍ଡକୁ ଏହା ସମର୍ଥିତ। `reject` କାର୍ଯ୍ୟ ମଧ୍ୟ ICMP ଇକୋ ଅନୁରୋଧର ଉତ୍ତର ଦେଇପାରେ।

**10**:

ଇଣ୍ଟରଫେସ୍ IP ଠିକଣା ଆଧାରରେ ମେଳାଇବା ପାଇଁ ନୂଆ ନିୟମ ଆଇଟମ୍, ରୁଟ୍ ନିୟମ, DNS ନିୟମ ଓ ନିୟମ ସେଟ୍‌ରେ ଉପଲବ୍ଧ।

**11**:

ଆଉଟବାଉଣ୍ଡର ପସନ୍ଦର ରୁଟ୍ ମେଳାଏ। Tailscale ପାଇଁ MagicDNS ଡୋମେନ୍ ଓ ପିଅର୍‌ମାନଙ୍କ ଅନୁମୋଦିତ IP। WireGuard ପାଇଁ ପିଅର୍‌ମାନଙ୍କ ଅନୁମୋଦିତ IP।

**12**:

`local` DNS ସର୍ଭର ଏବେ ପ୍ଲାଟଫର୍ମର ନିଜସ୍ୱ ରିଜୋଲ୍ୟୁସନ୍ ବ୍ୟବହାର କରେ। Apple ପ୍ଲାଟଫର୍ମରେ `getaddrinfo`/libresolv ଏବଂ Linux ରେ systemd-resolved DBus। ଏହା ନିଷ୍କ୍ରିୟ କରିବାକୁ ନୂଆ `prefer_go` ବିକଳ୍ପ ଉପଲବ୍ଧ।

[ସ୍ଥାନୀୟ DNS](/configuration/dns/server/local/) ଦେଖନ୍ତୁ।

**13**:

TCP କିପ୍-ଆଲାଇଭ୍‌ର ଡିଫଲ୍ଟ ପ୍ରାରମ୍ଭିକ ଅବଧି 10 ମିନିଟ୍‌ରୁ 5 ମିନିଟ୍‌କୁ ବଦଳାଯାଇଛି।

[ଡାଏଲ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/dial/#tcp_keep_alive) ଦେଖନ୍ତୁ।

**14**:

ଉତ୍ସ ଠିକଣାରେ ସ୍ପଷ୍ଟ ଭାବରେ ବାଇଣ୍ଡ୍ କଲେ Linux ସକେଟ୍ ବିକଳ୍ପ `IP_BIND_ADDRESS_NO_PORT` ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି।

ଏହା ଫଳରେ ଏକାଧିକ ସଂଯୋଗ ପାଇଁ ସମାନ ଉତ୍ସ ପୋର୍ଟ୍ ପୁଣି ବ୍ୟବହାର କରିହୁଏ। ଏକାସାଙ୍ଗରେ ବହୁତ ପ୍ରକ୍ସି ସଂଯୋଗ ହେଉଥିଲେ ଏହା କ୍ଷମତା ବଢ଼ାଏ।

[ଡାଏଲ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/dial/#bind_address_no_port) ଦେଖନ୍ତୁ।

**15**:

Tailscale ଏଣ୍ଡପଏଣ୍ଟ ଏବେ ଟ୍ରାଫିକ୍ ସିଧାସଳଖ ପରିଚାଳନା କରିବାକୁ ସିଷ୍ଟମ୍ TUN ଇଣ୍ଟରଫେସ୍ ତିଆରି କରିପାରେ। ଆସୁଥିବା ରିଲେ ସଂଯୋଗ ପାଇଁ ନୂଆ `relay_server_port` ଓ `relay_server_static_endpoints` ବିକଳ୍ପ। ACL ଟ୍ୟାଗ୍ ଘୋଷଣା ପାଇଁ ନୂଆ `advertise_tags` ବିକଳ୍ପ।

[Tailscale ଏଣ୍ଡପଏଣ୍ଟ](/configuration/endpoint/tailscale/) ଦେଖନ୍ତୁ।

**16**:

CCM (Claude Code Multiplexer) ସେବା ସାହାଯ୍ୟରେ ଆପଣ କଷ୍ଟମ୍ ଟୋକନ୍ ଦ୍ୱାରା ଦୂରରୁ ନିଜ ସ୍ଥାନୀୟ Claude Code ସବସ୍କ୍ରିପ୍ସନ୍ ବ୍ୟବହାର କରିପାରିବେ। ତେଣୁ ରିମୋଟ୍ କ୍ଲାଏଣ୍ଟରେ OAuth ପ୍ରାମାଣୀକରଣ ଆବଶ୍ୟକ ହୁଏ ନାହିଁ।

[CCM](/configuration/service/ccm) ଦେଖନ୍ତୁ।

**17**:

[OCM](/configuration/service/ocm) ଦେଖନ୍ତୁ।

**18**:

ରକ୍ଷଣାବେକ୍ଷଣରେ ଅସୁବିଧା ଯୋଗୁଁ sing-box 1.13.0 କୁ କମ୍ପାଇଲ୍ କରିବା ପାଇଁ ଅତି କମ୍‌ରେ Go 1.24 ଆବଶ୍ୟକ।

**19**:

ରକ୍ଷଣାବେକ୍ଷଣରେ ଅସୁବିଧା ଯୋଗୁଁ sing-box 1.13.0 ହେବ Android 5.0 ସମର୍ଥନ କରୁଥିବା ଶେଷ ସଂସ୍କରଣ। ଏହା ମଧ୍ୟ କେବଳ ଅଲଗା ପୁରୁଣା ବିଲ୍ଡ (`-legacy-android-5` ସଫିକ୍ସ ସହ) ମାଧ୍ୟମରେ ଉପଲବ୍ଧ ହେବ।

Termux ପାଇଁ Android 7.0 କିମ୍ବା ପରବର୍ତ୍ତୀ ସଂସ୍କରଣ ଆବଶ୍ୟକ ଥିବାରୁ ସ୍ୱତନ୍ତ୍ର ବାଇନାରୀ ପାଇଁ ସର୍ବନିମ୍ନ Android ସଂସ୍କରଣ Android 6.0 କୁ ବଢ଼ାଯାଇଛି।

**20**:

ଏହି ଅପ୍‌ଡେଟ୍‌ରେ Chrome 120+ ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍‌ରେ ପ୍ୟାଡିଂ ଏକ୍ସଟେନସନ୍ ନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି।

uTLS ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍‌ର ଦୁର୍ବଳତା ବିଷୟରେ ଚେତାବନୀ ଦେଇ ଡକ୍ୟୁମେଣ୍ଟେସନ୍ ମଧ୍ୟ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି। ମୌଳିକ ଗଠନଗତ ସୀମାବଦ୍ଧତା ଯୋଗୁଁ ସେନ୍ସରସିପ୍ ଏଡ଼ାଇବା ପାଇଁ uTLS ବ୍ୟବହାର ସୁପାରିସ କରାଯାଏ ନାହିଁ। TLS ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍ ଚିହ୍ନଟ ରୋକିବାକୁ ଏହା ବଦଳରେ NaiveProxy ବ୍ୟବହାର କରନ୍ତୁ।

#### 1.12.23

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-rc.5

* NaiveProxy ଆଉଟବାଉଣ୍ଡରେ `mipsle`, `mips64le`, `riscv64` ଓ `loong64` ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି

#### 1.12.22

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-rc.3

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.21

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-rc.2

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.20

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-rc.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.19

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-beta.8

* `auto_redirect` ପାଇଁ ଫଲ୍‌ବ୍ୟାକ୍ ରୁଟିଂ ନିୟମ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ସିଷ୍ଟମ୍ ଡିଫଲ୍ଟ ନିୟମ (32766: main, 32767: default) ପରେ ଯାଞ୍ଚ ହେଉଥିବା ଫଲ୍‌ବ୍ୟାକ୍ iproute2 ନିୟମ ଯୋଗ କରାଯାଇଛି। ସିଷ୍ଟମ୍ ଟେବୁଲ୍‌ରେ କୌଣସି ରୁଟ୍ ନମିଳିଲେ ଏହା ଟ୍ରାଫିକ୍ sing-box ଟେବୁଲ୍‌କୁ ପଠାଇବା ସୁନିଶ୍ଚିତ କରେ।

`auto_redirect_iproute2_fallback_rule_index` ମାଧ୍ୟମରେ ନିୟମ ଇଣ୍ଡେକ୍ସ ବଦଳାଇହୁଏ (ଡିଫଲ୍ଟ: 32768)।

#### 1.12.18

* `auto_redirect` ପାଇଁ ଫଲ୍‌ବ୍ୟାକ୍ ରୁଟିଂ ନିୟମ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ସିଷ୍ଟମ୍ ଡିଫଲ୍ଟ ନିୟମ (32766: main, 32767: default) ପରେ ଯାଞ୍ଚ ହେଉଥିବା ଫଲ୍‌ବ୍ୟାକ୍ iproute2 ନିୟମ ଯୋଗ କରାଯାଇଛି। ସିଷ୍ଟମ୍ ଟେବୁଲ୍‌ରେ କୌଣସି ରୁଟ୍ ନମିଳିଲେ ଏହା ଟ୍ରାଫିକ୍ sing-box ଟେବୁଲ୍‌କୁ ପଠାଇବା ସୁନିଶ୍ଚିତ କରେ।

`auto_redirect_iproute2_fallback_rule_index` ମାଧ୍ୟମରେ ନିୟମ ଇଣ୍ଡେକ୍ସ ବଦଳାଇହୁଏ (ଡିଫଲ୍ଟ: 32768)।

#### 1.13.0-beta.6

* uTLS ର ସଂସ୍କରଣ v1.8.2 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଏହି ଅପ୍‌ଡେଟ୍‌ରେ Chrome 120+ ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍‌ରେ ପ୍ୟାଡିଂ ଏକ୍ସଟେନସନ୍ ନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି।

uTLS ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍‌ର ଦୁର୍ବଳତା ବିଷୟରେ ଚେତାବନୀ ଦେଇ ଡକ୍ୟୁମେଣ୍ଟେସନ୍ ମଧ୍ୟ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି। ମୌଳିକ ଗଠନଗତ ସୀମାବଦ୍ଧତା ଯୋଗୁଁ ସେନ୍ସରସିପ୍ ଏଡ଼ାଇବା ପାଇଁ uTLS ବ୍ୟବହାର ସୁପାରିସ କରାଯାଏ ନାହିଁ। TLS ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍ ଚିହ୍ନଟ ରୋକିବାକୁ ଏହା ବଦଳରେ NaiveProxy ବ୍ୟବହାର କରନ୍ତୁ।

#### 1.12.17

* uTLS ର ସଂସ୍କରଣ v1.8.2 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଏହି ଅପ୍‌ଡେଟ୍‌ରେ Chrome 120+ ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍‌ରେ ପ୍ୟାଡିଂ ଏକ୍ସଟେନସନ୍ ନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି।

uTLS ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍‌ର ଦୁର୍ବଳତା ବିଷୟରେ ଚେତାବନୀ ଦେଇ ଡକ୍ୟୁମେଣ୍ଟେସନ୍ ମଧ୍ୟ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି। ମୌଳିକ ଗଠନଗତ ସୀମାବଦ୍ଧତା ଯୋଗୁଁ ସେନ୍ସରସିପ୍ ଏଡ଼ାଇବା ପାଇଁ uTLS ବ୍ୟବହାର ସୁପାରିସ କରାଯାଏ ନାହିଁ। TLS ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍ ଚିହ୍ନଟ ରୋକିବାକୁ ଏହା ବଦଳରେ NaiveProxy ବ୍ୟବହାର କରନ୍ତୁ।

#### 1.13.0-beta.5

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.16

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-beta.4

* Apple/Android: [QRS](https://github.com/qifi-dev/qrs) ମାଧ୍ୟମରେ କନଫିଗରେସନ୍ ଶେୟାର କରିବା ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* Android: Xposed ମାଧ୍ୟମରେ VPN ଚିହ୍ନଟ ରୋକିବା ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* quic-go ର ସଂସ୍କରଣ v0.59.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-beta.2

* ଡାଏଲ୍ ଫିଲ୍ଡରେ `bind_address_no_port` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଉତ୍ସ ଠିକଣାରେ ସ୍ପଷ୍ଟ ଭାବରେ ବାଇଣ୍ଡ୍ କଲେ Linux ସକେଟ୍ ବିକଳ୍ପ `IP_BIND_ADDRESS_NO_PORT` ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି।

ଏହା ଫଳରେ ଏକାଧିକ ସଂଯୋଗ ପାଇଁ ସମାନ ଉତ୍ସ ପୋର୍ଟ୍ ପୁଣି ବ୍ୟବହାର କରିହୁଏ। ଏକାସାଙ୍ଗରେ ବହୁତ ପ୍ରକ୍ସି ସଂଯୋଗ ହେଉଥିଲେ ଏହା କ୍ଷମତା ବଢ଼ାଏ।

[ଡାଏଲ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/dial/#bind_address_no_port) ଦେଖନ୍ତୁ।

#### 1.13.0-beta.1

* Tailscale ଏଣ୍ଡପଏଣ୍ଟରେ ସିଷ୍ଟମ୍ ଇଣ୍ଟରଫେସ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

Tailscale ଏଣ୍ଡପଏଣ୍ଟ ଏବେ ଟ୍ରାଫିକ୍ ସିଧାସଳଖ ପରିଚାଳନା କରିବାକୁ ସିଷ୍ଟମ୍ TUN ଇଣ୍ଟରଫେସ୍ ତିଆରି କରିପାରେ।

[Tailscale ଏଣ୍ଡପଏଣ୍ଟ](/configuration/endpoint/tailscale/#system_interface) ଦେଖନ୍ତୁ।

#### 1.12.15

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-alpha.36

* quic-go ର ସଂସ୍କରଣ v0.57.1 କୁ ଫେରାଇ ଦିଆଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-alpha.35

* `auto_redirect` ରେ ପ୍ରି-ମ୍ୟାଚ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

`auto_redirect` ସାହାଯ୍ୟରେ ଆପଣ ଏବେ ରୁଟିଂ ନିୟମ ଅନୁସାରେ ସଂଯୋଗ ପାଇଁ sing-box କୁ ବାଇପାସ୍ କରିପାରିବେ।

ଏହି ସୁବିଧା ପାଇଁ ନୂଆ `bypass` ନିୟମ କାର୍ଯ୍ୟ ଯୋଗ କରାଯାଇଛି। ପ୍ରି-ମ୍ୟାଚ୍ ସମୟରେ ମେଳ ଖାଇଲେ ସଂଯୋଗ sing-box କୁ ବାଇପାସ୍ କରି ସିଧାସଳଖ ସ୍ଥାପିତ ହେବ।

ଏହି ସୁବିଧା ପାଇଁ `auto_redirect` ସକ୍ରିୟ ଥିବା Linux ଆବଶ୍ୟକ।

[ପ୍ରି-ମ୍ୟାଚ୍](/configuration/shared/pre-match/) ଓ [ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#bypass) ଦେଖନ୍ତୁ।

#### 1.13.0-alpha.34

* Chrome Root Store ସାର୍ଟିଫିକେଟ୍ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **1**
* ACME DNS-01 ଚ୍ୟାଲେଞ୍ଜ୍ ପ୍ରଦାନକାରୀ ପାଇଁ ନୂଆ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **2**
* Linux ଓ Windows ରେ Wi-Fi ସ୍ଥିତି ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **3**
* naiveproxy ର ସଂସ୍କରଣ 143.0.7499.109 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* quic-go ର ସଂସ୍କରଣ v0.58.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* tailscale ର ସଂସ୍କରଣ v1.92.4 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* go1.23 ପାଇଁ ସମର୍ଥନ ବନ୍ଦ କରାଯାଇଛି **4**
* Android 5.0 ପାଇଁ ସମର୍ଥନ ବନ୍ଦ କରାଯାଇଛି **5**

**1**:

`mozilla` ସହିତ ନୂଆ ସାର୍ଟିଫିକେଟ୍ ଷ୍ଟୋର୍ ବିକଳ୍ପ ଭାବରେ `chrome` ଯୋଗ କରାଯାଇଛି। ଉଭୟ ଷ୍ଟୋର୍ ଚୀନ୍‌ରେ ଥିବା CA ର ସାର୍ଟିଫିକେଟ୍ ବାଦ ଦିଅନ୍ତି।

[ସାର୍ଟିଫିକେଟ୍](/configuration/certificate/#store) ଦେଖନ୍ତୁ।

**2**:

[DNS-01 ଚ୍ୟାଲେଞ୍ଜ୍](/configuration/shared/dns01_challenge/) ଦେଖନ୍ତୁ।

**3**:

`wifi_ssid` ଓ `wifi_bssid` ଆଧାରିତ ରୁଟିଂ ନିୟମ ସକ୍ରିୟ କରିବାକୁ sing-box ଏବେ Linux ଓ Windows ରେ Wi-Fi ସ୍ଥିତି ଉପରେ ନଜର ରଖିପାରେ।

[Wi-Fi ସ୍ଥିତି](/configuration/shared/wifi-state/) ଦେଖନ୍ତୁ।

**4**:

ରକ୍ଷଣାବେକ୍ଷଣରେ ଅସୁବିଧା ଯୋଗୁଁ sing-box 1.13.0 କୁ କମ୍ପାଇଲ୍ କରିବା ପାଇଁ ଅତି କମ୍‌ରେ Go 1.24 ଆବଶ୍ୟକ।

**5**:

ରକ୍ଷଣାବେକ୍ଷଣରେ ଅସୁବିଧା ଯୋଗୁଁ sing-box 1.13.0 ହେବ Android 5.0 ସମର୍ଥନ କରୁଥିବା ଶେଷ ସଂସ୍କରଣ। ଏହା ମଧ୍ୟ କେବଳ ଅଲଗା ପୁରୁଣା ବିଲ୍ଡ (`-legacy-android-5` ସଫିକ୍ସ ସହ) ମାଧ୍ୟମରେ ଉପଲବ୍ଧ ହେବ।

Termux ପାଇଁ Android 7.0 କିମ୍ବା ପରବର୍ତ୍ତୀ ସଂସ୍କରଣ ଆବଶ୍ୟକ ଥିବାରୁ ସ୍ୱତନ୍ତ୍ର ବାଇନାରୀ ପାଇଁ ସର୍ବନିମ୍ନ Android ସଂସ୍କରଣ Android 6.0 କୁ ବଢ଼ାଯାଇଛି।

#### 1.12.14

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-alpha.33

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-alpha.32

* NaiveProxy ଆଉଟବାଉଣ୍ଡରୁ `certificate_public_key_sha256` ବିକଳ୍ପ ହଟାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନିଜେ ସ୍ୱାକ୍ଷର କରିଥିବା ସାର୍ଟିଫିକେଟ୍ ଟ୍ରାଫିକ୍ ଆଚରଣକୁ ବହୁତ ବଦଳାଇଦିଏ। ଏହା ଫଳରେ ଟ୍ରାଫିକ୍ ବିଶ୍ଳେଷଣ ରୋକିବାର NaiveProxy ର ମୂଳ ଉଦ୍ଦେଶ୍ୟ ବିଫଳ ହୁଏ। ଏହି କାରଣ ଓ ରକ୍ଷଣାବେକ୍ଷଣ ଖର୍ଚ୍ଚ ଦୃଷ୍ଟିରୁ ଏପରି ସାର୍ଟିଫିକେଟ୍ ବ୍ୟବହାର ସହଜ କରିବା ପାଇଁ ତିଆରି `certificate_public_key_sha256` କୁ ସମର୍ଥନ ଜାରି ରଖିବାର କାରଣ ନାହିଁ।

#### 1.13.0-alpha.31

* NaiveProxy ଆଉଟବାଉଣ୍ଡରେ QUIC ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* NaiveProxy ପାଇଁ QUIC କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

NaiveProxy ଆଉଟବାଉଣ୍ଡ ଏବେ QUIC ସମର୍ଥନ କରେ।

[NaiveProxy ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/naive/#quic) ଦେଖନ୍ତୁ।

**2**:

NaiveProxy ଇନବାଉଣ୍ଡ ଓ ଆଉଟବାଉଣ୍ଡ ଏବେ BBR ଓ BBRv2 ସମେତ କନଫିଗର୍ କରିହେଉଥିବା QUIC କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ ଆଲଗୋରିଦମ୍ ସମର୍ଥନ କରେ।

[NaiveProxy ଇନବାଉଣ୍ଡ](/configuration/inbound/naive/#quic_congestion_control) ଓ [NaiveProxy ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/naive/#quic_congestion_control) ଦେଖନ୍ତୁ।

#### 1.13.0-alpha.30

* NaiveProxy ଆଉଟବାଉଣ୍ଡରେ ECH ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* `tls.ech.query_server_name` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **2**
* Windows ରେ NaiveProxy ଆଉଟବାଉଣ୍ଡର ତ୍ରୁଟି ସୁଧରାଯାଇଛି **3**
* OpenAI Codex Multiplexer ସେବା ଯୋଗ କରାଯାଇଛି **4**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[NaiveProxy ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/naive/#tls) ଦେଖନ୍ତୁ।

**2**:

[TLS](/configuration/shared/tls/#query_server_name) ଦେଖନ୍ତୁ।

**3**:

ପ୍ରତ୍ୟେକ Windows ରିଲିଜ୍‌ରେ ଏବେ `libcronet.dll` ରହିଛି। ଫାଇଲ୍‌ଟି `sing-box.exe` ଥିବା ଡିରେକ୍ଟୋରୀରେ କିମ୍ବା `PATH` ରେ ତାଲିକାଭୁକ୍ତ ଡିରେକ୍ଟୋରୀରେ ଅଛି ବୋଲି ନିଶ୍ଚିତ କରନ୍ତୁ।

**4**:

[OCM](/configuration/service/ocm) ଦେଖନ୍ତୁ।

#### 1.13.0-alpha.29

* NaiveProxy ଆଉଟବାଉଣ୍ଡରେ TCP ଉପରେ UDP ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[NaiveProxy ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/naive/#udp_over_tcp) ଦେଖନ୍ତୁ।

#### 1.13.0-alpha.28

* NaiveProxy ଆଉଟବାଉଣ୍ଡ ଯୋଗ କରାଯାଇଛି **1**
* ଡାଏଲ୍ ଫିଲ୍ଡରେ `disable_tcp_keep_alive`, `tcp_keep_alive` ଓ `tcp_keep_alive_interval` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **2**
* TCP କିପ୍-ଆଲାଇଭ୍‌ର ଡିଫଲ୍ଟ ପ୍ରାରମ୍ଭିକ ଅବଧି 10 ମିନିଟ୍‌ରୁ 5 ମିନିଟ୍‌କୁ ବଦଳାଯାଇଛି
* quic-go ର ସଂସ୍କରଣ v0.57.1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

କେବଳ Apple ପ୍ଲାଟଫର୍ମ, Android, Windows ଓ କିଛି Linux ଆର୍କିଟେକ୍ଚର୍‌ରେ ଉପଲବ୍ଧ।

[NaiveProxy ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/naive/) ଦେଖନ୍ତୁ।

**2**:

[ଡାଏଲ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/dial/#tcp_keep_alive) ଦେଖନ୍ତୁ।

* __ଦୁଃଖର ବିଷୟ, ଅଣବୈଷୟିକ କାରଣରୁ ଆମେ ବର୍ତ୍ତମାନ macOS କ୍ଲାଏଣ୍ଟର ସ୍ୱତନ୍ତ୍ର ସଂସ୍କରଣ ନୋଟାରାଇଜ୍ କରିପାରୁନାହୁଁ। ସିଷ୍ଟମ୍ ଏକ୍ସଟେନସନ୍ କାମ କରିବାକୁ ସ୍ୱାକ୍ଷର ଆବଶ୍ୟକ ଥିବାରୁ ଏହାର ରିଲିଜ୍ ସାମୟିକ ଭାବେ ବନ୍ଦ ରଖିବାକୁ ପଡ଼ିଛି।__

__ଆମେ App Store ରିଲିଜ୍ ସମସ୍ୟା ସମାଧାନ କରି ନୂଆ ସ୍ୱତନ୍ତ୍ର ଡେସ୍କଟପ୍ କ୍ଲାଏଣ୍ଟ ଆଣିବାକୁ ଯୋଜନା କରୁଛୁ। ସେପର୍ଯ୍ୟନ୍ତ କେବଳ TestFlight ରେ କ୍ଲାଏଣ୍ଟଗୁଡ଼ିକ ଉପଲବ୍ଧ ହେବେ (ଆପଣ Apple Developer Program ର ସଦସ୍ୟ ହୋଇ ଉତ୍ସ କୋଡ୍‌ରୁ କମ୍ପାଇଲ୍ କରୁଥିଲେ ଏହା ଲାଗୁ ହେବ ନାହିଁ)।__

#### 1.12.13

* Naive ଇନବାଉଣ୍ଡର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

__ଦୁଃଖର ବିଷୟ, ଅଣବୈଷୟିକ କାରଣରୁ ଆମେ ବର୍ତ୍ତମାନ macOS କ୍ଲାଏଣ୍ଟର ସ୍ୱତନ୍ତ୍ର ସଂସ୍କରଣ ନୋଟାରାଇଜ୍ କରିପାରୁନାହୁଁ। ସିଷ୍ଟମ୍ ଏକ୍ସଟେନସନ୍ କାମ କରିବାକୁ ସ୍ୱାକ୍ଷର ଆବଶ୍ୟକ ଥିବାରୁ ଏହାର ରିଲିଜ୍ ସାମୟିକ ଭାବେ ବନ୍ଦ ରଖିବାକୁ ପଡ଼ିଛି।__

__ଆମେ App Store ରିଲିଜ୍ ସମସ୍ୟା ସମାଧାନ କରି ନୂଆ ସ୍ୱତନ୍ତ୍ର ଡେସ୍କଟପ୍ କ୍ଲାଏଣ୍ଟ ଆଣିବାକୁ ଯୋଜନା କରୁଛୁ। ସେପର୍ଯ୍ୟନ୍ତ କେବଳ TestFlight ରେ କ୍ଲାଏଣ୍ଟଗୁଡ଼ିକ ଉପଲବ୍ଧ ହେବେ (ଆପଣ Apple Developer Program ର ସଦସ୍ୟ ହୋଇ ଉତ୍ସ କୋଡ୍‌ରୁ କମ୍ପାଇଲ୍ କରୁଥିଲେ ଏହା ଲାଗୁ ହେବ ନାହିଁ)।__

#### 1.12.12

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-alpha.26

* quic-go ର ସଂସ୍କରଣ v0.55.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* Hysteria2 ରେ ମେମୋରି ଲିକ୍ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.11

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-alpha.24

* Claude Code Multiplexer ସେବା ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

CCM (Claude Code Multiplexer) ସେବା ସାହାଯ୍ୟରେ ଆପଣ କଷ୍ଟମ୍ ଟୋକନ୍ ଦ୍ୱାରା ଦୂରରୁ ନିଜ ସ୍ଥାନୀୟ Claude Code ସବସ୍କ୍ରିପ୍ସନ୍ ବ୍ୟବହାର କରିପାରିବେ। ତେଣୁ ରିମୋଟ୍ କ୍ଲାଏଣ୍ଟରେ OAuth ପ୍ରାମାଣୀକରଣ ଆବଶ୍ୟକ ହୁଏ ନାହିଁ।

[CCM](/configuration/service/ccm) ଦେଖନ୍ତୁ।

#### 1.13.0-alpha.23

* MPTCP ସହ ସୁସଙ୍ଗତତା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ସୁସଙ୍ଗତତା ସମସ୍ୟା ସମାଧାନ କରିବାକୁ `auto_redirect` ଏବେ ଡିଫଲ୍ଟ ଭାବରେ MPTCP ସଂଯୋଗ ପ୍ରତ୍ୟାଖ୍ୟାନ କରେ। ନୂଆ `exclude_mptcp` ବିକଳ୍ପ ମାଧ୍ୟମରେ ଆପଣ ଏହାକୁ ବଦଳାଇ sing-box ବାଇପାସ୍ କରିପାରିବେ।

[TUN](/configuration/inbound/tun/#exclude_mptcp) ଦେଖନ୍ତୁ।

#### 1.13.0-alpha.22

* uTLS ର ସଂସ୍କରଣ v1.8.1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଏହି ଅପ୍‌ଡେଟ୍‌ରେ ଅନୁକରଣ କରାଯାଇଥିବା Chrome ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍ ଧରାପଡ଼ିବାର କାରଣ ହୋଇପାରୁଥିବା ଗୁରୁତର ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି। <https://github.com/refraction-networking/utls/pull/375> ଦେଖନ୍ତୁ।

#### 1.12.10

* uTLS ର ସଂସ୍କରଣ v1.8.1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଏହି ଅପ୍‌ଡେଟ୍‌ରେ ଅନୁକରଣ କରାଯାଇଥିବା Chrome ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍ ଧରାପଡ଼ିବାର କାରଣ ହୋଇପାରୁଥିବା ଗୁରୁତର ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି। <https://github.com/refraction-networking/utls/pull/375> ଦେଖନ୍ତୁ।

#### 1.13.0-alpha.21

* କ୍ଲାଏଣ୍ଟ ବିକଳ୍ପରେ mTLS ସମର୍ଥନ ନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

[TLS](/configuration/shared/tls/) ଦେଖନ୍ତୁ।

#### 1.12.9

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-alpha.16

* TLS ବିକଳ୍ପରେ କର୍ଭ୍ ପସନ୍ଦ, ପିନ୍ ହୋଇଥିବା ସାର୍ବଜନୀନ କୀ SHA256 ଓ mTLS ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

[TLS](/configuration/shared/tls/) ଦେଖନ୍ତୁ।

#### 1.13.0-alpha.15

* quic-go ର ସଂସ୍କରଣ v0.54.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* gVisor ର ସଂସ୍କରଣ v20250811 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* Tailscale ର ସଂସ୍କରଣ v1.86.5 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.8

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-alpha.11

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.5

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.13.0-alpha.10

* kTLS ସମର୍ଥନ ଉନ୍ନତ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

kTLS ଏବେ uTLS ବ୍ୟତୀତ ଅନ୍ୟ କଷ୍ଟମ୍ TLS କାର୍ଯ୍ୟାନ୍ୱୟନ ସହ ସୁସଙ୍ଗତ।

#### 1.12.4

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.3

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.2

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.0

* DNS ସର୍ଭରଗୁଡ଼ିକ ପୁନର୍ଗଠନ କରାଯାଇଛି **1**
* ଡୋମେନ୍ ରିଜଲ୍‌ଭର୍ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି**2**
* ରୁଟ୍ ବିକଳ୍ପ ଓ ଆଉଟବାଉଣ୍ଡ TLS ବିକଳ୍ପରେ TLS ଫ୍ରାଗମେଣ୍ଟ୍ ଓ ରେକର୍ଡ୍ ଫ୍ରାଗମେଣ୍ଟ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **3**
* ସାର୍ଟିଫିକେଟ୍ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **4**
* Tailscale ଏଣ୍ଡପଏଣ୍ଟ ଓ DNS ସର୍ଭର ଯୋଗ କରାଯାଇଛି **5**
* go1.22 ପାଇଁ ସମର୍ଥନ ବନ୍ଦ କରାଯାଇଛି **6**
* AnyTLS ପ୍ରୋଟୋକଲ୍ ଯୋଗ କରାଯାଇଛି **7**
* stdlib ର ECH କାର୍ଯ୍ୟାନ୍ୱୟନକୁ ସ୍ଥାନାନ୍ତର କରାଯାଇଛି **8**
* NTP ସ୍ନିଫର୍ ଯୋଗ କରାଯାଇଛି **9**
* ShadowTLS ଇନବାଉଣ୍ଡରେ ୱାଇଲ୍ଡକାର୍ଡ୍ SNI ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **10**
* `auto_redirect` ଉନ୍ନତ କରାଯାଇଛି **11**
* ଲିସେନର୍ ପାଇଁ ନିୟନ୍ତ୍ରଣ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **12**
* DERP ସେବା ଯୋଗ କରାଯାଇଛି **13**
* Resolved ସେବା ଓ DNS ସର୍ଭର ଯୋଗ କରାଯାଇଛି **14**
* SSM API ସେବା ଯୋଗ କରାଯାଇଛି **15**
* tun ରେ ଲୁପ୍‌ବ୍ୟାକ୍ ଠିକଣା ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **16**
* Apple ପ୍ଲାଟଫର୍ମରେ tun ର କାର୍ଯ୍ୟଦକ୍ଷତା ଉନ୍ନତ କରାଯାଇଛି **17**
* quic-go ର ସଂସ୍କରଣ v0.52.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* gVisor ର ସଂସ୍କରଣ 20250319.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ଷ୍ଟୋର୍‌ରେ ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟର ସ୍ଥିତି ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **18**

**1**:

ଉତ୍ତମ କାର୍ଯ୍ୟଦକ୍ଷତା ଓ କ୍ଷମତା ବଢ଼ାଇବା ସୁବିଧା ପାଇଁ DNS ସର୍ଭରଗୁଡ଼ିକ ପୁନର୍ଗଠନ କରାଯାଇଛି।

[DNS ସର୍ଭର](/configuration/dns/server/) ଦେଖନ୍ତୁ।

ମାଇଗ୍ରେସନ୍ ପାଇଁ [ନୂଆ DNS ସର୍ଭର ଫର୍ମାଟ୍‌କୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#ନୂତନ-dns-ସର୍ଭର-ଫର୍ମାଟ୍କୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-to-new-dns-server-formats) ଦେଖନ୍ତୁ।

ପୁରୁଣା ଫର୍ମାଟ୍ ପାଇଁ ସୁସଙ୍ଗତତା sing-box 1.14.0 ରେ ହଟାଯିବ।

**2**:

ପୁରୁଣା `outbound` DNS ନିୟମଗୁଡ଼ିକ ଅପ୍ରଚଳିତ ଓ ଏଗୁଡ଼ିକ ବଦଳରେ ନୂଆ `domain_resolver` ବିକଳ୍ପ ବ୍ୟବହାର କରିପାରିବେ।

[ଡାଏଲ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/dial/#domain_resolver) ଓ [ରୁଟ୍](/configuration/route/#default_domain_resolver) ଦେଖନ୍ତୁ।

ମାଇଗ୍ରେସନ୍ ପାଇଁ [ଆଉଟବାଉଣ୍ଡ DNS ନିୟମ ଆଇଟମ୍‌କୁ ଡୋମେନ୍ ରିଜଲ୍‌ଭର୍‌କୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#ଆଉଟବାଉଣ୍ଡ-dns-ନିୟମ-ଆଇଟମ୍ଗୁଡ଼ିକୁ-ଡୋମେନ୍-ରିଜଲ୍ଭର୍କୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-outbound-dns-rule-items-to-domain-resolver) ଦେଖନ୍ତୁ।

**3**:

[ରୁଟ୍ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#tls_fragment) ଓ [TLS](/configuration/shared/tls/) ଦେଖନ୍ତୁ।

**4**:

ନୂଆ ସାର୍ଟିଫିକେଟ୍ ବିକଳ୍ପ ସାହାଯ୍ୟରେ ଆପଣ ବିଶ୍ୱସ୍ତ X509 CA ସାର୍ଟିଫିକେଟ୍‌ର ଡିଫଲ୍ଟ ତାଲିକା ପରିଚାଳନା କରିପାରିବେ।

ସିଷ୍ଟମ୍ ସାର୍ଟିଫିକେଟ୍ ତାଲିକା ପାଇଁ Go ଠିକ୍ ଭାବରେ Android ର ବିଶ୍ୱସ୍ତ ସାର୍ଟିଫିକେଟ୍ ପଢ଼ୁନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି।

ଆପଣ ଏହା ବଦଳରେ Mozilla Included List ମଧ୍ୟ ବ୍ୟବହାର କରିପାରିବେ କିମ୍ବା ନିଜେ ବିଶ୍ୱସ୍ତ ସାର୍ଟିଫିକେଟ୍ ଯୋଗ କରିପାରିବେ।

[ସାର୍ଟିଫିକେଟ୍](/configuration/certificate/) ଦେଖନ୍ତୁ।

**5**:

[Tailscale](/configuration/endpoint/tailscale/) ଦେଖନ୍ତୁ।

**6**:

ରକ୍ଷଣାବେକ୍ଷଣରେ ଅସୁବିଧା ଯୋଗୁଁ sing-box 1.12.0 କୁ କମ୍ପାଇଲ୍ କରିବା ପାଇଁ ଅତି କମ୍‌ରେ Go 1.23 ଆବଶ୍ୟକ।

Windows 7 ବ୍ୟବହାରକାରୀଙ୍କ ପାଇଁ ପୁରୁଣା ବାଇନାରୀ ଏବେ ବି Go 1.23 ଓ [MetaCubeX/go](https://github.com/MetaCubeX/go) ର ପ୍ୟାଚ୍ ସାହାଯ୍ୟରେ କମ୍ପାଇଲ୍ ହୁଏ।

**7**:

ନୂଆ AnyTLS ପ୍ରୋଟୋକଲ୍ TLS ପ୍ରକ୍ସି ଟ୍ରାଫିକ୍‌ର ବିଶେଷ ଲକ୍ଷଣ କମାଇବା ଦାବି କରେ। ଏଥିରେ ନୂଆ ମଲ୍ଟିପ୍ଲେକ୍ସିଂ ବ୍ୟବସ୍ଥା ରହିଛି।

[AnyTLS ଇନବାଉଣ୍ଡ](/configuration/inbound/anytls/) ଓ [AnyTLS ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/anytls/) ଦେଖନ୍ତୁ।

**8**:

[TLS](/configuration/shared/tls) ଦେଖନ୍ତୁ।

`with_ech` ବିଲ୍ଡ ଟ୍ୟାଗ୍ ଆଉ ଆବଶ୍ୟକ ନଥିବାରୁ ହଟାଯାଇଛି।

**9**:

[ପ୍ରୋଟୋକଲ୍ ସ୍ନିଫିଂ](/configuration/route/sniff/) ଦେଖନ୍ତୁ।

**10**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) ଦେଖନ୍ତୁ।

**11**:

`auto_redirect` ଏବେ tun ଓ Docker ବ୍ରିଜ୍ ନେଟୱର୍କ ମଧ୍ୟରେ ଥିବା ସୁସଙ୍ଗତତା ସମସ୍ୟା ସମାଧାନ କରେ। [Tun](/configuration/inbound/tun/#auto_redirect) ଦେଖନ୍ତୁ।

**12**:

ଆପଣ ଏବେ ଲିସେନ୍ ଫିଲ୍ଡରେ `bind_interface`, `routing_mark` ଓ `reuse_addr` ସେଟ୍ କରିପାରିବେ।

[ଲିସେନ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/listen/) ଦେଖନ୍ତୁ।

**13**:

DERP ସେବା ହେଉଛି [derper](https://pkg.go.dev/tailscale.com/cmd/derper) ଭଳି Tailscale DERP ସର୍ଭର।

[DERP ସେବା](/configuration/service/derp/) ଦେଖନ୍ତୁ।

**14**:

Resolved ସେବା ହେଉଛି systemd-resolved ର ଅନୁକରଣ କରୁଥିବା DBUS ସେବା। ଏହା ଅନ୍ୟ ପ୍ରୋଗ୍ରାମ୍ (ଯଥା NetworkManager) ରୁ DNS ସେଟିଂସ୍ ଗ୍ରହଣ କରେ ଓ DNS ରିଜୋଲ୍ୟୁସନ୍ ସୁବିଧା ଦିଏ।

[Resolved ସେବା](/configuration/service/resolved/) ଓ [Resolved DNS ସର୍ଭର](/configuration/dns/server/resolved/) ଦେଖନ୍ତୁ।

**15**:

SSM API ସେବା ହେଉଛି Shadowsocks ସର୍ଭର ପରିଚାଳନା ପାଇଁ RESTful API ସର୍ଭର।

[SSM API ସେବା](/configuration/service/ssm-api/) ଦେଖନ୍ତୁ।

**16**:

TUN ଏବେ SideStore ର StosVPN କାର୍ଯ୍ୟକାରୀ କରେ।

[Tun](/configuration/inbound/tun/#loopback_address) ଦେଖନ୍ତୁ।

**17**:

ଆମେ Apple ପ୍ଲାଟଫର୍ମରେ tun ଇନବାଉଣ୍ଡର କାର୍ଯ୍ୟଦକ୍ଷତା ବହୁତ ବଢ଼ାଇଛୁ, ବିଶେଷ କରି gVisor ଷ୍ଟ୍ୟାକ୍‌ରେ।

ନିମ୍ନଲିଖିତ ତଥ୍ୟ M4 MacBook Pro ରେ [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) ବ୍ୟବହାର କରି ପରୀକ୍ଷା କରି ମିଳିଛି।

| ସଂସ୍କରଣ | ଷ୍ଟାକ୍ | MTU | ଅପଲୋଡ୍ | ଡାଉନଲୋଡ୍ |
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

App Store ଓ Play Store ରେ ଆମର sing-box ଆପ୍ ଅପ୍‌ଡେଟ୍ କରିବାରେ ଏବେ ବି ସମସ୍ୟା ହେଉଛି। ଆପ୍‌ଗୁଡ଼ିକୁ ପୁଣି ଲେଖି ଦାଖଲ ନକରିବା ପର୍ଯ୍ୟନ୍ତ ସେଗୁଡ଼ିକୁ ପୁନରୁଦ୍ଧାର କରିହେବ ନାହିଁ ବୋଲି ଧରାଯାଉଛି। ତେଣୁ ଏହି ରିଲିଜ୍ ପରେ ନୂଆ ସୂଚନା ନମିଳିଲେ ଆମେ ଏହି ସୂଚନା ପୁଣି ଦେବୁ ନାହିଁ।

### 1.11.15

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

_ସମୀକ୍ଷକ ଭୁଲ୍‌ରେ ଆମେ ନିୟମ ଉଲ୍ଲଙ୍ଘନ କରିଥିବା ନିଷ୍ପତ୍ତି ନେବାରୁ ଆମେ ସାମୟିକ ଭାବେ App Store ରେ sing-box ଆପ୍ ଅପ୍‌ଡେଟ୍ କରିପାରୁନାହୁଁ (TestFlight ବ୍ୟବହାରକାରୀ ପ୍ରଭାବିତ ହେଉନାହାନ୍ତି)।_

#### 1.12.0-beta.32

* Apple ପ୍ଲାଟଫର୍ମରେ tun ର କାର୍ଯ୍ୟଦକ୍ଷତା ଉନ୍ନତ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଆମେ Apple ପ୍ଲାଟଫର୍ମରେ tun ଇନବାଉଣ୍ଡର କାର୍ଯ୍ୟଦକ୍ଷତା ବହୁତ ବଢ଼ାଇଛୁ, ବିଶେଷ କରି gVisor ଷ୍ଟ୍ୟାକ୍‌ରେ।

### 1.11.14

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

_ସମୀକ୍ଷକ ଭୁଲ୍‌ରେ ଆମେ ନିୟମ ଉଲ୍ଲଙ୍ଘନ କରିଥିବା ନିଷ୍ପତ୍ତି ନେବାରୁ ଆମେ ସାମୟିକ ଭାବେ App Store ରେ sing-box ଆପ୍ ଅପ୍‌ଡେଟ୍ କରିପାରୁନାହୁଁ (TestFlight ବ୍ୟବହାରକାରୀ ପ୍ରଭାବିତ ହେଉନାହାନ୍ତି)।_

#### 1.12.0-beta.24

* `tls_fragment` ଓ `tls_record_fragment` କୁ ଏକାସାଙ୍ଗରେ ସକ୍ରିୟ କରିବାକୁ ଅନୁମତି ଦିଆଯାଇଛି **1**
* TLS କ୍ଲାଏଣ୍ଟ କନଫିଗରେସନ୍‌ରେ ମଧ୍ୟ ଫ୍ରାଗମେଣ୍ଟ୍ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

କେବଳ ଡିବଗିଂ ପାଇଁ। ରେକର୍ଡ୍ ବିଭାଜନ କାମ କଲେ ଏହା ନିଷ୍କ୍ରିୟ କରିବାକୁ ସୁପାରିସ କରାଯାଏ।

[ରୁଟ୍ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#tls_fragment) ଦେଖନ୍ତୁ।

**2**:

[TLS](/configuration/shared/tls/) ଦେଖନ୍ତୁ।

#### 1.12.0-beta.23

* tun ରେ ଲୁପ୍‌ବ୍ୟାକ୍ ଠିକଣା ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ssm-api ରେ କ୍ୟାଶ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

TUN ଏବେ SideStore ର StosVPN କାର୍ଯ୍ୟକାରୀ କରେ।

[Tun](/configuration/inbound/tun/#loopback_address) ଦେଖନ୍ତୁ।

**2**:

[SSM API ସେବା](/configuration/service/ssm-api/#cache_path) ଦେଖନ୍ତୁ।

#### 1.12.0-beta.21

* DERP ସେବାରେ `home` ବିକଳ୍ପ ନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

derper ର `-home` ଫ୍ଲାଗ୍ ଭଳି ଆପଣ ଏବେ DERP ମୂଳ ପୃଷ୍ଠାରେ କ’ଣ ଦେଖାଯିବ ବାଛିପାରିବେ।

[DERP](/configuration/service/derp/#home) ଦେଖନ୍ତୁ।

### 1.11.13

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

_ସମୀକ୍ଷକ ଭୁଲ୍‌ରେ ଆମେ ନିୟମ ଉଲ୍ଲଙ୍ଘନ କରିଥିବା ନିଷ୍ପତ୍ତି ନେବାରୁ ଆମେ ସାମୟିକ ଭାବେ App Store ରେ sing-box ଆପ୍ ଅପ୍‌ଡେଟ୍ କରିପାରୁନାହୁଁ (TestFlight ବ୍ୟବହାରକାରୀ ପ୍ରଭାବିତ ହେଉନାହାନ୍ତି)।_

#### 1.12.0-beta.17

* quic-go ର ସଂସ୍କରଣ v0.52.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.0-beta.15

* DERP ସେବା ଯୋଗ କରାଯାଇଛି **1**
* Resolved ସେବା ଓ DNS ସର୍ଭର ଯୋଗ କରାଯାଇଛି **2**
* SSM API ସେବା ଯୋଗ କରାଯାଇଛି **3**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

DERP ସେବା ହେଉଛି [derper](https://pkg.go.dev/tailscale.com/cmd/derper) ଭଳି Tailscale DERP ସର୍ଭର।

[DERP ସେବା](/configuration/service/derp/) ଦେଖନ୍ତୁ।

**2**:

Resolved ସେବା ହେଉଛି systemd-resolved ର ଅନୁକରଣ କରୁଥିବା DBUS ସେବା। ଏହା ଅନ୍ୟ ପ୍ରୋଗ୍ରାମ୍ (ଯଥା NetworkManager) ରୁ DNS ସେଟିଂସ୍ ଗ୍ରହଣ କରେ ଓ DNS ରିଜୋଲ୍ୟୁସନ୍ ସୁବିଧା ଦିଏ।

[Resolved ସେବା](/configuration/service/resolved/) ଓ [Resolved DNS ସର୍ଭର](/configuration/dns/server/resolved/) ଦେଖନ୍ତୁ।

**3**:

SSM API ସେବା ହେଉଛି Shadowsocks ସର୍ଭର ପରିଚାଳନା ପାଇଁ RESTful API ସର୍ଭର।

[SSM API ସେବା](/configuration/service/ssm-api/) ଦେଖନ୍ତୁ।

### 1.11.11

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

_ସମୀକ୍ଷକ ଭୁଲ୍‌ରେ ଆମେ ନିୟମ ଉଲ୍ଲଙ୍ଘନ କରିଥିବା ନିଷ୍ପତ୍ତି ନେବାରୁ ଆମେ ସାମୟିକ ଭାବେ App Store ରେ sing-box ଆପ୍ ଅପ୍‌ଡେଟ୍ କରିପାରୁନାହୁଁ (TestFlight ବ୍ୟବହାରକାରୀ ପ୍ରଭାବିତ ହେଉନାହାନ୍ତି)।_

#### 1.12.0-beta.13

* TLS ରେକର୍ଡ୍ ଫ୍ରାଗମେଣ୍ଟ୍ ରୁଟ୍ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **1**
* Tailscale ରେ ପୂର୍ବରୁ ନଥିବା `accept_routes` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[ରୁଟ୍ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#tls_record_fragment) ଦେଖନ୍ତୁ।

**2**:

[Tailscale](/configuration/endpoint/tailscale/#accept_routes) ଦେଖନ୍ତୁ।

#### 1.12.0-beta.10

* ଲିସେନର୍ ପାଇଁ ନିୟନ୍ତ୍ରଣ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଆପଣ ଏବେ ଲିସେନ୍ ଫିଲ୍ଡରେ `bind_interface`, `routing_mark` ଓ `reuse_addr` ସେଟ୍ କରିପାରିବେ।

[ଲିସେନ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/listen/) ଦେଖନ୍ତୁ।

### 1.11.10

* `block` ଆଉଟବାଉଣ୍ଡର ଅପ୍ରଚଳନ ପ୍ରତ୍ୟାହାର କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ସିଲେକ୍ଟର୍‌ରେ `block` ଆଉଟବାଉଣ୍ଡ ବ୍ୟବହାରର ବିକଳ୍ପ ଏଯାଏଁ ନଥିବାରୁ, ଭବିଷ୍ୟତରେ ବିକଳ୍ପ ମିଳିବା ପର୍ଯ୍ୟନ୍ତ ଆମେ `block` ଆଉଟବାଉଣ୍ଡର ଅପ୍ରଚଳନ ସାମୟିକ ଭାବେ ପ୍ରତ୍ୟାହାର କରିବାକୁ ସ୍ଥିର କରିଛୁ।

_ସମୀକ୍ଷକ ଭୁଲ୍‌ରେ ଆମେ ନିୟମ ଉଲ୍ଲଙ୍ଘନ କରିଥିବା ନିଷ୍ପତ୍ତି ନେବାରୁ ଆମେ ସାମୟିକ ଭାବେ App Store ରେ sing-box ଆପ୍ ଅପ୍‌ଡେଟ୍ କରିପାରୁନାହୁଁ (TestFlight ବ୍ୟବହାରକାରୀ ପ୍ରଭାବିତ ହେଉନାହାନ୍ତି)।_

#### 1.12.0-beta.9

* quic-go ର ସଂସ୍କରଣ v0.51.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

### 1.11.9

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

_ସମୀକ୍ଷକ ଭୁଲ୍‌ରେ ଆମେ ନିୟମ ଉଲ୍ଲଙ୍ଘନ କରିଥିବା ନିଷ୍ପତ୍ତି ନେବାରୁ ଆମେ ସାମୟିକ ଭାବେ App Store ରେ sing-box ଆପ୍ ଅପ୍‌ଡେଟ୍ କରିପାରୁନାହୁଁ (TestFlight ବ୍ୟବହାରକାରୀ ପ୍ରଭାବିତ ହେଉନାହାନ୍ତି)।_

#### 1.12.0-beta.5

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

### 1.11.8

* `auto_redirect` ଉନ୍ନତ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

`auto_redirect` ଏବେ TUN ଓ Docker ବ୍ରିଜ୍ ନେଟୱର୍କ ମଧ୍ୟରେ ଥିବା ସୁସଙ୍ଗତତା ସମସ୍ୟା ସମାଧାନ କରେ। [Tun](/configuration/inbound/tun/#auto_redirect) ଦେଖନ୍ତୁ।

_ସମୀକ୍ଷକ ଭୁଲ୍‌ରେ ଆମେ ନିୟମ ଉଲ୍ଲଙ୍ଘନ କରିଥିବା ନିଷ୍ପତ୍ତି ନେବାରୁ ଆମେ ସାମୟିକ ଭାବେ App Store ରେ sing-box ଆପ୍ ଅପ୍‌ଡେଟ୍ କରିପାରୁନାହୁଁ (TestFlight ବ୍ୟବହାରକାରୀ ପ୍ରଭାବିତ ହେଉନାହାନ୍ତି)।_

#### 1.12.0-beta.3

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

### 1.11.7

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

_ସମୀକ୍ଷକ ଭୁଲ୍‌ରେ ଆମେ ନିୟମ ଉଲ୍ଲଙ୍ଘନ କରିଥିବା ନିଷ୍ପତ୍ତି ନେବାରୁ ଆମେ ସାମୟିକ ଭାବେ App Store ରେ sing-box ଆପ୍ ଅପ୍‌ଡେଟ୍ କରିପାରୁନାହୁଁ (TestFlight ବ୍ୟବହାରକାରୀ ପ୍ରଭାବିତ ହେଉନାହାନ୍ତି)।_

#### 1.12.0-beta.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

`auto_redirect` ଏବେ tun ଓ Docker ବ୍ରିଜ୍ ନେଟୱର୍କ ମଧ୍ୟରେ ଥିବା ସୁସଙ୍ଗତତା ସମସ୍ୟା ସମାଧାନ କରେ। [Tun](/configuration/inbound/tun/#auto_redirect) ଦେଖନ୍ତୁ।

### 1.11.6

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

_ସମୀକ୍ଷକ ଭୁଲ୍‌ରେ ଆମେ ନିୟମ ଉଲ୍ଲଙ୍ଘନ କରିଥିବା ନିଷ୍ପତ୍ତି ନେବାରୁ ଆମେ ସାମୟିକ ଭାବେ App Store ରେ sing-box ଆପ୍ ଅପ୍‌ଡେଟ୍ କରିପାରୁନାହୁଁ (TestFlight ବ୍ୟବହାରକାରୀ ପ୍ରଭାବିତ ହେଉନାହାନ୍ତି)।_

#### 1.12.0-alpha.19

* gVisor ର ସଂସ୍କରଣ 20250319.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.0-alpha.18

* ShadowTLS ଇନବାଉଣ୍ଡରେ ୱାଇଲ୍ଡକାର୍ଡ୍ SNI ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni) ଦେଖନ୍ତୁ।

#### 1.12.0-alpha.17

* NTP ସ୍ନିଫର୍ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[ପ୍ରୋଟୋକଲ୍ ସ୍ନିଫିଂ](/configuration/route/sniff/) ଦେଖନ୍ତୁ।

#### 1.12.0-alpha.16

* `domain_resolver` ର ଆଚରଣ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

କେବଳ ଗୋଟିଏ DNS ସର୍ଭର କନଫିଗର୍ ହୋଇଥିଲେ `route.default_domain_resolver` କିମ୍ବା `outbound.domain_resolver` ଏବେ ଇଚ୍ଛାଧୀନ।

[ଡାଏଲ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/dial/#domain_resolver) ଦେଖନ୍ତୁ।

### 1.11.5

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

_ସମୀକ୍ଷକ ଭୁଲ୍‌ରେ ଆମେ ନିୟମ ଉଲ୍ଲଙ୍ଘନ କରିଥିବା ନିଷ୍ପତ୍ତି ନେବାରୁ ଆମେ ସାମୟିକ ଭାବେ App Store ରେ sing-box ଆପ୍ ଅପ୍‌ଡେଟ୍ କରିପାରୁନାହୁଁ (TestFlight ବ୍ୟବହାରକାରୀ ପ୍ରଭାବିତ ହେଉନାହାନ୍ତି)।_

#### 1.12.0-alpha.13

* `predefined` DNS ସର୍ଭରକୁ DNS ନିୟମ କାର୍ଯ୍ୟକୁ ସ୍ଥାନାନ୍ତର କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[DNS ନିୟମ କାର୍ଯ୍ୟ](/configuration/dns/rule_action/#predefined) ଦେଖନ୍ତୁ।

### 1.11.4

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.0-alpha.11

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.0-alpha.10

* AnyTLS ପ୍ରୋଟୋକଲ୍ ଯୋଗ କରାଯାଇଛି **1**
* `resolve` ରୁଟ୍ କାର୍ଯ୍ୟ ଉନ୍ନତ କରାଯାଇଛି **2**
* stdlib ର ECH କାର୍ଯ୍ୟାନ୍ୱୟନକୁ ସ୍ଥାନାନ୍ତର କରାଯାଇଛି **3**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ AnyTLS ପ୍ରୋଟୋକଲ୍ TLS ପ୍ରକ୍ସି ଟ୍ରାଫିକ୍‌ର ବିଶେଷ ଲକ୍ଷଣ କମାଇବା ଦାବି କରେ। ଏଥିରେ ନୂଆ ମଲ୍ଟିପ୍ଲେକ୍ସିଂ ବ୍ୟବସ୍ଥା ରହିଛି।

[AnyTLS ଇନବାଉଣ୍ଡ](/configuration/inbound/anytls/) ଓ [AnyTLS ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/anytls/) ଦେଖନ୍ତୁ।

**2**:

DNS ରୁଟ୍ କାର୍ଯ୍ୟ ଭଳି `resolve` ରୁଟ୍ କାର୍ଯ୍ୟ ଏବେ `disable_cache` ଓ ଅନ୍ୟ ବିକଳ୍ପ ଗ୍ରହଣ କରେ। [ରୁଟ୍ କାର୍ଯ୍ୟ](/configuration/route/rule_action) ଦେଖନ୍ତୁ।

**3**:

[TLS](/configuration/shared/tls) ଦେଖନ୍ତୁ।

`with_ech` ବିଲ୍ଡ ଟ୍ୟାଗ୍ ଆଉ ଆବଶ୍ୟକ ନଥିବାରୁ ହଟାଯାଇଛି।

#### 1.12.0-alpha.7

* Tailscale DNS ସର୍ଭର ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[Tailscale](/configuration/dns/server/tailscale/) ଦେଖନ୍ତୁ।

#### 1.12.0-alpha.6

* Tailscale ଏଣ୍ଡପଏଣ୍ଟ ଯୋଗ କରାଯାଇଛି **1**
* go1.22 ପାଇଁ ସମର୍ଥନ ବନ୍ଦ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[Tailscale](/configuration/endpoint/tailscale/) ଦେଖନ୍ତୁ।

**2**:

ରକ୍ଷଣାବେକ୍ଷଣରେ ଅସୁବିଧା ଯୋଗୁଁ sing-box 1.12.0 କୁ କମ୍ପାଇଲ୍ କରିବା ପାଇଁ ଅତି କମ୍‌ରେ Go 1.23 ଆବଶ୍ୟକ।

Windows 7 ବ୍ୟବହାରକାରୀଙ୍କ ପାଇଁ ପୁରୁଣା ବାଇନାରୀ ଏବେ ବି Go 1.23 ଓ [MetaCubeX/go](https://github.com/MetaCubeX/go) ର ପ୍ୟାଚ୍ ସାହାଯ୍ୟରେ କମ୍ପାଇଲ୍ ହୁଏ।

### 1.11.3

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

_ନିରନ୍ତର ଏକୀକରଣ ପ୍ରକ୍ରିୟାରେ ତ୍ରୁଟି ଯୋଗୁଁ ଭୁଲ ବାଇନାରୀ ପ୍ରକାଶ ପାଇଥିବାରୁ ଏହି ସଂସ୍କରଣ 1.11.2 କୁ ଓଭରରାଇଟ୍ କରେ।_

#### 1.12.0-alpha.5

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

### 1.11.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.0-alpha.2

* quic-go ର ସଂସ୍କରଣ v0.49.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.12.0-alpha.1

* DNS ସର୍ଭରଗୁଡ଼ିକ ପୁନର୍ଗଠନ କରାଯାଇଛି **1**
* ଡୋମେନ୍ ରିଜଲ୍‌ଭର୍ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି**2**
* TLS ଫ୍ରାଗମେଣ୍ଟ୍ ରୁଟ୍ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **3**
* ସାର୍ଟିଫିକେଟ୍ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **4**

**1**:

ଉତ୍ତମ କାର୍ଯ୍ୟଦକ୍ଷତା ଓ କ୍ଷମତା ବଢ଼ାଇବା ସୁବିଧା ପାଇଁ DNS ସର୍ଭରଗୁଡ଼ିକ ପୁନର୍ଗଠନ କରାଯାଇଛି।

[DNS ସର୍ଭର](/configuration/dns/server/) ଦେଖନ୍ତୁ।

ମାଇଗ୍ରେସନ୍ ପାଇଁ [ନୂଆ DNS ସର୍ଭର ଫର୍ମାଟ୍‌କୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#ନୂତନ-dns-ସର୍ଭର-ଫର୍ମାଟ୍କୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-to-new-dns-server-formats) ଦେଖନ୍ତୁ।

ପୁରୁଣା ଫର୍ମାଟ୍ ପାଇଁ ସୁସଙ୍ଗତତା sing-box 1.14.0 ରେ ହଟାଯିବ।

**2**:

ପୁରୁଣା `outbound` DNS ନିୟମଗୁଡ଼ିକ ଅପ୍ରଚଳିତ ଓ ଏଗୁଡ଼ିକ ବଦଳରେ ନୂଆ `domain_resolver` ବିକଳ୍ପ ବ୍ୟବହାର କରିପାରିବେ।

[ଡାଏଲ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/dial/#domain_resolver) ଓ [ରୁଟ୍](/configuration/route/#default_domain_resolver) ଦେଖନ୍ତୁ।

ମାଇଗ୍ରେସନ୍ ପାଇଁ [ଆଉଟବାଉଣ୍ଡ DNS ନିୟମ ଆଇଟମ୍‌କୁ ଡୋମେନ୍ ରିଜଲ୍‌ଭର୍‌କୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#ଆଉଟବାଉଣ୍ଡ-dns-ନିୟମ-ଆଇଟମ୍ଗୁଡ଼ିକୁ-ଡୋମେନ୍-ରିଜଲ୍ଭର୍କୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-outbound-dns-rule-items-to-domain-resolver) ଦେଖନ୍ତୁ।

**3**:

ନୂଆ TLS ଫ୍ରାଗମେଣ୍ଟ୍ ରୁଟ୍ ବିକଳ୍ପ ସାହାଯ୍ୟରେ ଆପଣ ଫାୟାରୱାଲ୍ ବାଇପାସ୍ କରିବାକୁ TLS ହ୍ୟାଣ୍ଡସେକ୍ ବିଭାଜନ କରିପାରିବେ।

ଏହି ସୁବିଧା **ପ୍ଲେନ୍‌ଟେକ୍ସଟ୍ ପ୍ୟାକେଟ୍ ମେଳ** ଉପରେ ଆଧାରିତ ସରଳ ଫାୟାରୱାଲ୍ ଏଡ଼ାଇବା ପାଇଁ ତିଆରି। ପ୍ରକୃତ ସେନ୍ସରସିପ୍ ଏଡ଼ାଇବାକୁ ଏହା ବ୍ୟବହାର କରିବା ଉଚିତ ନୁହେଁ।

କାର୍ଯ୍ୟଦକ୍ଷତା ଦୃଷ୍ଟିରୁ ଏହା ତିଆରି ହୋଇନଥିବାରୁ ସମସ୍ତ ସଂଯୋଗରେ ଲାଗୁ କରନ୍ତୁ ନାହିଁ। କେବଳ ଅବରୋଧ ହୋଇଥିବା ଜଣାଶୁଣା ସର୍ଭର ନାମରେ ଲାଗୁ କରନ୍ତୁ।

[ରୁଟ୍ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#tls_fragment) ଦେଖନ୍ତୁ।

**4**:

ନୂଆ ସାର୍ଟିଫିକେଟ୍ ବିକଳ୍ପ ସାହାଯ୍ୟରେ ଆପଣ ବିଶ୍ୱସ୍ତ X509 CA ସାର୍ଟିଫିକେଟ୍‌ର ଡିଫଲ୍ଟ ତାଲିକା ପରିଚାଳନା କରିପାରିବେ।

ସିଷ୍ଟମ୍ ସାର୍ଟିଫିକେଟ୍ ତାଲିକା ପାଇଁ Go ଠିକ୍ ଭାବରେ Android ର ବିଶ୍ୱସ୍ତ ସାର୍ଟିଫିକେଟ୍ ପଢ଼ୁନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି।

ଆପଣ ଏହା ବଦଳରେ Mozilla Included List ମଧ୍ୟ ବ୍ୟବହାର କରିପାରିବେ କିମ୍ବା ନିଜେ ବିଶ୍ୱସ୍ତ ସାର୍ଟିଫିକେଟ୍ ଯୋଗ କରିପାରିବେ।

[ସାର୍ଟିଫିକେଟ୍](/configuration/certificate/) ଦେଖନ୍ତୁ।

### 1.11.0

1.10 ପରଠାରୁ ଗୁରୁତ୍ୱପୂର୍ଣ୍ଣ ପରିବର୍ତ୍ତନଗୁଡ଼ିକ:

* ନିୟମ କାର୍ଯ୍ୟ ଆରମ୍ଭ କରାଯାଇଛି **1**
* tun ର ସୁସଙ୍ଗତତା ଉନ୍ନତ କରାଯାଇଛି **3**
* ରୁଟ୍ ବିକଳ୍ପଗୁଡ଼ିକ ରୁଟ୍ କାର୍ଯ୍ୟରେ ମିଶାଯାଇଛି **4**
* `network_type`, `network_is_expensive` ଓ `network_is_constrainted` ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି **5**
* ଏକାଧିକ ନେଟୱର୍କରେ ଡାଏଲିଂ ଯୋଗ କରାଯାଇଛି **6**
* `cache_capacity` DNS ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **7**
* `override_address` ଓ `override_port` ରୁଟ୍ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **8**
* WireGuard ଆଉଟବାଉଣ୍ଡକୁ ଏଣ୍ଡପଏଣ୍ଟକୁ ଅପ୍‌ଗ୍ରେଡ୍ କରାଯାଇଛି **9**
* WireGuard ରେ UDP GSO ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* GSO କୁ ପରିସ୍ଥିତି ଅନୁସାରେ ଖାପ ଖୁଆଇବା ଯୋଗ୍ୟ କରାଯାଇଛି **10**
* UDP ଟାଇମ୍‌ଆଉଟ୍ ରୁଟ୍ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **11**
* Hysteria2 ପାଇଁ ଅଧିକ ମାସ୍କରେଡ୍ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **12**
* `rule-set merge` କମାଣ୍ଡ ଯୋଗ କରାଯାଇଛି
* Hysteria2 ରେ ପୋର୍ଟ୍ ହପିଂ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **13**
* Hysteria2 `ignore_client_bandwidth` ର ଆଚରଣ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **14**

**1**:

ନୂଆ ନିୟମ କାର୍ଯ୍ୟ ପୁରୁଣା ଇନବାଉଣ୍ଡ ଫିଲ୍ଡ ଓ ସ୍ୱତନ୍ତ୍ର ଆଉଟବାଉଣ୍ଡ ଫିଲ୍ଡର ସ୍ଥାନ ନିଏ ଏବଂ ପ୍ରି-ମ୍ୟାଚ୍ ପାଇଁ ବ୍ୟବହାର କରିହୁଏ **2**।

[ନିୟମ](/configuration/route/rule/), [ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/), [DNS ନିୟମ](/configuration/dns/rule/) ଓ [DNS ନିୟମ କାର୍ଯ୍ୟ](/configuration/dns/rule_action/) ଦେଖନ୍ତୁ।

ମାଇଗ୍ରେସନ୍ ପାଇଁ [ପୁରୁଣା ସ୍ୱତନ୍ତ୍ର ଆଉଟବାଉଣ୍ଡକୁ ନିୟମ କାର୍ଯ୍ୟକୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#ପୁରୁଣା-ବିଶେଷ-ଆଉଟବାଉଣ୍ଡଗୁଡ଼ିକୁ-ନିୟମ-କାର୍ଯ୍ୟକୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-legacy-special-outbounds-to-rule-actions), [ପୁରୁଣା ଇନବାଉଣ୍ଡ ଫିଲ୍ଡକୁ ନିୟମ କାର୍ଯ୍ୟକୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#ପୁରୁଣା-ଇନବାଉଣ୍ଡ-ଫିଲ୍ଡଗୁଡ଼ିକୁ-ନିୟମ-କାର୍ଯ୍ୟକୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-legacy-inbound-fields-to-rule-actions) ଓ [ପୁରୁଣା DNS ରୁଟ୍ ବିକଳ୍ପକୁ ନିୟମ କାର୍ଯ୍ୟକୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) ଦେଖନ୍ତୁ।

**2**:

Surge ର ପ୍ରି-ମ୍ୟାଚ୍ ଭଳି।

ବିଶେଷ କରି tun ର ସୁସଙ୍ଗତତା ବଢ଼ାଇବାକୁ ନୂଆ ନିୟମ କାର୍ଯ୍ୟ ସାହାଯ୍ୟରେ ଆପଣ ସଂଯୋଗ ସ୍ଥାପିତ ହେବା ପୂର୍ବରୁ TCP RST (TCP ସଂଯୋଗ ପାଇଁ) ଓ ICMP ପୋର୍ଟ୍ ଅପହଞ୍ଚ (UDP ପ୍ୟାକେଟ୍ ପାଇଁ) ଦେଇ ସଂଯୋଗ ପ୍ରତ୍ୟାଖ୍ୟାନ କରିପାରିବେ।

[ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/) ଦେଖନ୍ତୁ।

**3**:

`gvisor` tun ଷ୍ଟ୍ୟାକ୍ ସକ୍ରିୟ ଥିଲେ ଅନୁରୋଧ ରୁଟିଂ ପାର୍ ହେଲେ ମଧ୍ୟ ଆଉଟବାଉଣ୍ଡ ସଂଯୋଗ ସ୍ଥାପନ ବିଫଳ ହେଲେ ସଂଯୋଗ ସ୍ଥାପିତ ହେବା ଆବଶ୍ୟକ ନାହିଁ ଏବଂ ଉତ୍ତରରେ TCP RST ପଠାଯାଏ।

**4**:

DNS ରୁଟ୍ କାର୍ଯ୍ୟର ରୁଟ୍ ବିକଳ୍ପଗୁଡ଼ିକ ଆଉ ଅପ୍ରଚଳିତ ଗଣାଯିବ ନାହିଁ। [DNS ରୁଟ୍ କାର୍ଯ୍ୟ](/configuration/dns/rule_action/) ଦେଖନ୍ତୁ।

ଏବେ ରୁଟ୍ କାର୍ଯ୍ୟରେ `udp_disable_domain_unmapping` ଓ `udp_connect` ମଧ୍ୟ କନଫିଗର୍ କରିହୁଏ। [ରୁଟ୍ କାର୍ଯ୍ୟ](/configuration/route/rule_action/) ଦେଖନ୍ତୁ।

**5**:

ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟରେ ବ୍ୟବହାର କଲେ ନୂଆ ରୁଟିଂ ନିୟମ ଆଇଟମ୍ ସାହାଯ୍ୟରେ ଆପଣ ନେଟୱର୍କ ପ୍ରକାର (WIFI, ସେଲ୍ୟୁଲାର୍ ଇତ୍ୟାଦି), ନେଟୱର୍କ ମହଙ୍ଗା କି ନୁହେଁ ଓ Low Data Mode ସକ୍ରିୟ ଅଛି କି ନାହିଁ ମେଳାଇପାରିବେ।

[ରୁଟ୍ ନିୟମ](/configuration/route/rule/), [DNS ରୁଟ୍ ନିୟମ](/configuration/dns/rule/) ଓ [ହେଡଲେସ୍ ନିୟମ](/configuration/rule-set/headless-rule/) ଦେଖନ୍ତୁ।

**6**:

Surge ର ରଣନୀତି ଭଳି।

ନୂଆ ବିକଳ୍ପ ସାହାଯ୍ୟରେ ଆପଣ ଏକାଧିକ ନେଟୱର୍କ ଇଣ୍ଟରଫେସ୍ ବ୍ୟବହାର କରି ସଂଯୋଗ କରିପାରିବେ, ଗୋଟିଏ ପ୍ରକାର ଇଣ୍ଟରଫେସ୍‌କୁ ଅଗ୍ରାଧିକାର ଦେଇପାରିବେ କିମ୍ବା କେବଳ ତାହାକୁ ବ୍ୟବହାର କରିପାରିବେ। ଅନ୍ୟ ଇଣ୍ଟରଫେସ୍‌କୁ ଫେରିବାକୁ ଟାଇମ୍‌ଆଉଟ୍ ମଧ୍ୟ କନଫିଗର୍ କରିପାରିବେ।

[ଡାଏଲ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/dial/#network_strategy), [ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#network_strategy) ଓ [ରୁଟ୍](/configuration/route/#default_network_strategy) ଦେଖନ୍ତୁ।

**7**:

[DNS](/configuration/dns/#cache_capacity) ଦେଖନ୍ତୁ।

**8**:

[ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#override_address) ଓ [ଗନ୍ତବ୍ୟ ଓଭରରାଇଡ୍ ଫିଲ୍ଡକୁ ରୁଟ୍ ବିକଳ୍ପକୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#ଗନ୍ତବ୍ୟ-ଓଭରରାଇଡ୍-ଫିଲ୍ଡଗୁଡ଼ିକୁ-ରୁଟ୍-ବିକଳ୍ପକୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-destination-override-fields-to-route-options) ଦେଖନ୍ତୁ।

**9**:

ନୂଆ WireGuard ଏଣ୍ଡପଏଣ୍ଟ ଇନବାଉଣ୍ଡ ଓ ଆଉଟବାଉଣ୍ଡର ସାମର୍ଥ୍ୟ ଏକାଠି କରେ। ପୁରୁଣା ଆଉଟବାଉଣ୍ଡ sing-box 1.13.0 ରେ ହଟାଯିବ।

[ଏଣ୍ଡପଏଣ୍ଟ](/configuration/endpoint/), [WireGuard ଏଣ୍ଡପଏଣ୍ଟ](/configuration/endpoint/wireguard/) ଓ [WireGuard ଆଉଟବାଉଣ୍ଡ ଫିଲ୍ଡକୁ ରୁଟ୍ ବିକଳ୍ପକୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#wireguard-ଆଉଟବାଉଣ୍ଡକୁ-ଏଣ୍ଡପଏଣ୍ଟକୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-wireguard-outbound-to-endpoint) ଦେଖନ୍ତୁ।

**10**:

WireGuard ଆଉଟବାଉଣ୍ଡ ଓ ଏଣ୍ଡପଏଣ୍ଟ ପାଇଁ GSO ଉପଲବ୍ଧ ଥିଲେ ସ୍ୱୟଂଚାଳିତ ଭାବରେ ସକ୍ରିୟ ହେବ। [WireGuard ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/wireguard/#gso) ଦେଖନ୍ତୁ।

TUN ରୁ GSO ହଟାଯାଇଛି। [ଅପ୍ରଚଳିତ](/deprecated/#tun-ରେ-gso-ବିକଳ୍ପ) ଦେଖନ୍ତୁ।

**11**:

[ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#udp_timeout) ଦେଖନ୍ତୁ।

**12**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) ଦେଖନ୍ତୁ।

**13**:

[Hysteria2](/configuration/outbound/hysteria2/) ଦେଖନ୍ତୁ।

**14**:

`up_mbps` ଓ `down_mbps` ସେଟ୍ ଥିଲେ `ignore_client_bandwidth` ଓଲଟା କ୍ଲାଏଣ୍ଟକୁ BBR CC ବ୍ୟବହାର କରିବାକୁ ଦିଏ ନାହିଁ।

### 1.10.7

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.11.0-beta.20

* Hysteria2 `ignore_client_bandwidth` ର ଆଚରଣ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

`up_mbps` ଓ `down_mbps` ସେଟ୍ ଥିଲେ `ignore_client_bandwidth` ଓଲଟା କ୍ଲାଏଣ୍ଟକୁ BBR CC ବ୍ୟବହାର କରିବାକୁ ଦିଏ ନାହିଁ।

[Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth) ଦେଖନ୍ତୁ।

#### 1.11.0-beta.17

* Hysteria2 ରେ ପୋର୍ଟ୍ ହପିଂ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[Hysteria2](/configuration/outbound/hysteria2/) ଦେଖନ୍ତୁ।

#### 1.11.0-beta.14

* ରୁଟ୍‌ରେ ରୁଟ୍ ଠିକଣା ସେଟ୍ (ବାଦ ଦେବା ସେଟ୍ ସହିତ) ଯୋଗ କରିବାକୁ ଅନୁମତି ଦିଆଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

`auto_redirect` ସକ୍ରିୟ ନଥିଲେ tun ରୁଟ୍‌ରେ `route[_exclude]_address_set` କୁ ସିଧାସଳଖ ଯୋଗ କରନ୍ତୁ (`route[_exclude]_address` ସହ ସମାନ)।

ଧ୍ୟାନ ଦିଅନ୍ତୁ, Android VpnService ବହୁ ସଂଖ୍ୟାରେ ରୁଟ୍ ପରିଚାଳନା କରିପାରୁନଥିବାରୁ (DeadSystemException) ଏହା **Android ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟରେ କାମ କରେ ନାହିଁ**। ତେବେ ସମସ୍ତ କମାଣ୍ଡ ଲାଇନ୍ କ୍ଲାଏଣ୍ଟ ଓ Apple ପ୍ଲାଟଫର୍ମରେ ଏହା ଠିକ୍ ଭାବରେ କାମ କରେ।

[route_address_set](/configuration/inbound/tun/#route_address_set) ଓ [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) ଦେଖନ୍ତୁ।

#### 1.11.0-beta.12

* `rule-set merge` କମାଣ୍ଡ ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.11.0-beta.3

* Hysteria2 ପାଇଁ ଅଧିକ ମାସ୍କରେଡ୍ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[Hysteria2](/configuration/inbound/hysteria2/#masquerade) ଦେଖନ୍ତୁ।

#### 1.11.0-alpha.25

* quic-go ର ସଂସ୍କରଣ v0.48.2 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.11.0-alpha.22

* UDP ଟାଇମ୍‌ଆଉଟ୍ ରୁଟ୍ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#udp_timeout) ଦେଖନ୍ତୁ।

#### 1.11.0-alpha.20

* WireGuard ରେ UDP GSO ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* GSO କୁ ପରିସ୍ଥିତି ଅନୁସାରେ ଖାପ ଖୁଆଇବା ଯୋଗ୍ୟ କରାଯାଇଛି **1**

**1**:

WireGuard ଆଉଟବାଉଣ୍ଡ ଓ ଏଣ୍ଡପଏଣ୍ଟ ପାଇଁ GSO ଉପଲବ୍ଧ ଥିଲେ ସ୍ୱୟଂଚାଳିତ ଭାବରେ ସକ୍ରିୟ ହେବ। [WireGuard ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/wireguard/#gso) ଦେଖନ୍ତୁ।

TUN ରୁ GSO ହଟାଯାଇଛି। [ଅପ୍ରଚଳିତ](/deprecated/#tun-ରେ-gso-ବିକଳ୍ପ) ଦେଖନ୍ତୁ।

#### 1.11.0-alpha.19

* WireGuard ଆଉଟବାଉଣ୍ଡକୁ ଏଣ୍ଡପଏଣ୍ଟକୁ ଅପ୍‌ଗ୍ରେଡ୍ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ WireGuard ଏଣ୍ଡପଏଣ୍ଟ ଇନବାଉଣ୍ଡ ଓ ଆଉଟବାଉଣ୍ଡର ସାମର୍ଥ୍ୟ ଏକାଠି କରେ। ପୁରୁଣା ଆଉଟବାଉଣ୍ଡ sing-box 1.13.0 ରେ ହଟାଯିବ।

[ଏଣ୍ଡପଏଣ୍ଟ](/configuration/endpoint/), [WireGuard ଏଣ୍ଡପଏଣ୍ଟ](/configuration/endpoint/wireguard/) ଓ [WireGuard ଆଉଟବାଉଣ୍ଡ ଫିଲ୍ଡକୁ ରୁଟ୍ ବିକଳ୍ପକୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#wireguard-ଆଉଟବାଉଣ୍ଡକୁ-ଏଣ୍ଡପଏଣ୍ଟକୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-wireguard-outbound-to-endpoint) ଦେଖନ୍ତୁ।

### 1.10.2

* ଅପ୍ରଚଳନ ଚେତାବନୀ ଯୋଗ କରାଯାଇଛି
* HTTP/mixed ଇନବାଉଣ୍ଡରେ WebSocket ସଂଯୋଗ ପ୍ରକ୍ସି କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.11.0-alpha.18

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.11.0-alpha.16

* `cache_capacity` DNS ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **1**
* `override_address` ଓ `override_port` ରୁଟ୍ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[DNS](/configuration/dns/#cache_capacity) ଦେଖନ୍ତୁ।

**2**:

[ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#override_address) ଓ [ଗନ୍ତବ୍ୟ ଓଭରରାଇଡ୍ ଫିଲ୍ଡକୁ ରୁଟ୍ ବିକଳ୍ପକୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#ଗନ୍ତବ୍ୟ-ଓଭରରାଇଡ୍-ଫିଲ୍ଡଗୁଡ଼ିକୁ-ରୁଟ୍-ବିକଳ୍ପକୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-destination-override-fields-to-route-options) ଦେଖନ୍ତୁ।

#### 1.11.0-alpha.15

* ଏକାଧିକ ନେଟୱର୍କରେ ଡାଏଲିଂ ଉନ୍ନତ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ ବିକଳ୍ପ ସାହାଯ୍ୟରେ ଆପଣ ନେଟୱର୍କ ରଣନୀତି ନିଜ ସୁବିଧା ଅନୁସାରେ କନଫିଗର୍ କରିପାରିବେ।

[ଡାଏଲ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/dial/#network_strategy), [ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#network_strategy) ଓ [ରୁଟ୍](/configuration/route/#default_network_strategy) ଦେଖନ୍ତୁ।

#### 1.11.0-alpha.14

* ଏକାଧିକ ନେଟୱର୍କରେ ଡାଏଲିଂ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

Surge ର ରଣନୀତି ଭଳି।

ନୂଆ ବିକଳ୍ପ ସାହାଯ୍ୟରେ ଆପଣ ଏକାଧିକ ନେଟୱର୍କ ଇଣ୍ଟରଫେସ୍ ବ୍ୟବହାର କରି ସଂଯୋଗ କରିପାରିବେ, ଗୋଟିଏ ପ୍ରକାର ଇଣ୍ଟରଫେସ୍‌କୁ ଅଗ୍ରାଧିକାର ଦେଇପାରିବେ କିମ୍ବା କେବଳ ତାହାକୁ ବ୍ୟବହାର କରିପାରିବେ। ଅନ୍ୟ ଇଣ୍ଟରଫେସ୍‌କୁ ଫେରିବାକୁ ଟାଇମ୍‌ଆଉଟ୍ ମଧ୍ୟ କନଫିଗର୍ କରିପାରିବେ।

[ଡାଏଲ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/dial/#network_strategy), [ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/#network_strategy) ଓ [ରୁଟ୍](/configuration/route/#default_network_strategy) ଦେଖନ୍ତୁ।

#### 1.11.0-alpha.13

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.11.0-alpha.12

* ରୁଟ୍ ବିକଳ୍ପଗୁଡ଼ିକ ରୁଟ୍ କାର୍ଯ୍ୟରେ ମିଶାଯାଇଛି **1**
* `network_type`, `network_is_expensive` ଓ `network_is_constrainted` ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

DNS ରୁଟ୍ କାର୍ଯ୍ୟର ରୁଟ୍ ବିକଳ୍ପଗୁଡ଼ିକ ଆଉ ଅପ୍ରଚଳିତ ଗଣାଯିବ ନାହିଁ। [DNS ରୁଟ୍ କାର୍ଯ୍ୟ](/configuration/dns/rule_action/) ଦେଖନ୍ତୁ।

ଏବେ ରୁଟ୍ କାର୍ଯ୍ୟରେ `udp_disable_domain_unmapping` ଓ `udp_connect` ମଧ୍ୟ କନଫିଗର୍ କରିହୁଏ। [ରୁଟ୍ କାର୍ଯ୍ୟ](/configuration/route/rule_action/) ଦେଖନ୍ତୁ।

**2**:

ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟରେ ବ୍ୟବହାର କଲେ ନୂଆ ରୁଟିଂ ନିୟମ ଆଇଟମ୍ ସାହାଯ୍ୟରେ ଆପଣ ନେଟୱର୍କ ପ୍ରକାର (WIFI, ସେଲ୍ୟୁଲାର୍ ଇତ୍ୟାଦି), ନେଟୱର୍କ ମହଙ୍ଗା କି ନୁହେଁ ଓ Low Data Mode ସକ୍ରିୟ ଅଛି କି ନାହିଁ ମେଳାଇପାରିବେ।

[ରୁଟ୍ ନିୟମ](/configuration/route/rule/), [DNS ରୁଟ୍ ନିୟମ](/configuration/dns/rule/) ଓ [ହେଡଲେସ୍ ନିୟମ](/configuration/rule-set/headless-rule/) ଦେଖନ୍ତୁ।

#### 1.11.0-alpha.9

* tun ର ସୁସଙ୍ଗତତା ଉନ୍ନତ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

`gvisor` tun ଷ୍ଟ୍ୟାକ୍ ସକ୍ରିୟ ଥିଲେ ଅନୁରୋଧ ରୁଟିଂ ପାର୍ ହେଲେ ମଧ୍ୟ ଆଉଟବାଉଣ୍ଡ ସଂଯୋଗ ସ୍ଥାପନ ବିଫଳ ହେଲେ ସଂଯୋଗ ସ୍ଥାପିତ ହେବା ଆବଶ୍ୟକ ନାହିଁ ଏବଂ ଉତ୍ତରରେ TCP RST ପଠାଯାଏ।

#### 1.11.0-alpha.7

* ନିୟମ କାର୍ଯ୍ୟ ଆରମ୍ଭ କରାଯାଇଛି **1**

**1**:

ନୂଆ ନିୟମ କାର୍ଯ୍ୟ ପୁରୁଣା ଇନବାଉଣ୍ଡ ଫିଲ୍ଡ ଓ ସ୍ୱତନ୍ତ୍ର ଆଉଟବାଉଣ୍ଡ ଫିଲ୍ଡର ସ୍ଥାନ ନିଏ ଏବଂ ପ୍ରି-ମ୍ୟାଚ୍ ପାଇଁ ବ୍ୟବହାର କରିହୁଏ **2**।

[ନିୟମ](/configuration/route/rule/), [ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/), [DNS ନିୟମ](/configuration/dns/rule/) ଓ [DNS ନିୟମ କାର୍ଯ୍ୟ](/configuration/dns/rule_action/) ଦେଖନ୍ତୁ।

ମାଇଗ୍ରେସନ୍ ପାଇଁ [ପୁରୁଣା ସ୍ୱତନ୍ତ୍ର ଆଉଟବାଉଣ୍ଡକୁ ନିୟମ କାର୍ଯ୍ୟକୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#ପୁରୁଣା-ବିଶେଷ-ଆଉଟବାଉଣ୍ଡଗୁଡ଼ିକୁ-ନିୟମ-କାର୍ଯ୍ୟକୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-legacy-special-outbounds-to-rule-actions), [ପୁରୁଣା ଇନବାଉଣ୍ଡ ଫିଲ୍ଡକୁ ନିୟମ କାର୍ଯ୍ୟକୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#ପୁରୁଣା-ଇନବାଉଣ୍ଡ-ଫିଲ୍ଡଗୁଡ଼ିକୁ-ନିୟମ-କାର୍ଯ୍ୟକୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-legacy-inbound-fields-to-rule-actions) ଓ [ପୁରୁଣା DNS ରୁଟ୍ ବିକଳ୍ପକୁ ନିୟମ କାର୍ଯ୍ୟକୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions) ଦେଖନ୍ତୁ।

**2**:

Surge ର ପ୍ରି-ମ୍ୟାଚ୍ ଭଳି।

ବିଶେଷ କରି tun ର ସୁସଙ୍ଗତତା ବଢ଼ାଇବାକୁ ନୂଆ ନିୟମ କାର୍ଯ୍ୟ ସାହାଯ୍ୟରେ ଆପଣ ସଂଯୋଗ ସ୍ଥାପିତ ହେବା ପୂର୍ବରୁ TCP RST (TCP ସଂଯୋଗ ପାଇଁ) ଓ ICMP ପୋର୍ଟ୍ ଅପହଞ୍ଚ (UDP ପ୍ୟାକେଟ୍ ପାଇଁ) ଦେଇ ସଂଯୋଗ ପ୍ରତ୍ୟାଖ୍ୟାନ କରିପାରିବେ।

[ନିୟମ କାର୍ଯ୍ୟ](/configuration/route/rule_action/) ଦେଖନ୍ତୁ।

#### 1.11.0-alpha.6

* quic-go ର ସଂସ୍କରଣ v0.48.1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* tun ପାଇଁ ଗେଟ୍‌ୱେ ଠିକ୍ ଭାବରେ ସେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.11.0-alpha.2

* ଅପ୍ରଚଳିତ ସୁବିଧା ବ୍ୟବହାର କଲେ ଚେତାବନୀ ଦେବା ବ୍ୟବସ୍ଥା ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.11.0-alpha.1

* quic-go ର ସଂସ୍କରଣ v0.48.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

### 1.10.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

### 1.10.0

1.9 ପରଠାରୁ ଗୁରୁତ୍ୱପୂର୍ଣ୍ଣ ପରିବର୍ତ୍ତନଗୁଡ଼ିକ:

* ଅଟୋ-ରିଡାଇରେକ୍ଟ୍ ଆରମ୍ଭ କରାଯାଇଛି **1**
* AdGuard DNS Filter ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* TUN ଠିକଣା ଫିଲ୍ଡଗୁଡ଼ିକ ମିଶାଯାଇଛି **3**
* `auto-route` ଓ `auto-redirect` ପାଇଁ କଷ୍ଟମ୍ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **4**
* go1.18 ଓ go1.19 ପାଇଁ ସମର୍ଥନ ବନ୍ଦ କରାଯାଇଛି **5**
* JSON କନଫିଗରେସନ୍‌ରେ ଶେଷରେ କମା ରଖିବା ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ସ୍ନିଫର୍‌ଗୁଡ଼ିକ ଉନ୍ନତ କରାଯାଇଛି **6**
* ନୂଆ `inline` ନିୟମ ସେଟ୍ ପ୍ରକାର ଯୋଗ କରାଯାଇଛି **7**
* Clash API ପାଇଁ ଆକ୍ସେସ୍ ନିୟନ୍ତ୍ରଣ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **8**
* `rule_set_ip_cidr_accept_empty` DNS ଠିକଣା ଫିଲ୍ଟର୍ ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି **9**
* ସ୍ଥାନୀୟ ନିୟମ ସେଟ୍‌ରେ ସ୍ୱୟଂଚାଳିତ ରିଲୋଡ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* fsnotify ର ବ୍ୟବହାର ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **10**
* `rule-set match` କମାଣ୍ଡରେ IP ଠିକଣା ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* `rule-set decompile` କମାଣ୍ଡ ଯୋଗ କରାଯାଇଛି
* `process_path_regex` ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି
* uTLS ର ସଂସ୍କରଣ v1.6.7 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **11**
* ନିୟମ ସେଟ୍‌ର ମେମୋରି ବ୍ୟବହାର କମାଯାଇଛି **12**

**1**:

ନୂଆ ଅଟୋ-ରିଡାଇରେକ୍ଟ୍ ସୁବିଧା ଦ୍ୱାରା TUN ପ୍ରକ୍ସି କାର୍ଯ୍ୟଦକ୍ଷତା ବଢ଼ାଇବାକୁ ସ୍ୱୟଂଚାଳିତ ଭାବରେ ସଂଯୋଗ ପୁନଃନିର୍ଦ୍ଦେଶ କନଫିଗର୍ କରିପାରେ।

ଅଟୋ-ରିଡାଇରେକ୍ଟ୍ ସକ୍ରିୟ ଥିଲେ ନୂଆ ରୁଟ୍ ଠିକଣା ସେଟ୍ ବିକଳ୍ପ ସାହାଯ୍ୟରେ ଆପଣ ନିର୍ଦ୍ଦିଷ୍ଟ ନିୟମ ସେଟ୍‌ରୁ ଗନ୍ତବ୍ୟ IP CIDR ନିୟମ ସ୍ୱୟଂଚାଳିତ ଭାବରେ ଫାୟାରୱାଲ୍‌ରେ କନଫିଗର୍ କରିପାରିବେ।

ଉତ୍ତମ କାର୍ଯ୍ୟଦକ୍ଷତା ପାଇଁ ନିର୍ଦ୍ଦିଷ୍ଟ ବା ଅନିର୍ଦ୍ଦିଷ୍ଟ ଗନ୍ତବ୍ୟ sing-box ରୁଟ୍ ବାଇପାସ୍ କରିବେ (ଯଥା ରାଉଟର୍‌ରେ ସିଧା ଟ୍ରାଫିକ୍‌ର ହାର୍ଡୱେର୍ ଅଫଲୋଡିଂ ବଜାୟ ରଖିବା)।

[TUN](/configuration/inbound/tun) ଦେଖନ୍ତୁ।

**2**:

ଏହି ନୂଆ ସୁବିଧା ଦ୍ୱାରା ଆପଣ AdGuard Home ବିନା sing-box ରେ AdGuard DNS Filter ତାଲିକା ବ୍ୟବହାର କରିପାରିବେ।

[AdGuard DNS Filter](/configuration/rule-set/adguard/) ଦେଖନ୍ତୁ।

**3**:

[ମାଇଗ୍ରେସନ୍](/migration/#tun-ଠିକଣା-ଫିଲ୍ଡଗୁଡ଼ିକ-ମିଶ୍ରିତ-ହୋଇଛି-tun-address-fields-are-merged) ଦେଖନ୍ତୁ।

**4**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ଓ [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) ଦେଖନ୍ତୁ।

**5**:

ରକ୍ଷଣାବେକ୍ଷଣରେ ଅସୁବିଧା ଯୋଗୁଁ sing-box 1.10.0 କୁ କମ୍ପାଇଲ୍ କରିବା ପାଇଁ ଅତି କମ୍‌ରେ Go 1.20 ଆବଶ୍ୟକ।

**6**:

BitTorrent, DTLS, RDP ଓ SSH ସ୍ନିଫର୍ ଯୋଗ କରାଯାଇଛି।

QUIC ସ୍ନିଫର୍ ଏବେ Chromium ଅନୁରୋଧରୁ ଠିକ୍ ଭାବରେ ସର୍ଭର ନାମ ବାହାର କରିପାରେ। ଏହା ସାଧାରଣ QUIC କ୍ଲାଏଣ୍ଟ ମଧ୍ୟ ଚିହ୍ନିପାରେ, ଯଥା Chromium, Safari, Firefox, quic-go (Chrome ଛଦ୍ମବେଶରେ ଥିବା uquic ସମେତ)।

**7**:

[ନିୟମ ସେଟ୍](/configuration/rule-set/)ର ନୂଆ ଇନଲାଇନ୍ ପ୍ରକାର (ଏହା ଏବେ ଡିଫଲ୍ଟ ପ୍ରକାର ମଧ୍ୟ) ସାହାଯ୍ୟରେ ଆପଣ ନିୟମ ସେଟ୍ ଫାଇଲ୍ ତିଆରି ନକରି ସିଧାସଳଖ ହେଡଲେସ୍ ନିୟମ ଲେଖିପାରିବେ।

**8**:

ନୂଆ ଆକ୍ସେସ୍ ନିୟନ୍ତ୍ରଣ ବିକଳ୍ପ ସାହାଯ୍ୟରେ ଆପଣ ସ୍ଥାନୀୟ ନେଟୱର୍କରେ Clash ଡ୍ୟାସବୋର୍ଡ୍‌କୁ Clash API ଆକ୍ସେସ୍ କରିବାକୁ ଅନୁମତି ଦେଇପାରିବେ। ସମସ୍ତଙ୍କୁ ଅନୁମତି ଦେବା ବଦଳରେ କେଉଁ ୱେବ୍‌ସାଇଟ୍ API ଆକ୍ସେସ୍ କରିପାରିବେ ତାହା ମଧ୍ୟ ନିଜେ ସୀମିତ କରିପାରିବେ।

[Clash API](/configuration/experimental/clash-api/) ଦେଖନ୍ତୁ।

**9**:

[DNS ନିୟମ](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) ଦେଖନ୍ତୁ।

**10**:

sing-box ଏବେ fsnotify ଠିକ୍ ଭାବରେ ବ୍ୟବହାର କରେ। ଲକ୍ଷ୍ୟ ଫାଇଲ୍ ଲିଭାଗଲେ କିମ୍ବା ନାମ ପରିବର୍ତ୍ତନ (ଯଥା `mv`) ଦ୍ୱାରା ପୁଣି ତିଆରି ହେଲେ ଆଉ ନିରୀକ୍ଷଣ ବନ୍ଦ କରିବ ନାହିଁ।

`tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ଓ `rule_set.path` ସମେତ ରିଲୋଡ୍ ସମର୍ଥନ କରୁଥିବା ସମସ୍ତ ପାଥ୍ ବିକଳ୍ପ ଉପରେ ଏହାର ପ୍ରଭାବ ପଡ଼େ।

**11**:

କିଛି ପୁରୁଣା chrome ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍ ହଟାଯାଇଛି। ଏଗୁଡ଼ିକ ବଦଳରେ chrome ବ୍ୟବହୃତ ହେବ। [utls](/configuration/shared/tls#utls) ଦେଖନ୍ତୁ।

**12**:

[ଉତ୍ସ ଫର୍ମାଟ୍](/configuration/rule-set/source-format/#version) ଦେଖନ୍ତୁ।

### 1.9.7

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.10.0-beta.11

* uTLS ର ସଂସ୍କରଣ v1.6.7 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**

**1**:

କିଛି ପୁରୁଣା chrome ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍ ହଟାଯାଇଛି। ଏଗୁଡ଼ିକ ବଦଳରେ chrome ବ୍ୟବହୃତ ହେବ। [utls](/configuration/shared/tls#utls) ଦେଖନ୍ତୁ।

#### 1.10.0-beta.10

* `process_path_regex` ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

_ସମ୍ଭବତଃ Apple ର ପରିବର୍ତ୍ତିତ ସୁରକ୍ଷା ନୀତି ଯୋଗୁଁ sing-box ର macOS ସ୍ୱତନ୍ତ୍ର ସଂସ୍କରଣ (>=1.9.5/<1.10.0-beta.11) ଏବେ କୌଣସି ସୂଚନା ନଦେଇ ବିଫଳ ହୁଏ। ଆରମ୍ଭ କରିବାକୁ ସିଷ୍ଟମ୍ ଏକ୍ସଟେନସନ୍‌କୁ ନିଜେ **Full Disk Access** ଅନୁମତି ଦେବା ଆବଶ୍ୟକ। ଆଗାମୀ ସଂସ୍କରଣରେ ଆମେ ବ୍ୟବହାରକାରୀଙ୍କୁ ଏ ବିଷୟରେ ଜଣାଇବୁ।_

### 1.9.6

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

### 1.9.5

* quic-go ର ସଂସ୍କରଣ v0.47.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ସିଧା ସଂଯୋଗର ଡାଏଲର୍ ଡୋମେନ୍ ରିଜଲ୍‌ଭ କରୁନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ଖାଲି DNS କ୍ୟାଶ୍ ମିଳିଲେ ତ୍ରୁଟି ଫେରାଉନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* go1.23 ସହ ବିଲ୍ଡ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ଷ୍ଟ୍ରିମ୍ ସ୍ନିଫର୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* clash-api ରେ ଭୁଲ ରିଡାଇରେକ୍ଟ୍ ସୁଧରାଯାଇଛି
* WireGuard ଇଭେଣ୍ଟ୍ ଚ୍ୟାନେଲ୍ ଲିକ୍ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* କ୍ୟାଶ୍ ହୋଇଥିବା ସଂଯୋଗ ପଢ଼ିବାର ସମୟସୀମା ହଟାଇ ଦେଉଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* Windows ରେ ସଂଯୋଗ ବିଚ୍ଛିନ୍ନ ଥିବା ଇଣ୍ଟରଫେସ୍‌କୁ ଡିଫଲ୍ଟ ଭାବରେ ବାଛିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* Apple ପ୍ଲାଟଫର୍ମ କ୍ଲାଏଣ୍ଟର ବଣ୍ଡଲ୍ ପରିଚାୟକ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**

**1**:

[ମାଇଗ୍ରେସନ୍](/migration/#apple-ପ୍ଲାଟଫର୍ମ-କ୍ଲାଏଣ୍ଟରେ-bundle-identifier-ଅପ୍ଡେଟ୍-bundle-identifier-updates-in-apple-platform-clients) ଦେଖନ୍ତୁ।

ଆମେ ସମସ୍ତ sing-box ଆପ୍ ପୁଣି App Store କୁ ଆଣିବାକୁ ଏବେ ବି କାମ କରୁଛୁ। ଏହା ସପ୍ତାହକ ମଧ୍ୟରେ ସରିଯିବା କଥା (App Store ରେ SFI ଓ TestFlight ରେ ଅନ୍ୟଗୁଡ଼ିକ ଏବେଠୁ ଉପଲବ୍ଧ)।

#### 1.10.0-beta.8

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

_ଜଣେ ଇଣ୍ଟରନେଟ୍ ବ୍ୟବହାରକାରୀଙ୍କ ସହାୟତାରେ ଆମେ sing-box ଆପ୍ ପୁଣି App Store କୁ ଆଣୁଛୁ। ଏହା ମାସକ ମଧ୍ୟରେ ସରିଯିବା କଥା (TestFlight ଏବେଠୁ ଉପଲବ୍ଧ)।_

#### 1.10.0-beta.7

* quic-go ର ସଂସ୍କରଣ v0.47.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.10.0-beta.6

* RDP ସ୍ନିଫର୍ ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.10.0-beta.5

* [Clash API](/configuration/experimental/clash-api/) ରେ PNA ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.10.0-beta.3

* SSH ସ୍ନିଫର୍ ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.10.0-beta.2

* go1.23 ସାହାଯ୍ୟରେ ବିଲ୍ଡ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

### 1.9.4

* quic-go ର ସଂସ୍କରଣ v0.46.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* Hysteria2 BBR କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ଡୋମେନ୍ ରଣନୀତି ଅନୁସାରେ HTTPS ipv4hint/ipv6hint ଫିଲ୍ଟର୍ କରାଯାଏ
* Android ରେ ପ୍ରକ୍ରିୟା ନିୟମ ବ୍ୟବହାର କଲେ କ୍ରାଶ୍ ହେବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ଠିକଣା ଫିଲ୍ଟର୍ ନିୟମ IP ବ୍ୟତୀତ ଅନ୍ୟ କ୍ୱେରି ଗ୍ରହଣ କରୁଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* Shadowsocks AEAD ବହୁ-ବ୍ୟବହାରକାରୀ ଇନବାଉଣ୍ଡର UDP ସର୍ଭର ସମସ୍ୟା ସୁଧରାଯାଇଛି
* V2Ray QUIC ଟ୍ରାନ୍ସପୋର୍ଟ୍‌ର ଡିଫଲ୍ଟ ପରବର୍ତ୍ତୀ ପ୍ରୋଟୋକଲ୍ ତାଲିକା ସୁଧରାଯାଇଛି
* ପୋର୍ଟ୍ ପରିସର କନଫିଗରେସନ୍ ବିକଳ୍ପର ଡିଫଲ୍ଟ ଶେଷ ମୂଲ୍ୟ ସୁଧରାଯାଇଛି
* V2Ray ଟ୍ରାନ୍ସପୋର୍ଟ୍ ରିସେଟ୍ କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* `domain_suffix` ପାଇଁ ନିୟମ ସେଟ୍ ନିର୍ମାଣ ସମୟରେ ଏକା ପ୍ରକାର କୀ ଦୁଇଥର ତିଆରି ହେବା ଯୋଗୁଁ ପ୍ୟାନିକ୍ ହେବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ସ୍ନିଫିଂ ସମୟରେ UDP ସଂଯୋଗ ଲିକ୍ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

_ଆମ Apple ଡେଭଲପର୍ ଆକାଉଣ୍ଟରେ ସମସ୍ୟା ଯୋଗୁଁ Apple ପ୍ଲାଟଫର୍ମରେ sing-box ଆପ୍ ସାମୟିକ ଭାବେ ଡାଉନଲୋଡ୍ କିମ୍ବା ଅପ୍‌ଡେଟ୍ କରିହେବ ନାହିଁ। ଆପଣଙ୍କ କମ୍ପାନୀ ବା ସଂସ୍ଥା App Store କୁ ଫେରିବାରେ ଆମକୁ ସାହାଯ୍ୟ କରିବାକୁ ଚାହୁଁଥିଲେ ଦୟାକରି [ଆମ ସହ ଯୋଗାଯୋଗ କରନ୍ତୁ](mailto:contact@sagernet.org)।_

#### 1.10.0-alpha.29

* quic-go ର ସଂସ୍କରଣ v0.46.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.10.0-alpha.25

* AdGuard DNS Filter ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**

**1**:

ଏହି ନୂଆ ସୁବିଧା ଦ୍ୱାରା ଆପଣ AdGuard Home ବିନା sing-box ରେ AdGuard DNS Filter ତାଲିକା ବ୍ୟବହାର କରିପାରିବେ।

[AdGuard DNS Filter](/configuration/rule-set/adguard/) ଦେଖନ୍ତୁ।

#### 1.10.0-alpha.23

* QUIC ସ୍ନିଫର୍‌ରେ Chromium ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* QUIC ସ୍ନିଫର୍‌ରେ କ୍ଲାଏଣ୍ଟ ପ୍ରକାର ଚିହ୍ନଟ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

QUIC ସ୍ନିଫର୍ ଏବେ Chromium ଅନୁରୋଧରୁ ଠିକ୍ ଭାବରେ ସର୍ଭର ନାମ ବାହାର କରିପାରେ। ଏହା ସାଧାରଣ QUIC କ୍ଲାଏଣ୍ଟ ମଧ୍ୟ ଚିହ୍ନିପାରେ, ଯଥା Chromium, Safari, Firefox, quic-go (Chrome ଛଦ୍ମବେଶରେ ଥିବା uquic ସମେତ)।

[ପ୍ରୋଟୋକଲ୍ ସ୍ନିଫିଂ](/configuration/route/sniff/) ଓ [ରୁଟ୍ ନିୟମ](/configuration/route/rule/#client) ଦେଖନ୍ତୁ।

#### 1.10.0-alpha.22

* ନିୟମ ସେଟ୍‌ର ମେମୋରି ବ୍ୟବହାର କମାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[ଉତ୍ସ ଫର୍ମାଟ୍](/configuration/rule-set/source-format/#version) ଦେଖନ୍ତୁ।

#### 1.10.0-alpha.20

* DTLS ସ୍ନିଫର୍ ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.10.0-alpha.19

* `rule-set decompile` କମାଣ୍ଡ ଯୋଗ କରାଯାଇଛି
* `rule-set match` କମାଣ୍ଡରେ IP ଠିକଣା ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.10.0-alpha.18

* ନୂଆ `inline` ନିୟମ ସେଟ୍ ପ୍ରକାର ଯୋଗ କରାଯାଇଛି **1**
* ସ୍ଥାନୀୟ ନିୟମ ସେଟ୍‌ରେ ସ୍ୱୟଂଚାଳିତ ରିଲୋଡ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* fsnotify ର ବ୍ୟବହାର ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[ନିୟମ ସେଟ୍](/configuration/rule-set/)ର ନୂଆ ଇନଲାଇନ୍ ପ୍ରକାର (ଏହା ଏବେ ଡିଫଲ୍ଟ ପ୍ରକାର ମଧ୍ୟ) ସାହାଯ୍ୟରେ ଆପଣ ନିୟମ ସେଟ୍ ଫାଇଲ୍ ତିଆରି ନକରି ସିଧାସଳଖ ହେଡଲେସ୍ ନିୟମ ଲେଖିପାରିବେ।

**2**:

sing-box ଏବେ fsnotify ଠିକ୍ ଭାବରେ ବ୍ୟବହାର କରେ। ଲକ୍ଷ୍ୟ ଫାଇଲ୍ ଲିଭାଗଲେ କିମ୍ବା ନାମ ପରିବର୍ତ୍ତନ (ଯଥା `mv`) ଦ୍ୱାରା ପୁଣି ତିଆରି ହେଲେ ଆଉ ନିରୀକ୍ଷଣ ବନ୍ଦ କରିବ ନାହିଁ।

`tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` ଓ `rule_set.path` ସମେତ ରିଲୋଡ୍ ସମର୍ଥନ କରୁଥିବା ସମସ୍ତ ପାଥ୍ ବିକଳ୍ପ ଉପରେ ଏହାର ପ୍ରଭାବ ପଡ଼େ।

#### 1.10.0-alpha.17

* କିଛି ଅବ୍ୟବସ୍ଥିତ ପରିବର୍ତ୍ତନ **1**
* `rule_set_ipcidr_match_source` ନିୟମ ଆଇଟମ୍‌ର ନାମ ବଦଳାଯାଇଛି **2**
* `rule_set_ip_cidr_accept_empty` DNS ଠିକଣା ଫିଲ୍ଟର୍ ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି **3**
* quic-go ର ସଂସ୍କରଣ v0.45.1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

କିଛି ଠିକ୍‌ଭାବରେ କାମ ନକରିପାରେ। ଦୟାକରି ଏହି ସଂସ୍କରଣରେ ସମସ୍ୟା ଦେଖିଲେ ତୁରନ୍ତ ଜଣାନ୍ତୁ।

**2**:

`rule_set_ipcidr_match_source` ରୁଟ୍ ଓ DNS ନିୟମ ଆଇଟମ୍‌ର ନାମ `rule_set_ip_cidr_match_source` କୁ ବଦଳାଯାଇଛି। sing-box 1.11.0 ରେ ଏଗୁଡ଼ିକ ହଟାଯିବ।

**3**:

[DNS ନିୟମ](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty) ଦେଖନ୍ତୁ।

#### 1.10.0-alpha.16

* `auto-route` ଓ `auto-redirect` ପାଇଁ କଷ୍ଟମ୍ ବିକଳ୍ପଗୁଡ଼ିକ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) ଓ [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark) ଦେଖନ୍ତୁ।

#### 1.10.0-alpha.13

* TUN ଠିକଣା ଫିଲ୍ଡଗୁଡ଼ିକ ମିଶାଯାଇଛି **1**
* ଅଟୋ-ରିଡାଇରେକ୍ଟ୍‌ରେ ରୁଟ୍ ଠିକଣା ସେଟ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**

**1**:

[ମାଇଗ୍ରେସନ୍](/migration/#tun-ଠିକଣା-ଫିଲ୍ଡଗୁଡ଼ିକ-ମିଶ୍ରିତ-ହୋଇଛି-tun-address-fields-are-merged) ଦେଖନ୍ତୁ।

**2**:

ନୂଆ ସୁବିଧା ସାହାଯ୍ୟରେ ଆପଣ ନିର୍ଦ୍ଦିଷ୍ଟ ନିୟମ ସେଟ୍‌ର ଗନ୍ତବ୍ୟ IP CIDR ନିୟମ ସ୍ୱୟଂଚାଳିତ ଭାବରେ ଫାୟାରୱାଲ୍‌ରେ କନଫିଗର୍ କରିପାରିବେ।

ଉତ୍ତମ କାର୍ଯ୍ୟଦକ୍ଷତା ପାଇଁ ନିର୍ଦ୍ଦିଷ୍ଟ ବା ଅନିର୍ଦ୍ଦିଷ୍ଟ ଗନ୍ତବ୍ୟ sing-box ରୁଟ୍ ବାଇପାସ୍ କରିବେ (ଯଥା ରାଉଟର୍‌ରେ ସିଧା ଟ୍ରାଫିକ୍‌ର ହାର୍ଡୱେର୍ ଅଫଲୋଡିଂ ବଜାୟ ରଖିବା)।

[route_address_set](/configuration/inbound/tun/#route_address_set) ଓ [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set) ଦେଖନ୍ତୁ।

#### 1.10.0-alpha.12

* ଅଟୋ-ରିଡାଇରେକ୍ଟ୍ ଠିକ୍ ଭାବରେ nftables ଫରୱାର୍ଡ୍ ଚେନ୍ କନଫିଗର୍ କରୁନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

### 1.9.3

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.10.0-alpha.10

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

### 1.9.2

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.10.0-alpha.8

* go1.18 ଓ go1.19 ପାଇଁ ସମର୍ଥନ ବନ୍ଦ କରାଯାଇଛି **1**
* quic-go ର ସଂସ୍କରଣ v0.45.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* Hysteria2 BBR କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ରକ୍ଷଣାବେକ୍ଷଣରେ ଅସୁବିଧା ଯୋଗୁଁ sing-box 1.10.0 କୁ କମ୍ପାଇଲ୍ କରିବା ପାଇଁ ଅତି କମ୍‌ରେ Go 1.20 ଆବଶ୍ୟକ।

### 1.9.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.10.0-alpha.7

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.10.0-alpha.5

* ଅଟୋ-ରିଡାଇରେକ୍ଟ୍ ଉନ୍ନତ କରାଯାଇଛି **1**

**1**:

nftables ସମର୍ଥନ ଓ DNS ହାଇଜ୍ୟାକିଂ ଯୋଗ କରାଯାଇଛି।

`auto_route` ଓ `auto_redirect` ଥିବା Tun ଇନବାଉଣ୍ଡ ଏବେ ରାଉଟର୍‌ରେ **କୌଣସି ହସ୍ତକ୍ଷେପ ବିନା** ଆଶା ଅନୁସାରେ କାମ କରେ।

#### 1.10.0-alpha.4

* ଅଟୋ-ରିଡାଇରେକ୍ଟ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି **1**
* Linux ରେ ଅଟୋ-ରୁଟ୍ ଉନ୍ନତ କରାଯାଇଛି **2**

**1**:

`auto_route` ଓ `auto_redirect` ଥିବା Tun ଇନବାଉଣ୍ଡ ଏବେ ରାଉଟର୍‌ରେ ଆଶା ଅନୁସାରେ କାମ କରେ।

**2**:

`auto_route` ଓ `strict_route` ଥିବା Tun ଇନବାଉଣ୍ଡ ଏବେ ରାଉଟର୍ ଓ ସର୍ଭରରେ ଆଶା ଅନୁସାରେ କାମ କରେ। କିନ୍ତୁ [exclude_interface](/configuration/inbound/tun/#exclude_interface) ର ବ୍ୟବହାର ଅପ୍‌ଡେଟ୍ କରିବାକୁ ହେବ।

#### 1.10.0-alpha.2

* ଅଟୋ-ରିଡାଇରେକ୍ଟ୍‌କୁ Tun କୁ ସ୍ଥାନାନ୍ତର କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

Linux ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି।

[Tun](/configuration/inbound/tun/#auto_redirect) ଦେଖନ୍ତୁ।

#### 1.10.0-alpha.1

* JSON କନଫିଗରେସନ୍‌ରେ ଶେଷରେ କମା ରଖିବା ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* Android ପାଇଁ ସରଳ ଅଟୋ-ରିଡାଇରେକ୍ଟ୍ ଯୋଗ କରାଯାଇଛି **1**
* BitTorrent ସ୍ନିଫର୍ ଯୋଗ କରାଯାଇଛି **2**

**1**:

ଏହା ସାହାଯ୍ୟରେ ଆପଣ sing-box Android କ୍ଲାଏଣ୍ଟରେ ରିଡାଇରେକ୍ଟ୍ ଇନବାଉଣ୍ଡ ବ୍ୟବହାର କରିପାରିବେ। ଏହା su ମାଧ୍ୟମରେ IPv4 TCP ପୁନଃନିର୍ଦ୍ଦେଶ ସ୍ୱୟଂଚାଳିତ ଭାବରେ କନଫିଗର୍ କରେ।

ସିଷ୍ଟମ୍ HTTP ପ୍ରକ୍ସି ତୁଳନାରେ ରିଡାଇରେକ୍ଟ୍ ଦ୍ୱାରା ଭଲ ଭାବରେ ଶକ୍ତି ସଞ୍ଚୟ ହୁଏ ବୋଲି ଭାବୁଥିବା କିଛି OCD ରୋଗୀଙ୍କ ଲକ୍ଷଣ ଏହା ଫଳରେ କମିପାରେ।

[Redirect](/configuration/inbound/redirect/) ଦେଖନ୍ତୁ।

**2**:

[ପ୍ରୋଟୋକଲ୍ ସ୍ନିଫିଂ](/configuration/route/sniff/) ଦେଖନ୍ତୁ।

### 1.9.0

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

1.8 ପରଠାରୁ ଗୁରୁତ୍ୱପୂର୍ଣ୍ଣ ପରିବର୍ତ୍ତନଗୁଡ଼ିକ:

* `domain_suffix` ର ଆଚରଣ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**
* Windows ରେ `process_path` ର ଫର୍ମାଟ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **2**
* ଠିକଣା ଫିଲ୍ଟର୍ DNS ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି **3**
* `client-subnet` DNS ବିକଳ୍ପ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **4**
* ପ୍ରତ୍ୟାଖ୍ୟାତ DNS ଉତ୍ତର କ୍ୟାଶ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **5**
* `bypass_domain` ଓ `search_domain` ପ୍ଲାଟଫର୍ମ HTTP ପ୍ରକ୍ସି ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **6**
* DNS ନିୟମରେ `rule_set_ipcidr_match_source` ଆଇଟମ୍ ନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି **7**
* Windows ର ପାୱାର୍ ଇଭେଣ୍ଟ୍ ପରିଚାଳନା କରାଯାଏ
* `dns.independent_cache` ନିଷ୍କ୍ରିୟ ଥିଲେ fake-ip DNS ଟ୍ରାନ୍ସପୋର୍ଟ୍ ପାଇଁ କ୍ୟାଶ୍ ସବୁବେଳେ ନିଷ୍କ୍ରିୟ ରହେ
* DNS ଉତ୍ତର କାଟଛାଣ୍ଟ ଆଚରଣ ଉନ୍ନତ କରାଯାଇଛି
* Hysteria ପ୍ରୋଟୋକଲ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* quic-go ର ସଂସ୍କରଣ v0.43.1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* gVisor ର ସଂସ୍କରଣ 20240422.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* TunnelVision ଆକ୍ରମଣର ପ୍ରଭାବ କମାଯାଇଛି **8**

**1**:

[ମାଇଗ୍ରେସନ୍](/migration/#domain_suffix-ଆଚରଣ-ଅପ୍ଡେଟ୍-domain_suffix-behavior-update) ଦେଖନ୍ତୁ।

**2**:

[ମାଇଗ୍ରେସନ୍](/migration/#windows-ରେ-process_path-ଫର୍ମାଟ୍-ଅପ୍ଡେଟ୍-process_path-format-update-on-windows) ଦେଖନ୍ତୁ।

**3**:

ନୂଆ DNS ସୁବିଧା ସାହାଯ୍ୟରେ ଆପଣ **DNS ଲିକ୍** ମାଧ୍ୟମରେ ଚୀନ୍‌ର ୱେବ୍‌ସାଇଟ୍‌ଗୁଡ଼ିକୁ ଅଧିକ ସଠିକ୍ ଭାବେ ବାଇପାସ୍ କରିପାରିବେ। ଏହି ପଦ୍ଧତି ବ୍ୟବହାର କଲେ ସାଧାରଣ ସ୍ଥାନୀୟ DNS ବ୍ୟବହାର କରନ୍ତୁ ନାହିଁ।

[ପୁରୁଣା ଠିକଣା ଫିଲ୍ଟର୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/dns/rule#ପୁରୁଣା-ଠିକଣା-ଫିଲ୍ଟର୍-ଫିଲ୍ଡଗୁଡ଼ିକ-legacy-address-filter-fields) ଦେଖନ୍ତୁ।

[କ୍ଲାଏଣ୍ଟ ଉଦାହରଣ](/manual/proxy/client#ଚୀନ୍-ବ୍ୟବହାରକାରୀଙ୍କ-ପାଇଁ-ଟ୍ରାଫିକ୍-ବାଇପାସ୍-ବ୍ୟବହାର-traffic-bypass-usage-for-chinese-users) ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି।

**4**:

[DNS](/configuration/dns), [DNS ସର୍ଭର](/configuration/dns/server) ଓ [DNS ନିୟମଗୁଡ଼ିକ](/configuration/dns/rule) ଦେଖନ୍ତୁ।

ଏହି ସୁବିଧା ଯୋଗୁଁ `alpha.1` ରେ ଉଲ୍ଲେଖ ଥିବା ପରିସ୍ଥିତିରେ DNS ଅନୁରୋଧ ଆଉ ଲିକ୍ ହୁଏ ନାହିଁ। ତେଣୁ [କ୍ଲାଏଣ୍ଟ ଉଦାହରଣ](/manual/proxy/client#ଚୀନ୍-ବ୍ୟବହାରକାରୀଙ୍କ-ପାଇଁ-ଟ୍ରାଫିକ୍-ବାଇପାସ୍-ବ୍ୟବହାର-traffic-bypass-usage-for-chinese-users) ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି।

**5**:

ନୂଆ ସୁବିଧା ସାହାଯ୍ୟରେ ଆପଣ [ପୁରୁଣା ଠିକଣା ଫିଲ୍ଟର୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/dns/rule/#ପୁରୁଣା-ଠିକଣା-ଫିଲ୍ଟର୍-ଫିଲ୍ଡଗୁଡ଼ିକ-legacy-address-filter-fields) ର ଯାଞ୍ଚ ଫଳାଫଳ ମିଆଦ ସରିବା ପର୍ଯ୍ୟନ୍ତ କ୍ୟାଶ୍ କରିପାରିବେ।

**6**:

[TUN](/configuration/inbound/tun) ଇନବାଉଣ୍ଡ ଦେଖନ୍ତୁ।

**7**:

[DNS ନିୟମ](/configuration/dns/rule/) ଦେଖନ୍ତୁ।

**8**:

[TunnelVision](/manual/misc/tunnelvision) ଦେଖନ୍ତୁ।

#### 1.9.0-rc.22

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-rc.20

* Linux ଅଟୋ-ରୁଟ୍‌ରେ `*_route_address` କୁ ଅଗ୍ରାଧିକାର ଦିଆଯାଇଛି
* Darwin ଅଟୋ-ରୁଟ୍‌ରେ `*_route_address` ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି

#### 1.8.14

* Hysteria2 ପ୍ୟାନିକ୍ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-rc.18

* EDNS0 କ୍ଲାଏଣ୍ଟ ସବନେଟ୍ ବିକଳ୍ପରେ କଷ୍ଟମ୍ ପ୍ରିଫିକ୍ସ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* Hysteria2 କ୍ରାଶ୍ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* `store_rdrc` ନଷ୍ଟ ହେଉଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* quic-go ର ସଂସ୍କରଣ v0.43.1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-rc.16

* TunnelVision ଆକ୍ରମଣର ପ୍ରଭାବ କମାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[TunnelVision](/manual/misc/tunnelvision) ଦେଖନ୍ତୁ।

#### 1.9.0-rc.15

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.13

* fake-ip ମ୍ୟାପିଂ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-rc.14

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-rc.13

* Hysteria ପ୍ରୋଟୋକଲ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* quic-go ର ସଂସ୍କରଣ v0.43.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* gVisor ର ସଂସ୍କରଣ 20240422.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.12

* ଏବେ ଆମର ଅଫିସିଆଲ୍ APT ଓ DNF ରିପୋଜିଟୋରୀ ଅଛି **1**
* QUIC ପ୍ରୋଟୋକଲ୍‌ର ପ୍ୟାକେଟ୍ MTU ସୁଧରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ସ୍ଥିର ଓ ବିଟା ସଂସ୍କରଣ ସମେତ, <https://sing-box.sagernet.org/installation/package-manager/> ଦେଖନ୍ତୁ

#### 1.9.0-rc.11

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.11

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.10

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-beta.17

* `quic-go` ର ସଂସ୍କରଣ v0.42.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-beta.16

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

_Apple ଆମର TestFlight ବଣ୍ଟନ ସାମୟିକ ଭାବେ ବନ୍ଦ କରିଛି (ସମ୍ଭବତଃ ଅତ୍ୟଧିକ ବିଟା ସଂସ୍କରଣ ଯୋଗୁଁ)। ଆପଣ ଏବେ ପରୀକ୍ଷଣରେ ଯୋଗ ଦେଇପାରିବେ ନାହିଁ କିମ୍ବା sing-box ବିଟା ଆପ୍ ଇନଷ୍ଟଲ୍ ବା ଅପ୍‌ଡେଟ୍ କରିପାରିବେ ନାହିଁ। ଦୟାକରି ପ୍ରକ୍ରିୟା ସରିବା ପର୍ଯ୍ୟନ୍ତ ଧୈର୍ଯ୍ୟର ସହ ଅପେକ୍ଷା କରନ୍ତୁ।_

#### 1.9.0-beta.14

* gVisor ର ସଂସ୍କରଣ 20240212.0-65-g71212d503 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.9

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.8

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-beta.7

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-beta.6

* ଠିକଣା ଫିଲ୍ଟର୍ DNS ନିୟମ ଆଇଟମ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି **1**
* DNS ଆଉଟବାଉଣ୍ଡ ଭୁଲ ଡାଟା ଫେରାଉଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

କେତେକ ପରିସ୍ଥିତିରେ ଠିକଣା ଫିଲ୍ଟର୍ DNS ନିୟମ ଭୁଲ୍‌ରେ ପ୍ରତ୍ୟାଖ୍ୟାନ ହେଉଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି। ଫଳାଫଳ ସଞ୍ଚୟ କରିବାକୁ `store_rdrc` ସକ୍ରିୟ କରିଥିଲେ କ୍ୟାଶ୍ ଫାଇଲ୍ ଖାଲି କରିବା କଥା ବିଚାର କରନ୍ତୁ।

#### 1.8.7

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-alpha.15

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-alpha.14

* DNS ଉତ୍ତର କାଟଛାଣ୍ଟ ଆଚରଣ ଉନ୍ନତ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-alpha.13

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.6

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-alpha.12

* Windows ର ପାୱାର୍ ଇଭେଣ୍ଟ୍ ପରିଚାଳନା କରାଯାଏ
* `dns.independent_cache` ନିଷ୍କ୍ରିୟ ଥିଲେ fake-ip DNS ଟ୍ରାନ୍ସପୋର୍ଟ୍ ପାଇଁ କ୍ୟାଶ୍ ସବୁବେଳେ ନିଷ୍କ୍ରିୟ ରହେ
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-alpha.11

* DNS ନିୟମରେ `rule_set_ipcidr_match_source` ଆଇଟମ୍ ନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[DNS ନିୟମ](/configuration/dns/rule/) ଦେଖନ୍ତୁ।

#### 1.9.0-alpha.10

* `bypass_domain` ଓ `search_domain` ପ୍ଲାଟଫର୍ମ HTTP ପ୍ରକ୍ସି ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[TUN](/configuration/inbound/tun) ଇନବାଉଣ୍ଡ ଦେଖନ୍ତୁ।

#### 1.9.0-alpha.8

* ପ୍ରତ୍ୟାଖ୍ୟାତ DNS ଉତ୍ତର କ୍ୟାଶ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନୂଆ ସୁବିଧା ସାହାଯ୍ୟରେ ଆପଣ [ପୁରୁଣା ଠିକଣା ଫିଲ୍ଟର୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/dns/rule/#ପୁରୁଣା-ଠିକଣା-ଫିଲ୍ଟର୍-ଫିଲ୍ଡଗୁଡ଼ିକ-legacy-address-filter-fields) ର ଯାଞ୍ଚ ଫଳାଫଳ ମିଆଦ ସରିବା ପର୍ଯ୍ୟନ୍ତ କ୍ୟାଶ୍ କରିପାରିବେ।

#### 1.9.0-alpha.7

* gVisor ର ସଂସ୍କରଣ 20240206.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-alpha.6

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-alpha.3

* `quic-go` ର ସଂସ୍କରଣ v0.41.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.9.0-alpha.2

* `client-subnet` DNS ବିକଳ୍ପ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[DNS](/configuration/dns), [DNS ସର୍ଭର](/configuration/dns/server) ଓ [DNS ନିୟମଗୁଡ଼ିକ](/configuration/dns/rule) ଦେଖନ୍ତୁ।

ଏହି ସୁବିଧା ଯୋଗୁଁ `alpha.1` ରେ ଉଲ୍ଲେଖ ଥିବା ପରିସ୍ଥିତିରେ DNS ଅନୁରୋଧ ଆଉ ଲିକ୍ ହୁଏ ନାହିଁ। ତେଣୁ [କ୍ଲାଏଣ୍ଟ ଉଦାହରଣ](/manual/proxy/client#ଚୀନ୍-ବ୍ୟବହାରକାରୀଙ୍କ-ପାଇଁ-ଟ୍ରାଫିକ୍-ବାଇପାସ୍-ବ୍ୟବହାର-traffic-bypass-usage-for-chinese-users) ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି।

#### 1.9.0-alpha.1

* `domain_suffix` ର ଆଚରଣ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**
* Windows ରେ `process_path` ର ଫର୍ମାଟ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **2**
* ଠିକଣା ଫିଲ୍ଟର୍ DNS ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି **3**

**1**:

[ମାଇଗ୍ରେସନ୍](/migration/#domain_suffix-ଆଚରଣ-ଅପ୍ଡେଟ୍-domain_suffix-behavior-update) ଦେଖନ୍ତୁ।

**2**:

[ମାଇଗ୍ରେସନ୍](/migration/#windows-ରେ-process_path-ଫର୍ମାଟ୍-ଅପ୍ଡେଟ୍-process_path-format-update-on-windows) ଦେଖନ୍ତୁ।

**3**:

ନୂଆ DNS ସୁବିଧା ସାହାଯ୍ୟରେ ଆପଣ **DNS ଲିକ୍** ମାଧ୍ୟମରେ ଚୀନ୍‌ର ୱେବ୍‌ସାଇଟ୍‌ଗୁଡ଼ିକୁ ଅଧିକ ସଠିକ୍ ଭାବେ ବାଇପାସ୍ କରିପାରିବେ। ଏହି ପଦ୍ଧତି ବ୍ୟବହାର କଲେ ସାଧାରଣ ସ୍ଥାନୀୟ DNS ବ୍ୟବହାର କରନ୍ତୁ ନାହିଁ।

[ପୁରୁଣା ଠିକଣା ଫିଲ୍ଟର୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/dns/rule#ପୁରୁଣା-ଠିକଣା-ଫିଲ୍ଟର୍-ଫିଲ୍ଡଗୁଡ଼ିକ-legacy-address-filter-fields) ଦେଖନ୍ତୁ।

[କ୍ଲାଏଣ୍ଟ ଉଦାହରଣ](/manual/proxy/client#ଚୀନ୍-ବ୍ୟବହାରକାରୀଙ୍କ-ପାଇଁ-ଟ୍ରାଫିକ୍-ବାଇପାସ୍-ବ୍ୟବହାର-traffic-bypass-usage-for-chinese-users) ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି।

#### 1.8.5

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.4

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.2

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

### 1.8.0

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

1.7 ପରଠାରୁ ଗୁରୁତ୍ୱପୂର୍ଣ୍ଣ ପରିବର୍ତ୍ତନଗୁଡ଼ିକ:

* କ୍ୟାଶ୍ ଫାଇଲ୍‌କୁ Clash API ରୁ ସ୍ୱତନ୍ତ୍ର ବିକଳ୍ପକୁ ସ୍ଥାନାନ୍ତର କରାଯାଇଛି **1**
* [ନିୟମ ସେଟ୍](/configuration/rule-set/) ଆରମ୍ଭ କରାଯାଇଛି **2**
* `sing-box geoip`, `sing-box geosite` ଓ `sing-box rule-set` କମାଣ୍ଡ ଯୋଗ କରାଯାଇଛି **3**
* ଲଜିକାଲ୍ ନିୟମ ଭିତରେ ଅନ୍ୟ ଲଜିକାଲ୍ ନିୟମ ରଖିବାକୁ ଅନୁମତି ଦିଆଯାଇଛି **4**
* ସ୍ୱତନ୍ତ୍ର `source_ip_is_private` ଓ `ip_is_private` ନିୟମ **5**
* JSON ଡିକୋଡ୍ ତ୍ରୁଟି ବାର୍ତ୍ତାରେ ପ୍ରସଙ୍ଗ ଯୋଗ କରାଯାଇଛି **6**
* ଆଭ୍ୟନ୍ତରୀଣ fake-ip କ୍ୱେରି ପ୍ରତ୍ୟାଖ୍ୟାନ କରାଯାଏ **7**
* TUN ଓ WireGuard ସିଷ୍ଟମ୍ ଇଣ୍ଟରଫେସ୍‌ରେ GSO ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **8**
* URLTest ଆଉଟବାଉଣ୍ଡରେ `idle_timeout` ଯୋଗ କରାଯାଇଛି **9**
* ସରଳ ଲୁପ୍‌ବ୍ୟାକ୍ ଚିହ୍ନଟ ଯୋଗ କରାଯାଇଛି
* ନିଷ୍କ୍ରିୟ ସଂଯୋଗର ମେମୋରି ବ୍ୟବହାର କମାଯାଇଛି
* uTLS ର ସଂସ୍କରଣ 1.5.4 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **10**
* ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **11**

**1**:

[କ୍ୟାଶ୍ ଫାଇଲ୍](/configuration/experimental/cache-file/) ଓ [ମାଇଗ୍ରେସନ୍](/migration/#clash-api-ରୁ-କ୍ୟାଶ୍-ଫାଇଲ୍କୁ-ସ୍ୱାଧୀନ-ବିକଳ୍ପକୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-cache-file-from-clash-api-to-independent-options) ଦେଖନ୍ତୁ।

**2**:

ନିୟମ ସେଟ୍ ହେଉଛି ନିୟମର ସ୍ୱତନ୍ତ୍ର ସଂଗ୍ରହ। କାର୍ଯ୍ୟଦକ୍ଷତା ବଢ଼ାଇବା ପାଇଁ ଏହାକୁ ବାଇନାରୀରେ କମ୍ପାଇଲ୍ କରିହୁଏ। ପୁରୁଣା GeoIP ଓ Geosite ସମ୍ବଳ ତୁଳନାରେ ଏଥିରେ ଅଧିକ ପ୍ରକାର ନିୟମ ରହିପାରେ, ଶୀଘ୍ର ଲୋଡ୍ ହୁଏ, କମ୍ ମେମୋରି ବ୍ୟବହାର କରେ ଓ ସ୍ୱୟଂଚାଳିତ ଭାବରେ ଅପ୍‌ଡେଟ୍ ହୁଏ।

[ରୁଟ୍#rule_set](/configuration/route/#rule_set), [ରୁଟ୍ ନିୟମ](/configuration/route/rule/), [DNS ନିୟମ](/configuration/dns/rule/), [ନିୟମ ସେଟ୍](/configuration/rule-set/), [ଉତ୍ସ ଫର୍ମାଟ୍](/configuration/rule-set/source-format/) ଓ [ହେଡଲେସ୍ ନିୟମ](/configuration/rule-set/headless-rule/) ଦେଖନ୍ତୁ।

GEO ସମ୍ବଳ ମାଇଗ୍ରେସନ୍ ପାଇଁ [GeoIP କୁ ନିୟମ ସେଟ୍‌କୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#geoip-କୁ-ନିୟମ-ସେଟ୍କୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-geoip-to-rule-sets) ଓ [Geosite କୁ ନିୟମ ସେଟ୍‌କୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#geosite-କୁ-ନିୟମ-ସେଟ୍କୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-geosite-to-rule-sets) ଦେଖନ୍ତୁ।

**3**:

ନୂଆ କମାଣ୍ଡ GeoIP, Geosite ଓ ନିୟମ ସେଟ୍ ସମ୍ବଳ ପରିଚାଳନା କରନ୍ତି ଏବଂ GEO ସମ୍ବଳକୁ ନିୟମ ସେଟ୍‌କୁ ମାଇଗ୍ରେଟ୍ କରିବାରେ ଆପଣଙ୍କୁ ସାହାଯ୍ୟ କରନ୍ତି।

**4**:

ରୁଟ୍ ନିୟମ, DNS ନିୟମ ଓ ନୂଆ ହେଡଲେସ୍ ନିୟମରେ ଏବେ ଲଜିକାଲ୍ ନିୟମ ଭିତରେ ଅନ୍ୟ ଲଜିକାଲ୍ ନିୟମ ରଖିହୁଏ।

**5**:

GeoIP ରେ `private` ନାମକ ଦେଶ କେବେ ନଥିଲା। ପ୍ରକୃତରେ ଏହା V2Ray ଭିତରେ କାର୍ଯ୍ୟକାରୀ ହେଉଥିଲା। GeoIP ଅପ୍ରଚଳିତ ହୋଇଥିବାରୁ ଆମେ ଏହି ନିୟମକୁ ସ୍ୱତନ୍ତ୍ର କରିଛୁ। [ମାଇଗ୍ରେସନ୍](/migration/#geoip-କୁ-ନିୟମ-ସେଟ୍କୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-geoip-to-rule-sets) ଦେଖନ୍ତୁ।

**6**:

JSON ପାର୍ସିଂ ତ୍ରୁଟିରେ ଏବେ ବର୍ତ୍ତମାନର କୀ ପାଥ୍ ରହିବ। Go 1.21+ ସାହାଯ୍ୟରେ କମ୍ପାଇଲ୍ କଲେ ହିଁ ଏହା ଲାଗୁ ହୁଏ।

**7**:

ସମସ୍ତ ଆଭ୍ୟନ୍ତରୀଣ DNS କ୍ୱେରି ଏବେ `server` ର ପ୍ରକାର `fakeip` ଥିବା DNS ନିୟମଗୁଡ଼ିକ ଏଡ଼ାଇ ଯାଏ। ଡିଫଲ୍ଟ DNS ସର୍ଭର ଆଉ `fakeip` ହୋଇପାରିବ ନାହିଁ।

ଏହି ପରିବର୍ତ୍ତନ ଭୁଲ୍ ବ୍ୟବହାର ରୋକିବାକୁ ଉଦ୍ଦିଷ୍ଟ। ସାଧାରଣତଃ ଏଥିପାଇଁ କିଛି କରିବାକୁ ପଡ଼ିବ ନାହିଁ।

**8**:

[TUN](/configuration/inbound/tun/) ଇନବାଉଣ୍ଡ ଓ [WireGuard](/configuration/outbound/wireguard/) ଆଉଟବାଉଣ୍ଡ ଦେଖନ୍ତୁ।

**9**:

URLTest ନିର୍ଦ୍ଦିଷ୍ଟ ସମୟ ଯାଏଁ ନିଷ୍କ୍ରିୟ ରହିଲେ ନିର୍ଦ୍ଧାରିତ ବିଳମ୍ବ ପରୀକ୍ଷା ସାମୟିକ ଭାବେ ବନ୍ଦ ରହିବ।

**10**:

କିଛି ନୂଆ [ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍](/configuration/shared/tls#utls) ଯୋଗ କରାଯାଇଛି। ଏହି ରିଲିଜ୍‌ଠାରୁ uTLS ପାଇଁ ଅତି କମ୍‌ରେ Go 1.20 ଆବଶ୍ୟକ।

**11**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ଓ `wireguard-go` ର ସର୍ବଶେଷ ସଂସ୍କରଣ ଏବଂ `quic-go` ର `0.40.1` ଓ `gvisor` ର `20231204.0` ସଂସ୍କରଣକୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.8.0-rc.11

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.7.8

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.0-rc.10

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.7.7

* V2Ray ଟ୍ରାନ୍ସପୋର୍ଟ୍‌ର `path` ବୈଧତା ଯାଞ୍ଚ ଆଚରଣ ସୁଧରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[V2Ray ଟ୍ରାନ୍ସପୋର୍ଟ୍](/configuration/shared/v2ray-transport/) ଦେଖନ୍ତୁ।

#### 1.8.0-rc.7

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.0-rc.3

* V2Ray ଟ୍ରାନ୍ସପୋର୍ଟ୍‌ର `path` ବୈଧତା ଯାଞ୍ଚ ଆଚରଣ ସୁଧରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[V2Ray ଟ୍ରାନ୍ସପୋର୍ଟ୍](/configuration/shared/v2ray-transport/) ଦେଖନ୍ତୁ।

#### 1.7.6

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.0-rc.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.0-beta.9

* ସରଳ ଲୁପ୍‌ବ୍ୟାକ୍ ଚିହ୍ନଟ ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.7.5

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.0-alpha.17

* TUN ଓ WireGuard ସିଷ୍ଟମ୍ ଇଣ୍ଟରଫେସ୍‌ରେ GSO ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* uTLS ର ସଂସ୍କରଣ 1.5.4 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **2**
* ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **3**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[TUN](/configuration/inbound/tun/) ଇନବାଉଣ୍ଡ ଓ [WireGuard](/configuration/outbound/wireguard/) ଆଉଟବାଉଣ୍ଡ ଦେଖନ୍ତୁ।

**2**:

କିଛି ନୂଆ [ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍](/configuration/shared/tls#utls) ଯୋଗ କରାଯାଇଛି। ଏହି ରିଲିଜ୍‌ଠାରୁ uTLS ପାଇଁ ଅତି କମ୍‌ରେ Go 1.20 ଆବଶ୍ୟକ।

**3**:

`cloudflare-tls`, `gomobile`, `smux`, `tfo-go` ଓ `wireguard-go` ର ସର୍ବଶେଷ ସଂସ୍କରଣ ଏବଂ `gvisor` ର `20231204.0` ସଂସ୍କରଣକୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

ଏଥିରେ କିଛି ଖରାପ ହୋଇପାରେ, ଶୁଭକାମନା!

#### 1.7.4

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

_ଅପେକ୍ଷା ବହୁତ ଦୀର୍ଘ ହେବାରୁ ଏହି ସଂସ୍କରଣ ପାଇଁ Apple App Store ର ଅନୁମୋଦନକୁ ଆଉ ଅପେକ୍ଷା କରାଯାଉନାହିଁ। ତେଣୁ Apple ପ୍ଲାଟଫର୍ମରେ ଅପ୍‌ଡେଟ୍ ବିଳମ୍ବରେ ମିଳିବ।_

#### 1.8.0-alpha.16

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.0-alpha.15

* କିଛି ଅବ୍ୟବସ୍ଥିତ ପରିବର୍ତ୍ତନ **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ନିଷ୍କ୍ରିୟ ସଂଯୋଗର ମେମୋରି ବ୍ୟବହାର କମାଇବା ପାଇଁ ତିଆରି ଏହି ସୁବିଧା ନିମ୍ନଲିଖିତ ପ୍ରୋଟୋକଲ୍‌ରେ କାର୍ଯ୍ୟକାରୀ ହୋଇପାରେ:

| ପ୍ରୋଟୋକଲ୍ | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| HTTP ପ୍ରକ୍ସି ସର୍ଭର | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| ମଲ୍ଟିପ୍ଲେକ୍ସିଂ | ✗ | ✓ |
| ସାଧାରଣ TLS (ଅତିରିକ୍ତ ଉପ-ପ୍ରୋଟୋକଲ୍ ବିନା Trojan/VLESS) | ✓ | /                |
| ଅନ୍ୟ ପ୍ରୋଟୋକଲ୍‌ଗୁଡ଼ିକ | ✗ | ✗ |

ଏହା ସହିତ ଆଗରୁ କାମ କରୁଥିବା ସବୁକିଛି ଖରାପ ହୋଇପାରେ। ଦୟାକରି ଏହି ସଂସ୍କରଣରେ ସମସ୍ୟା ଦେଖିଲେ ତୁରନ୍ତ ଜଣାନ୍ତୁ।

#### 1.8.0-alpha.13

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.0-alpha.10

* URLTest ଆଉଟବାଉଣ୍ଡରେ `idle_timeout` ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

URLTest ନିର୍ଦ୍ଦିଷ୍ଟ ସମୟ ଯାଏଁ ନିଷ୍କ୍ରିୟ ରହିଲେ ନିର୍ଦ୍ଧାରିତ ବିଳମ୍ବ ପରୀକ୍ଷା ସାମୟିକ ଭାବେ ବନ୍ଦ ରହିବ।

#### 1.7.2

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.0-alpha.8

* JSON ଡିକୋଡ୍ ତ୍ରୁଟି ବାର୍ତ୍ତାରେ ପ୍ରସଙ୍ଗ ଯୋଗ କରାଯାଇଛି **1**
* ଆଭ୍ୟନ୍ତରୀଣ fake-ip କ୍ୱେରି ପ୍ରତ୍ୟାଖ୍ୟାନ କରାଯାଏ **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

JSON ପାର୍ସିଂ ତ୍ରୁଟିରେ ଏବେ ବର୍ତ୍ତମାନର କୀ ପାଥ୍ ରହିବ। Go 1.21+ ସାହାଯ୍ୟରେ କମ୍ପାଇଲ୍ କଲେ ହିଁ ଏହା ଲାଗୁ ହୁଏ।

**2**:

ସମସ୍ତ ଆଭ୍ୟନ୍ତରୀଣ DNS କ୍ୱେରି ଏବେ `server` ର ପ୍ରକାର `fakeip` ଥିବା DNS ନିୟମଗୁଡ଼ିକ ଏଡ଼ାଇ ଯାଏ। ଡିଫଲ୍ଟ DNS ସର୍ଭର ଆଉ `fakeip` ହୋଇପାରିବ ନାହିଁ।

ଏହି ପରିବର୍ତ୍ତନ ଭୁଲ୍ ବ୍ୟବହାର ରୋକିବାକୁ ଉଦ୍ଦିଷ୍ଟ। ସାଧାରଣତଃ ଏଥିପାଇଁ କିଛି କରିବାକୁ ପଡ଼ିବ ନାହିଁ।

#### 1.8.0-alpha.7

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.7.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.8.0-alpha.6

* ନିୟମ ସେଟ୍ ମେଳାଇବା ତର୍କ ସୁଧରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଏବେ `rule_set` ନିୟମ ଆଇଟମ୍ ଭିତରେ ଥିବା ନିୟମଗୁଡ଼ିକ ସମ୍ପୂର୍ଣ୍ଣ ଭାବରେ AND ତର୍କ ଅନୁସରଣ କରିବା ବଦଳରେ ନିୟମ ସେଟ୍ ବ୍ୟବହାର କରୁଥିବା ନିୟମରେ ମିଶିଯାଇଥିବା ଭଳି ଧରାଯାଇପାରେ।

#### 1.8.0-alpha.5

* ସମାନ୍ତରାଳ ଭାବରେ ନିୟମ ସେଟ୍ ଆରମ୍ଭ
* ସ୍ୱତନ୍ତ୍ର `source_ip_is_private` ଓ `ip_is_private` ନିୟମ **1**

**1**:

GeoIP ରେ `private` ନାମକ ଦେଶ କେବେ ନଥିଲା। ପ୍ରକୃତରେ ଏହା V2Ray ଭିତରେ କାର୍ଯ୍ୟକାରୀ ହେଉଥିଲା। GeoIP ଅପ୍ରଚଳିତ ହୋଇଥିବାରୁ ଆମେ ଏହି ନିୟମକୁ ସ୍ୱତନ୍ତ୍ର କରିଛୁ। [ମାଇଗ୍ରେସନ୍](/migration/#geoip-କୁ-ନିୟମ-ସେଟ୍କୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-geoip-to-rule-sets) ଦେଖନ୍ତୁ।

#### 1.8.0-alpha.1

* କ୍ୟାଶ୍ ଫାଇଲ୍‌କୁ Clash API ରୁ ସ୍ୱତନ୍ତ୍ର ବିକଳ୍ପକୁ ସ୍ଥାନାନ୍ତର କରାଯାଇଛି **1**
* [ନିୟମ ସେଟ୍](/configuration/rule-set/) ଆରମ୍ଭ କରାଯାଇଛି **2**
* `sing-box geoip`, `sing-box geosite` ଓ `sing-box rule-set` କମାଣ୍ଡ ଯୋଗ କରାଯାଇଛି **3**
* ଲଜିକାଲ୍ ନିୟମ ଭିତରେ ଅନ୍ୟ ଲଜିକାଲ୍ ନିୟମ ରଖିବାକୁ ଅନୁମତି ଦିଆଯାଇଛି **4**

**1**:

[କ୍ୟାଶ୍ ଫାଇଲ୍](/configuration/experimental/cache-file/) ଓ [ମାଇଗ୍ରେସନ୍](/migration/#clash-api-ରୁ-କ୍ୟାଶ୍-ଫାଇଲ୍କୁ-ସ୍ୱାଧୀନ-ବିକଳ୍ପକୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-cache-file-from-clash-api-to-independent-options) ଦେଖନ୍ତୁ।

**2**:

ନିୟମ ସେଟ୍ ହେଉଛି ନିୟମର ସ୍ୱତନ୍ତ୍ର ସଂଗ୍ରହ। କାର୍ଯ୍ୟଦକ୍ଷତା ବଢ଼ାଇବା ପାଇଁ ଏହାକୁ ବାଇନାରୀରେ କମ୍ପାଇଲ୍ କରିହୁଏ। ପୁରୁଣା GeoIP ଓ Geosite ସମ୍ବଳ ତୁଳନାରେ ଏଥିରେ ଅଧିକ ପ୍ରକାର ନିୟମ ରହିପାରେ, ଶୀଘ୍ର ଲୋଡ୍ ହୁଏ, କମ୍ ମେମୋରି ବ୍ୟବହାର କରେ ଓ ସ୍ୱୟଂଚାଳିତ ଭାବରେ ଅପ୍‌ଡେଟ୍ ହୁଏ।

[ରୁଟ୍#rule_set](/configuration/route/#rule_set), [ରୁଟ୍ ନିୟମ](/configuration/route/rule/), [DNS ନିୟମ](/configuration/dns/rule/), [ନିୟମ ସେଟ୍](/configuration/rule-set/), [ଉତ୍ସ ଫର୍ମାଟ୍](/configuration/rule-set/source-format/) ଓ [ହେଡଲେସ୍ ନିୟମ](/configuration/rule-set/headless-rule/) ଦେଖନ୍ତୁ।

GEO ସମ୍ବଳ ମାଇଗ୍ରେସନ୍ ପାଇଁ [GeoIP କୁ ନିୟମ ସେଟ୍‌କୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#geoip-କୁ-ନିୟମ-ସେଟ୍କୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-geoip-to-rule-sets) ଓ [Geosite କୁ ନିୟମ ସେଟ୍‌କୁ ମାଇଗ୍ରେଟ୍ କରନ୍ତୁ](/migration/#geosite-କୁ-ନିୟମ-ସେଟ୍କୁ-ମାଇଗ୍ରେଟ୍-କରନ୍ତୁ-migrate-geosite-to-rule-sets) ଦେଖନ୍ତୁ।

**3**:

ନୂଆ କମାଣ୍ଡ GeoIP, Geosite ଓ ନିୟମ ସେଟ୍ ସମ୍ବଳ ପରିଚାଳନା କରନ୍ତି ଏବଂ GEO ସମ୍ବଳକୁ ନିୟମ ସେଟ୍‌କୁ ମାଇଗ୍ରେଟ୍ କରିବାରେ ଆପଣଙ୍କୁ ସାହାଯ୍ୟ କରନ୍ତି।

**4**:

ରୁଟ୍ ନିୟମ, DNS ନିୟମ ଓ ନୂଆ ହେଡଲେସ୍ ନିୟମରେ ଏବେ ଲଜିକାଲ୍ ନିୟମ ଭିତରେ ଅନ୍ୟ ଲଜିକାଲ୍ ନିୟମ ରଖିହୁଏ।

### 1.7.0

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

1.6 ପରଠାରୁ ଗୁରୁତ୍ୱପୂର୍ଣ୍ଣ ପରିବର୍ତ୍ତନଗୁଡ଼ିକ:

* TUN ଇନବାଉଣ୍ଡରେ [ରୁଟ୍ ବାଦ ଦେବା ସୁବିଧା](/configuration/inbound/tun/) ଯୋଗ କରାଯାଇଛି
* `udp_disable_domain_unmapping` [ଇନବାଉଣ୍ଡ ଲିସେନ୍ ବିକଳ୍ପ](/configuration/shared/listen/) ଯୋଗ କରାଯାଇଛି **1**
* [HTTPUpgrade V2Ray ଟ୍ରାନ୍ସପୋର୍ଟ୍](/configuration/shared/v2ray-transport/#httpupgrade) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* ମଲ୍ଟିପ୍ଲେକ୍ସିଂ ଓ UoT ସର୍ଭରକୁ ଇନବାଉଣ୍ଡକୁ ସ୍ଥାନାନ୍ତର କରାଯାଇଛି **3**
* ମଲ୍ଟିପ୍ଲେକ୍ସିଂରେ TCP Brutal ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **4**
* `wifi_ssid` ଓ `wifi_bssid` ରୁଟ୍ ଓ DNS ନିୟମ ଯୋଗ କରାଯାଇଛି **5**
* quic-go ର ସଂସ୍କରଣ v0.40.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* gVisor ର ସଂସ୍କରଣ 20231113.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

**1**:

ସକ୍ରିୟ ଥିଲେ ଡୋମେନ୍‌କୁ ପଠାଯାଇଥିବା UDP ପ୍ରକ୍ସି ଅନୁରୋଧର ଉତ୍ତରରେ ମ୍ୟାପ୍ ହୋଇଥିବା ଡୋମେନ୍ ବଦଳରେ ମୂଳ ପ୍ୟାକେଟ୍ ଠିକଣା ପଠାଯିବ।

ଡୋମେନ୍ ଠିକଣା ଥିବା UDP ପ୍ୟାକେଟ୍ ଗ୍ରହଣ କରିପାରୁନଥିବା Surge ଭଳି କ୍ଲାଏଣ୍ଟ ସହ ସୁସଙ୍ଗତତା ପାଇଁ ଏହି ବିକଳ୍ପ ବ୍ୟବହାର କରାଯାଏ।

**2**:

V2Ray 5.10.0 ରେ ଆରମ୍ଭ କରାଯାଇଛି।

ନୂଆ HTTPUpgrade ଟ୍ରାନ୍ସପୋର୍ଟ୍‌ର କାର୍ଯ୍ୟଦକ୍ଷତା WebSocket ଠାରୁ ଭଲ ଓ ଏହା CDN ର ଦୁରୁପଯୋଗ ପାଇଁ ଅଧିକ ଉପଯୁକ୍ତ।

**3**:

1.7.0 ଠାରୁ ମଲ୍ଟିପ୍ଲେକ୍ସିଂ ସମର୍ଥନ ଆଉ ଡିଫଲ୍ଟ ଭାବରେ ସକ୍ରିୟ ନୁହେଁ। ଏହାକୁ ଇନବାଉଣ୍ଡ ବିକଳ୍ପରେ ସ୍ପଷ୍ଟ ଭାବରେ ସକ୍ରିୟ କରିବାକୁ ହେବ।

**4**

TCP ରେ Hysteria Brutal କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ ଆଲଗୋରିଦମ୍। Linux ସର୍ଭରରେ କର୍ଣ୍ଣେଲ୍ ମଡ୍ୟୁଲ୍ ଇନଷ୍ଟଲ୍ କରିବାକୁ ହେବ। ଅଧିକ ସୂଚନା ପାଇଁ [TCP Brutal](/configuration/shared/tcp-brutal/) ଦେଖନ୍ତୁ।

**5**:

କେବଳ Android ଓ Apple ପ୍ଲାଟଫର୍ମର ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟରେ ସମର୍ଥିତ।

#### 1.7.0-rc.3

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.6.7

* macOS: ସ୍ୱତନ୍ତ୍ର ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟରେ SystemExtension ଅନଇନଷ୍ଟଲ୍ କରିବାକୁ ବଟନ୍ ଯୋଗ କରାଯାଇଛି
* TUIC/Hysteria2 ଇନବାଉଣ୍ଡରେ UDP ବ୍ୟବହାରକାରୀ ପ୍ରସଙ୍ଗ ନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.7.0-rc.2

* TUIC/Hysteria2 ଇନବାଉଣ୍ଡରେ UDP ବ୍ୟବହାରକାରୀ ପ୍ରସଙ୍ଗ ନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* macOS: ସ୍ୱତନ୍ତ୍ର ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟରେ SystemExtension ଅନଇନଷ୍ଟଲ୍ କରିବାକୁ ବଟନ୍ ଯୋଗ କରାଯାଇଛି

#### 1.6.6

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.7.0-rc.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.7.0-beta.5

* gVisor ର ସଂସ୍କରଣ 20231113.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.7.0-beta.4

* `wifi_ssid` ଓ `wifi_bssid` ରୁଟ୍ ଓ DNS ନିୟମ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

କେବଳ Android ଓ Apple ପ୍ଲାଟଫର୍ମର ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟରେ ସମର୍ଥିତ।

#### 1.7.0-beta.3

* ଶୂନ୍ୟ TTL ଭୁଲ୍‌ରେ ରିସେଟ୍ ହେଉଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.6.5

* TUIC ଇନବାଉଣ୍ଡ ପ୍ରାମାଣୀକରଣ ବିଫଳ ହେଲେ କ୍ରାଶ୍ ହେବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.7.0-beta.2

* TUIC ଇନବାଉଣ୍ଡ ପ୍ରାମାଣୀକରଣ ବିଫଳ ହେଲେ କ୍ରାଶ୍ ହେବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* quic-go ର ସଂସ୍କରଣ v0.40.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.6.4

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.7.0-beta.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.6.3

* iOS/Android: ପ୍ରୋଫାଇଲ୍ ସ୍ୱୟଂଚାଳିତ ଅପ୍‌ଡେଟ୍ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.7.0-alpha.11

* iOS/Android: ପ୍ରୋଫାଇଲ୍ ସ୍ୱୟଂଚାଳିତ ଅପ୍‌ଡେଟ୍ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.7.0-alpha.10

* TLS ସହ tcp-brutal କାମ କରୁନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* କିଛି ପରିସ୍ଥିତିରେ Android କ୍ଲାଏଣ୍ଟ ବନ୍ଦ ହେଉନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.6.2

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.6.1

* ଆମର [Android କ୍ଲାଏଣ୍ଟ](/clients/android/) ଏବେ Google Play Store ରେ ଉପଲବ୍ଧ ▶️
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.7.0-alpha.6

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.7.0-alpha.4

* ମଲ୍ଟିପ୍ଲେକ୍ସିଂ ଓ UoT ସର୍ଭରକୁ ଇନବାଉଣ୍ଡକୁ ସ୍ଥାନାନ୍ତର କରାଯାଇଛି **1**
* ମଲ୍ଟିପ୍ଲେକ୍ସିଂରେ TCP Brutal ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**

**1**:

1.7.0 ଠାରୁ ମଲ୍ଟିପ୍ଲେକ୍ସିଂ ସମର୍ଥନ ଆଉ ଡିଫଲ୍ଟ ଭାବରେ ସକ୍ରିୟ ନୁହେଁ। ଏହାକୁ ଇନବାଉଣ୍ଡ ବିକଳ୍ପରେ ସ୍ପଷ୍ଟ ଭାବରେ ସକ୍ରିୟ କରିବାକୁ ହେବ।

**2**

TCP ରେ Hysteria Brutal କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ ଆଲଗୋରିଦମ୍। Linux ସର୍ଭରରେ କର୍ଣ୍ଣେଲ୍ ମଡ୍ୟୁଲ୍ ଇନଷ୍ଟଲ୍ କରିବାକୁ ହେବ। ଅଧିକ ସୂଚନା ପାଇଁ [TCP Brutal](/configuration/shared/tcp-brutal/) ଦେଖନ୍ତୁ।

#### 1.7.0-alpha.3

* [HTTPUpgrade V2Ray ଟ୍ରାନ୍ସପୋର୍ଟ୍](/configuration/shared/v2ray-transport/#httpupgrade) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

V2Ray 5.10.0 ରେ ଆରମ୍ଭ କରାଯାଇଛି।

ନୂଆ HTTPUpgrade ଟ୍ରାନ୍ସପୋର୍ଟ୍‌ର କାର୍ଯ୍ୟଦକ୍ଷତା WebSocket ଠାରୁ ଭଲ ଓ ଏହା CDN ର ଦୁରୁପଯୋଗ ପାଇଁ ଅଧିକ ଉପଯୁକ୍ତ।

### 1.6.0

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

1.5 ପରଠାରୁ ଗୁରୁତ୍ୱପୂର୍ଣ୍ଣ ପରିବର୍ତ୍ତନଗୁଡ଼ିକ:

* ଆମର [Apple tvOS କ୍ଲାଏଣ୍ଟ](/clients/apple/) ଏବେ App Store ରେ ଉପଲବ୍ଧ 🍎
* TUIC ଓ Hysteria2 ପାଇଁ BBR କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**
* Hysteria2 ପାଇଁ brutal କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* Hysteria2 ରେ `brutal_debug` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* ପୁରୁଣା Hysteria ପ୍ରୋଟୋକଲ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **2**
* TLS ସ୍ୱ-ସ୍ୱାକ୍ଷରିତ କୀ ଯୋଡ଼ି ତିଆରି କରିବାକୁ କମାଣ୍ଡ ଯୋଗ କରାଯାଇଛି
* ପୂର୍ବ ନିଷ୍ପତ୍ତି ଅନୁସାରେ [ଅପ୍ରଚଳିତ ସୁବିଧାଗୁଡ଼ିକ](/deprecated/) ହଟାଯାଇଛି

**1**:

ବିଦ୍ୟମାନ Golang BBR କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ କାର୍ଯ୍ୟାନ୍ୱୟନଗୁଡ଼ିକ ମଧ୍ୟରୁ କୌଣସିଟିର ସମୀକ୍ଷା ବା ୟୁନିଟ୍ ପରୀକ୍ଷା ହୋଇନାହିଁ। ଏହି ଅପ୍‌ଡେଟ୍ ପୁରୁଣା କାର୍ଯ୍ୟାନ୍ୱୟନର ମଲ୍ଟି-ସେଣ୍ଡ୍ ତ୍ରୁଟି ସୁଧାରିବାକୁ ଉଦ୍ଦିଷ୍ଟ। ଏଥିରେ ନୂଆ ସମସ୍ୟା ଦେଖାଦେଇପାରେ।

**2**

ମୂଳ ଲେଖକଙ୍କ ସହ ଆଲୋଚନା ଅନୁସାରେ ପୁରୁଣା ପ୍ରୋଟୋକଲ୍ (Hysteria 1) ର brutal CC ଓ QUIC ପ୍ରୋଟୋକଲ୍ ପାରାମିଟର୍ Hysteria 2 ସହ ସମାନ କରିବାକୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.7.0-alpha.2

* 1.7.0-alpha.1 ରେ ଦେଖାଦେଇଥିବା ତ୍ରୁଟି ସୁଧରାଯାଇଛି

#### 1.7.0-alpha.1

* TUN ଇନବାଉଣ୍ଡରେ [ରୁଟ୍ ବାଦ ଦେବା ସୁବିଧା](/configuration/inbound/tun/) ଯୋଗ କରାଯାଇଛି
* `udp_disable_domain_unmapping` [ଇନବାଉଣ୍ଡ ଲିସେନ୍ ବିକଳ୍ପ](/configuration/shared/listen/) ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ସକ୍ରିୟ ଥିଲେ ଡୋମେନ୍‌କୁ ପଠାଯାଇଥିବା UDP ପ୍ରକ୍ସି ଅନୁରୋଧର ଉତ୍ତରରେ ମ୍ୟାପ୍ ହୋଇଥିବା ଡୋମେନ୍ ବଦଳରେ ମୂଳ ପ୍ୟାକେଟ୍ ଠିକଣା ପଠାଯିବ।

ଡୋମେନ୍ ଠିକଣା ଥିବା UDP ପ୍ୟାକେଟ୍ ଗ୍ରହଣ କରିପାରୁନଥିବା Surge ଭଳି କ୍ଲାଏଣ୍ଟ ସହ ସୁସଙ୍ଗତତା ପାଇଁ ଏହି ବିକଳ୍ପ ବ୍ୟବହାର କରାଯାଏ।

#### 1.5.5

* Linux ରେ IPv6 `auto_route` ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି **1**
* ପୁରୁଣା Windows ଓ macOS ସିଷ୍ଟମ୍ ପାଇଁ ପୁରୁଣା ସଂସ୍କରଣ ସହ ସୁସଙ୍ଗତ ବିଲ୍ଡ ଯୋଗ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

`auto_route` ସକ୍ରିୟ ଓ `strict_route` ନିଷ୍କ୍ରିୟ ଥିଲେ ଏବେ ବାହ୍ୟ IPv6 ଠିକଣାରୁ ଡିଭାଇସ୍‌ରେ ପହଞ୍ଚିହୁଏ।

**2**:

Go 1.20 ଦ୍ୱାରା ବିଲ୍ଡ କରାଯାଇଛି। ଏହା Windows 7, 8, Server 2008, Server 2012 ଏବଂ macOS 10.13 High Sierra, 10.14 Mojave ରେ ଚାଲୁଥିବା Go ର ଶେଷ ସଂସ୍କରଣ।

#### 1.6.0-rc.4

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.6.0-rc.1

* ପୁରୁଣା Windows ଓ macOS ସିଷ୍ଟମ୍ ପାଇଁ ପୁରୁଣା ସଂସ୍କରଣ ସହ ସୁସଙ୍ଗତ ବିଲ୍ଡ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

Go 1.20 ଦ୍ୱାରା ବିଲ୍ଡ କରାଯାଇଛି। ଏହା Windows 7, 8, Server 2008, Server 2012 ଏବଂ macOS 10.13 High Sierra, 10.14 Mojave ରେ ଚାଲୁଥିବା Go ର ଶେଷ ସଂସ୍କରଣ।

#### 1.6.0-beta.4

* Linux ରେ IPv6 `auto_route` ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

`auto_route` ସକ୍ରିୟ ଓ `strict_route` ନିଷ୍କ୍ରିୟ ଥିଲେ ଏବେ ବାହ୍ୟ IPv6 ଠିକଣାରୁ ଡିଭାଇସ୍‌ରେ ପହଞ୍ଚିହୁଏ।

#### 1.5.4

* arm32 ଡିଭାଇସ୍‌ରେ Clash କ୍ୟାଶ୍ କ୍ରାଶ୍ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.6.0-beta.3

* ପୁରୁଣା Hysteria ପ୍ରୋଟୋକଲ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**

ମୂଳ ଲେଖକଙ୍କ ସହ ଆଲୋଚନା ଅନୁସାରେ ପୁରୁଣା ପ୍ରୋଟୋକଲ୍ (Hysteria 1) ର brutal CC ଓ QUIC ପ୍ରୋଟୋକଲ୍ ପାରାମିଟର୍ Hysteria 2 ସହ ସମାନ କରିବାକୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.6.0-beta.2

* TLS ସ୍ୱ-ସ୍ୱାକ୍ଷରିତ କୀ ଯୋଡ଼ି ତିଆରି କରିବାକୁ କମାଣ୍ଡ ଯୋଗ କରାଯାଇଛି
* Hysteria2 ପାଇଁ brutal କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* arm32 ଡିଭାଇସ୍‌ରେ Clash କ୍ୟାଶ୍ କ୍ରାଶ୍ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* golang.org/x/net ର ସଂସ୍କରଣ v0.17.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.6.0-beta.3

* ପୁରୁଣା Hysteria ପ୍ରୋଟୋକଲ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**

ମୂଳ ଲେଖକଙ୍କ ସହ ଆଲୋଚନା ଅନୁସାରେ ପୁରୁଣା ପ୍ରୋଟୋକଲ୍ (Hysteria 1) ର brutal CC ଓ QUIC ପ୍ରୋଟୋକଲ୍ ପାରାମିଟର୍ Hysteria 2 ସହ ସମାନ କରିବାକୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.6.0-beta.2

* TLS ସ୍ୱ-ସ୍ୱାକ୍ଷରିତ କୀ ଯୋଡ଼ି ତିଆରି କରିବାକୁ କମାଣ୍ଡ ଯୋଗ କରାଯାଇଛି
* Hysteria2 ପାଇଁ brutal କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* arm32 ଡିଭାଇସ୍‌ରେ Clash କ୍ୟାଶ୍ କ୍ରାଶ୍ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* golang.org/x/net ର ସଂସ୍କରଣ v0.17.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.5.3

* Android 14 ସହ ସୁସଙ୍ଗତତା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.6.0-beta.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.6.0-alpha.5

* Android 14 ସହ ସୁସଙ୍ଗତତା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* TUIC ଓ Hysteria2 ପାଇଁ BBR କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ବିଦ୍ୟମାନ Golang BBR କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ କାର୍ଯ୍ୟାନ୍ୱୟନଗୁଡ଼ିକ ମଧ୍ୟରୁ କୌଣସିଟିର ସମୀକ୍ଷା ବା ୟୁନିଟ୍ ପରୀକ୍ଷା ହୋଇନାହିଁ। ଏହି ଅପ୍‌ଡେଟ୍ 1.6.0-alpha.1 ରେ ଆସିଥିବା ନୂଆ କାର୍ଯ୍ୟାନ୍ୱୟନର ମେମୋରି ଲିକ୍ ତ୍ରୁଟି ସୁଧାରିବାକୁ ଉଦ୍ଦିଷ୍ଟ। ଏଥିରେ ନୂଆ ସମସ୍ୟା ଦେଖାଦେଇପାରେ।

#### 1.6.0-alpha.4

* Hysteria2 ରେ `brutal_debug` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.5.2

* ଆମର [Apple tvOS କ୍ଲାଏଣ୍ଟ](/clients/apple/) ଏବେ App Store ରେ ଉପଲବ୍ଧ 🍎
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.6.0-alpha.3

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.6.0-alpha.2

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.5.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.6.0-alpha.1

* TUIC ଓ Hysteria2 ପାଇଁ BBR କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**
* quic-go ର ସଂସ୍କରଣ v0.39.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* gVisor ର ସଂସ୍କରଣ 20230814.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ପୂର୍ବ ନିଷ୍ପତ୍ତି ଅନୁସାରେ [ଅପ୍ରଚଳିତ ସୁବିଧାଗୁଡ଼ିକ](/deprecated/) ହଟାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ବିଦ୍ୟମାନ Golang BBR କନଜେସନ୍ ନିୟନ୍ତ୍ରଣ କାର୍ଯ୍ୟାନ୍ୱୟନଗୁଡ଼ିକ ମଧ୍ୟରୁ କୌଣସିଟିର ସମୀକ୍ଷା ବା ୟୁନିଟ୍ ପରୀକ୍ଷା ହୋଇନାହିଁ। ଏହି ଅପ୍‌ଡେଟ୍ ପୁରୁଣା କାର୍ଯ୍ୟାନ୍ୱୟନର ମଲ୍ଟି-ସେଣ୍ଡ୍ ତ୍ରୁଟି ସୁଧାରିବାକୁ ଉଦ୍ଦିଷ୍ଟ। ଏଥିରେ ନୂଆ ସମସ୍ୟା ଦେଖାଦେଇପାରେ।

### 1.5.0

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

1.4 ପରଠାରୁ ଗୁରୁତ୍ୱପୂର୍ଣ୍ଣ ପରିବର୍ତ୍ତନଗୁଡ଼ିକ:

* TLS [ECH ସର୍ଭର](/configuration/shared/tls/) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* TLS ECH କ୍ଲାଏଣ୍ଟ କନଫିଗରେସନ୍ ଉନ୍ନତ କରାଯାଇଛି
* TLS ECH କୀ ଯୋଡ଼ି ଜେନେରେଟର୍ ଯୋଗ କରାଯାଇଛି **1**
* QUIC ଆଧାରିତ ପ୍ରୋଟୋକଲ୍‌ରେ TLS ECH ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* HTTP ଇନବାଉଣ୍ଡର `set_system_proxy` ବିକଳ୍ପରେ KDE ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* Hysteria2 ପ୍ରୋଟୋକଲ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **3**
* `Selector` ଓ `URLTest` ଆଉଟବାଉଣ୍ଡରେ `interrupt_exist_connections` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **4**
* ACME TLS ସାର୍ଟିଫିକେଟ୍ ଜାରିକାରୀଙ୍କ ପାଇଁ DNS01 ଚ୍ୟାଲେଞ୍ଜ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **5**
* `merge` କମାଣ୍ଡ ଯୋଗ କରାଯାଇଛି **6**
* [ଅପ୍ରଚଳିତ ବୈଶିଷ୍ଟ୍ୟ ତାଲିକା](/deprecated/) ଚିହ୍ନିତ କରାଯାଇଛି

**1**:

କମାଣ୍ଡ: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`, `Hysteria[/2]`, `TUIC` ଓ `V2ray QUIC transport` ସମେତ ସମସ୍ତ ଇନବାଉଣ୍ଡ ଓ ଆଉଟବାଉଣ୍ଡ ସମର୍ଥିତ।

**3**:

[Hysteria2 ଇନବାଉଣ୍ଡ](/configuration/inbound/hysteria2/) ଓ [Hysteria2 ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/hysteria2/) ଦେଖନ୍ତୁ

ପ୍ରୋଟୋକଲ୍ ବିବରଣୀ ପାଇଁ [https://v2.hysteria.network](https://v2.hysteria.network) ଦେଖନ୍ତୁ

**4**:

ଚୟନ କରାଯାଇଥିବା ଆଉଟବାଉଣ୍ଡ ବଦଳିଲେ ବିଦ୍ୟମାନ ସଂଯୋଗ ବିଚ୍ଛିନ୍ନ କରନ୍ତୁ।

ଏହି ସେଟିଂ କେବଳ ଇନବାଉଣ୍ଡ ସଂଯୋଗ ଉପରେ ପ୍ରଭାବ ପକାଏ। ଆଭ୍ୟନ୍ତରୀଣ ସଂଯୋଗ ସବୁବେଳେ ବିଚ୍ଛିନ୍ନ ହେବ।

**5**:

କେବଳ `Alibaba Cloud DNS` ଓ `Cloudflare` ସମର୍ଥିତ। [ACME ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/tls#acme-ଫିଲ୍ଡଗୁଡ଼ିକ) ଓ [DNS01 ଚ୍ୟାଲେଞ୍ଜ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/dns01_challenge/) ଦେଖନ୍ତୁ।

**6**:

ଏହି କମାଣ୍ଡ କନଫିଗରେସନ୍ ଫାଇଲ୍‌ରେ ଥିବା ପାଥ୍ ସମ୍ବଳ ମଧ୍ୟ ପାର୍ସ କରେ ଓ ସେଗୁଡ଼ିକ ବଦଳରେ ସିଧାସଳଖ କନଫିଗରେସନ୍ ଭିତରେ TLS ସାର୍ଟିଫିକେଟ୍ କିମ୍ବା SSH ବ୍ୟକ୍ତିଗତ କୀ ଭଳି ତଥ୍ୟ ରଖେ।

#### 1.5.0-rc.6

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.4.6

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.5.0-rc.5

* SOCKS5 ଇନବାଉଣ୍ଡରେ ଭୁଲ୍ ପ୍ରାମାଣୀକରଣ ଜନିତ ସୁରକ୍ଷା ଦୁର୍ବଳତା ସୁଧରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**ସୁରକ୍ଷା ପରାମର୍ଶ**

ଏହି ଅପ୍‌ଡେଟ୍‌ରେ sing-box SOCKS ଇନବାଉଣ୍ଡରେ ଭୁଲ୍ ପ୍ରାମାଣୀକରଣ ଜନିତ ସୁରକ୍ଷା ଦୁର୍ବଳତା ସୁଧରାଯାଇଛି। ଏହି ଦୁର୍ବଳତା ଯୋଗୁଁ ଆକ୍ରମଣକାରୀ ସ୍ୱତନ୍ତ୍ର ଅନୁରୋଧ ତିଆରି କରି ବ୍ୟବହାରକାରୀ ପ୍ରାମାଣୀକରଣ ଏଡ଼ାଇପାରେ। ଅସୁରକ୍ଷିତ ପରିବେଶରେ ବ୍ୟବହାରକାରୀ ପ୍ରାମାଣୀକରଣ ସହ SOCKS ସର୍ଭର ଖୋଲା ରଖିଥିବା ସମସ୍ତଙ୍କୁ ତୁରନ୍ତ ଅପ୍‌ଡେଟ୍ କରିବାକୁ ପରାମର୍ଶ ଦିଆଯାଉଛି।

#### 1.4.5

* SOCKS5 ଇନବାଉଣ୍ଡରେ ଭୁଲ୍ ପ୍ରାମାଣୀକରଣ ଜନିତ ସୁରକ୍ଷା ଦୁର୍ବଳତା ସୁଧରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**ସୁରକ୍ଷା ପରାମର୍ଶ**

ଏହି ଅପ୍‌ଡେଟ୍‌ରେ sing-box SOCKS ଇନବାଉଣ୍ଡରେ ଭୁଲ୍ ପ୍ରାମାଣୀକରଣ ଜନିତ ସୁରକ୍ଷା ଦୁର୍ବଳତା ସୁଧରାଯାଇଛି। ଏହି ଦୁର୍ବଳତା ଯୋଗୁଁ ଆକ୍ରମଣକାରୀ ସ୍ୱତନ୍ତ୍ର ଅନୁରୋଧ ତିଆରି କରି ବ୍ୟବହାରକାରୀ ପ୍ରାମାଣୀକରଣ ଏଡ଼ାଇପାରେ। ଅସୁରକ୍ଷିତ ପରିବେଶରେ ବ୍ୟବହାରକାରୀ ପ୍ରାମାଣୀକରଣ ସହ SOCKS ସର୍ଭର ଖୋଲା ରଖିଥିବା ସମସ୍ତଙ୍କୁ ତୁରନ୍ତ ଅପ୍‌ଡେଟ୍ କରିବାକୁ ପରାମର୍ଶ ଦିଆଯାଉଛି।

#### 1.5.0-rc.3

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.5.0-beta.12

* `merge` କମାଣ୍ଡ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଏହି କମାଣ୍ଡ କନଫିଗରେସନ୍ ଫାଇଲ୍‌ରେ ଥିବା ପାଥ୍ ସମ୍ବଳ ମଧ୍ୟ ପାର୍ସ କରେ ଓ ସେଗୁଡ଼ିକ ବଦଳରେ ସିଧାସଳଖ କନଫିଗରେସନ୍ ଭିତରେ TLS ସାର୍ଟିଫିକେଟ୍ କିମ୍ବା SSH ବ୍ୟକ୍ତିଗତ କୀ ଭଳି ତଥ୍ୟ ରଖେ।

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

* ACME TLS ସାର୍ଟିଫିକେଟ୍ ଜାରିକାରୀଙ୍କ ପାଇଁ DNS01 ଚ୍ୟାଲେଞ୍ଜ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

କେବଳ `Alibaba Cloud DNS` ଓ `Cloudflare` ସମର୍ଥିତ। [ACME ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/tls#acme-ଫିଲ୍ଡଗୁଡ଼ିକ) ଓ [DNS01 ଚ୍ୟାଲେଞ୍ଜ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/dns01_challenge/) ଦେଖନ୍ତୁ।

#### 1.5.0-beta.10

* `Selector` ଓ `URLTest` ଆଉଟବାଉଣ୍ଡରେ `interrupt_exist_connections` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଚୟନ କରାଯାଇଥିବା ଆଉଟବାଉଣ୍ଡ ବଦଳିଲେ ବିଦ୍ୟମାନ ସଂଯୋଗ ବିଚ୍ଛିନ୍ନ କରନ୍ତୁ।

ଏହି ସେଟିଂ କେବଳ ଇନବାଉଣ୍ଡ ସଂଯୋଗ ଉପରେ ପ୍ରଭାବ ପକାଏ। ଆଭ୍ୟନ୍ତରୀଣ ସଂଯୋଗ ସବୁବେଳେ ବିଚ୍ଛିନ୍ନ ହେବ।

#### 1.4.3

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.5.0-beta.8

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.4.2

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.5.0-beta.6

* ଅଫିସିଆଲ୍ Hysteria2 ସର୍ଭର ଓ କ୍ଲାଏଣ୍ଟ ସହ ସୁସଙ୍ଗତତା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି
* [ଅପ୍ରଚଳିତ ବୈଶିଷ୍ଟ୍ୟ ତାଲିକା](/deprecated/) ଚିହ୍ନିତ କରାଯାଇଛି

#### 1.5.0-beta.3

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି
* Hysteria2 ଡକ୍ୟୁମେଣ୍ଟେସନ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**

**1**:

`fastOpen=false` କିମ୍ବା UDP MTU >= 1200 ବ୍ୟବହାର କଲେ ଅଫିସିଆଲ୍ Hysteria2 ସର୍ଭର ଓ କ୍ଲାଏଣ୍ଟ ସହ ସୁସଙ୍ଗତତା ସମସ୍ୟା ହେଉଥିବା ବିଷୟରେ ଟିପ୍ପଣୀ ଯୋଗ କରାଯାଇଛି।

#### 1.5.0-beta.2

* Hysteria2 ପ୍ରୋଟୋକଲ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

[Hysteria2 ଇନବାଉଣ୍ଡ](/configuration/inbound/hysteria2/) ଓ [Hysteria2 ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/hysteria2/) ଦେଖନ୍ତୁ

ପ୍ରୋଟୋକଲ୍ ବିବରଣୀ ପାଇଁ [https://v2.hysteria.network](https://v2.hysteria.network) ଦେଖନ୍ତୁ

#### 1.5.0-beta.1

* TLS [ECH ସର୍ଭର](/configuration/shared/tls/) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* TLS ECH କ୍ଲାଏଣ୍ଟ କନଫିଗରେସନ୍ ଉନ୍ନତ କରାଯାଇଛି
* TLS ECH କୀ ଯୋଡ଼ି ଜେନେରେଟର୍ ଯୋଗ କରାଯାଇଛି **1**
* QUIC ଆଧାରିତ ପ୍ରୋଟୋକଲ୍‌ରେ TLS ECH ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* HTTP ଇନବାଉଣ୍ଡର `set_system_proxy` ବିକଳ୍ପରେ KDE ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି

**1**:

କମାଣ୍ଡ: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

`Naiveproxy`, `Hysteria`, `TUIC` ଓ `V2ray QUIC transport` ସମେତ ସମସ୍ତ ଇନବାଉଣ୍ଡ ଓ ଆଉଟବାଉଣ୍ଡ ସମର୍ଥିତ।

#### 1.4.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

### 1.4.0

* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

1.3 ପରଠାରୁ ଗୁରୁତ୍ୱପୂର୍ଣ୍ଣ ପରିବର୍ତ୍ତନଗୁଡ଼ିକ:

* TUIC ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* TUIC କ୍ଲାଏଣ୍ଟରେ `udp_over_stream` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **2**
* MultiPath TCP ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **3**
* tun ଇନବାଉଣ୍ଡରେ `include_interface` ଓ `exclude_interface` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* ନେଟୱର୍କ ନଥିଲେ କିମ୍ବା ଡିଭାଇସ୍ ନିଷ୍କ୍ରିୟ ଥିଲେ ବାରମ୍ବାର ଚାଲୁଥିବା କାମ ସାମୟିକ ଭାବେ ବନ୍ଦ ରହେ
* Android ଓ Apple ପ୍ଲାଟଫର୍ମ କ୍ଲାଏଣ୍ଟ ଉନ୍ନତ କରାଯାଇଛି

*1*:

[TUIC ଇନବାଉଣ୍ଡ](/configuration/inbound/tuic/) ଓ [TUIC ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/tuic/) ଦେଖନ୍ତୁ

**2**:

ଏହା [TCP ଉପରେ UDP ପ୍ରୋଟୋକଲ୍](/configuration/shared/udp-over-tcp/) ର TUIC ରୂପାନ୍ତର। TUIC ରେ ନଥିବା QUIC ଷ୍ଟ୍ରିମ୍ ଆଧାରିତ UDP ରିଲେ ମୋଡ୍ ଦେବାକୁ ଏହା ତିଆରି ହୋଇଛି। ଏହା ଏକ ଅତିରିକ୍ତ ପ୍ରୋଟୋକଲ୍ ହୋଇଥିବାରୁ ସର୍ଭର ଭାବରେ sing-box କିମ୍ବା ଏହି ପ୍ରୋଟୋକଲ୍ ସହ ସୁସଙ୍ଗତ ଅନ୍ୟ ପ୍ରୋଗ୍ରାମ୍ ବ୍ୟବହାର କରିବାକୁ ହେବ।

ଉପଯୁକ୍ତ UDP ପ୍ରକ୍ସି ବ୍ୟବସ୍ଥାରେ ଏହି ମୋଡ୍‌ର କୌଣସି ଲାଭ ନାହିଁ। ଏହା କେବଳ ଷ୍ଟ୍ରିମିଂ UDP ଟ୍ରାଫିକ୍ (ମୁଖ୍ୟତଃ QUIC ଷ୍ଟ୍ରିମ୍) ରିଲେ କରିବାକୁ ବ୍ୟବହାର କରିବା ଉଚିତ।

*3*:

sing-box କୁ Go 1.21 ସହ କମ୍ପାଇଲ୍ କରିବା ଆବଶ୍ୟକ।

#### 1.4.0-rc.3

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.4.0-rc.2

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.4.0-rc.1

* TUIC UDP ସମସ୍ୟା ସୁଧରାଯାଇଛି

#### 1.4.0-beta.6

* TUIC କ୍ଲାଏଣ୍ଟରେ `udp_over_stream` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି **1**
* tun ଇନବାଉଣ୍ଡରେ `include_interface` ଓ `exclude_interface` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ଏହା [TCP ଉପରେ UDP ପ୍ରୋଟୋକଲ୍](/configuration/shared/udp-over-tcp/) ର TUIC ରୂପାନ୍ତର। TUIC ରେ ନଥିବା QUIC ଷ୍ଟ୍ରିମ୍ ଆଧାରିତ UDP ରିଲେ ମୋଡ୍ ଦେବାକୁ ଏହା ତିଆରି ହୋଇଛି। ଏହା ଏକ ଅତିରିକ୍ତ ପ୍ରୋଟୋକଲ୍ ହୋଇଥିବାରୁ ସର୍ଭର ଭାବରେ sing-box କିମ୍ବା ଏହି ପ୍ରୋଟୋକଲ୍ ସହ ସୁସଙ୍ଗତ ଅନ୍ୟ ପ୍ରୋଗ୍ରାମ୍ ବ୍ୟବହାର କରିବାକୁ ହେବ।

ଉପଯୁକ୍ତ UDP ପ୍ରକ୍ସି ବ୍ୟବସ୍ଥାରେ ଏହି ମୋଡ୍‌ର କୌଣସି ଲାଭ ନାହିଁ। ଏହା କେବଳ ଷ୍ଟ୍ରିମିଂ UDP ଟ୍ରାଫିକ୍ (ମୁଖ୍ୟତଃ QUIC ଷ୍ଟ୍ରିମ୍) ରିଲେ କରିବାକୁ ବ୍ୟବହାର କରିବା ଉଚିତ।

#### 1.4.0-beta.5

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.4.0-beta.4

* ଗ୍ରାଫିକାଲ୍ କ୍ଲାଏଣ୍ଟ: ଗ୍ରୁପ୍ ବିସ୍ତାର ସ୍ଥିତି ସଞ୍ଚୟ କରାଯାଏ
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.4.0-beta.3

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.4.0-beta.2

* MultiPath TCP ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ଅପଷ୍ଟ୍ରିମ୍ ପରିବର୍ତ୍ତନ ଯୋଗୁଁ Go 1.18 ଓ 1.19 ରେ QUIC ପାଇଁ ସମର୍ଥନ ବନ୍ଦ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

*1*:

sing-box କୁ Go 1.21 ସହ କମ୍ପାଇଲ୍ କରିବା ଆବଶ୍ୟକ।

#### 1.4.0-beta.1

* TUIC ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ନେଟୱର୍କ ନଥିଲେ କିମ୍ବା ଡିଭାଇସ୍ ନିଷ୍କ୍ରିୟ ଥିଲେ ବାରମ୍ବାର ଚାଲୁଥିବା କାମ ସାମୟିକ ଭାବେ ବନ୍ଦ ରହେ
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

*1*:

[TUIC ଇନବାଉଣ୍ଡ](/configuration/inbound/tuic/) ଓ [TUIC ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/tuic/) ଦେଖନ୍ତୁ

#### 1.3.6

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.3.5

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି
* ଆମର [Apple tvOS](/clients/apple/) କ୍ଲାଏଣ୍ଟ ଆପ୍ଲିକେସନ୍ ଉପଲବ୍ଧ ହୋଇଛି **1**
* Android କ୍ଲାଏଣ୍ଟରେ ପ୍ରତ୍ୟେକ ଆପ୍ ପାଇଁ ପ୍ରକ୍ସି ଏବଂ ଆପ୍ ଇନଷ୍ଟଲ୍ ବା ଅପ୍‌ଡେଟ୍ ହେଲେ ଟ୍ରିଗର୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* iOS, macOS ଓ Android କ୍ଲାଏଣ୍ଟରେ ପ୍ରୋଫାଇଲ୍ ଶେୟାରିଂ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି

**1**:

tvOS 17 ର ଆବଶ୍ୟକତା ଯୋଗୁଁ ଆପ୍‌ଟିକୁ ବର୍ତ୍ତମାନ App Store ରେ ଦାଖଲ କରିହେବ ନାହିଁ। କେବଳ TestFlight ମାଧ୍ୟମରେ ଡାଉନଲୋଡ୍ କରିହେବ।

#### 1.3.4

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି
* ଆମେ ଏବେ [App Store](https://apps.apple.com/us/app/sing-box/id6451272673) ରେ ଉପଲବ୍ଧ, ସବୁବେଳେ ମାଗଣା! ଧ୍ୟାନ ଦିଅନ୍ତୁ, ଅଧିକ କଠୋର ଓ ଧୀର ସମୀକ୍ଷା ଯୋଗୁଁ Store ସଂସ୍କରଣର ରିଲିଜ୍ ବିଳମ୍ବ ହେବ।
* ଆମେ macOS କ୍ଲାଏଣ୍ଟର ସ୍ୱତନ୍ତ୍ର ସଂସ୍କରଣ ତିଆରି କରିଛୁ (ମୂଳ Application Extension App Store ବଣ୍ଟନ ଉପରେ ନିର୍ଭର କରେ)। ଆପଣ ଏହାକୁ ରିଲିଜ୍ ଫାଇଲ୍ ମଧ୍ୟରୁ SFM-version-universal.zip ଭାବରେ ଡାଉନଲୋଡ୍ କରିପାରିବେ।

#### 1.3.3

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.3.1-rc.1

* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.3.1-beta.3

* ଆମର [ନୂଆ iOS](/clients/apple/) ଓ [macOS](/clients/apple/) କ୍ଲାଏଣ୍ଟ ଆପ୍ଲିକେସନ୍ ଉପଲବ୍ଧ ହୋଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

ପୁରୁଣା TestFlight ଲିଙ୍କ୍ ଓ ଆପ୍ ଆଉ ବୈଧ ନୁହେଁ।

#### 1.3.1-beta.2

* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.3.1-beta.1

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

### 1.3.0

* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

1.2 ପରଠାରୁ ଗୁରୁତ୍ୱପୂର୍ଣ୍ଣ ପରିବର୍ତ୍ତନଗୁଡ଼ିକ:

* [FakeIP](/configuration/dns/fakeip/) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ମଲ୍ଟିପ୍ଲେକ୍ସିଂ ଉନ୍ନତ କରାଯାଇଛି **2**
* [DNS ରିଭର୍ସ ମ୍ୟାପିଂ](/configuration/dns#reverse_mapping) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* `rewrite_ttl` DNS ନିୟମ କାର୍ଯ୍ୟ ଯୋଗ କରାଯାଇଛି
* `store_fakeip` Clash API ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* [WireGuard](/configuration/outbound/wireguard#peers) ଆଉଟବାଉଣ୍ଡରେ ଏକାଧିକ ପିଅର୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ଲୁପ୍‌ବ୍ୟାକ୍ ଚିହ୍ନଟ ଯୋଗ କରାଯାଇଛି
* Clash API ରେ Clash.Meta API ସୁସଙ୍ଗତତା ଯୋଗ କରାଯାଇଛି
* ନିର୍ଦ୍ଦିଷ୍ଟ Clash `external_ui` ଡିରେକ୍ଟୋରୀ ଖାଲି ଥିଲେ ଡିଫଲ୍ଟ ଭାବରେ Yacd-meta ଡାଉନଲୋଡ୍ ହୁଏ
* HTTP ଆଉଟବାଉଣ୍ଡରେ ପାଥ୍ ଓ ହେଡର୍ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* ନେଟୱର୍କ ବଦଳିଲେ URLTest ପୁନଃଯାଞ୍ଚ ହୁଏ
* iOS ରେ `system` tun ଷ୍ଟ୍ୟାକ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* Android/iOS ରେ ନେଟୱର୍କ ମନିଟର୍ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* VLESS ଓ XUDP ପ୍ରୋଟୋକଲ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* Clash API ଭଳି ଟ୍ରାଫିକ୍ ପରିସଂଖ୍ୟାନ ବ୍ୟବସ୍ଥା ସହ splice କାମ କରିବା ବ୍ୟବସ୍ଥା ହୋଇଛି
* ନିଷ୍କ୍ରିୟ ସଂଯୋଗର ମେମୋରି ବ୍ୟବହାର ବହୁତ କମିଛି
* DNS କ୍ୟାଶିଂ ଉନ୍ନତ କରାଯାଇଛି
* DNS ରେ `independent_cache` [ବିକଳ୍ପ](/configuration/dns#independent_cache) ଯୋଗ କରାଯାଇଛି
* Shadowsocks କ୍ଲାଏଣ୍ଟ ପୁଣି କାର୍ଯ୍ୟକାରୀ କରାଯାଇଛି
* VLESS ଆଉଟବାଉଣ୍ଡରେ ମଲ୍ଟିପ୍ଲେକ୍ସିଂ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ସିଷ୍ଟମ୍ tun ଷ୍ଟ୍ୟାକ୍ କାମ କରିବାକୁ Windows ଫାୟାରୱାଲ୍ ନିୟମ ସ୍ୱୟଂଚାଳିତ ଭାବରେ ଯୋଗ କରାଯାଏ
* ShadowTLS କ୍ଲାଏଣ୍ଟରେ TLS 1.2 ସମର୍ଥନ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* Clash କ୍ୟାଶ୍ ଫାଇଲ୍‌ରେ `cache_id` [ବିକଳ୍ପ](/configuration/experimental/cache-file/#cache_id) ଯୋଗ କରାଯାଇଛି
* Android ରେ `local` DNS ଟ୍ରାନ୍ସପୋର୍ଟ୍ ସମସ୍ୟା ସୁଧରାଯାଇଛି

*1*:

ଅଧିକ ସୂଚନା ପାଇଁ [FAQ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) ଦେଖନ୍ତୁ।

*2*:

ନୂଆ `h2mux` ମଲ୍ଟିପ୍ଲେକ୍ସିଂ ପ୍ରୋଟୋକଲ୍ ଓ `padding` ମଲ୍ଟିପ୍ଲେକ୍ସିଂ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି। [ମଲ୍ଟିପ୍ଲେକ୍ସିଂ](/configuration/shared/multiplex/) ଦେଖନ୍ତୁ।

#### 1.3-rc2

* Android ରେ `local` DNS ଟ୍ରାନ୍ସପୋର୍ଟ୍ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.3-rc1

* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.3-beta14

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.3-beta13

* fakeip ଡୋମେନ୍ ରିଜଲ୍‌ଭ କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି  **1**
* L3 ରୁଟିଂ ଅପ୍ରଚଳିତ ଘୋଷଣା କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

**1**:

ସଂଯୋଗର ଗନ୍ତବ୍ୟ ଠିକଣା fakeip ରୁ ମିଳିଲେ ସର୍ଭର ପ୍ରକାର fakeip ଥିବା DNS ନିୟମଗୁଡ଼ିକ ଏଡ଼ାଇ ଦିଆଯିବ।

#### 1.3-beta12

* ସିଷ୍ଟମ୍ tun ଷ୍ଟ୍ୟାକ୍ କାମ କରିବାକୁ Windows ଫାୟାରୱାଲ୍ ନିୟମ ସ୍ୱୟଂଚାଳିତ ଭାବରେ ଯୋଗ କରାଯାଏ
* ShadowTLS କ୍ଲାଏଣ୍ଟରେ TLS 1.2 ସମର୍ଥନ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* Clash କ୍ୟାଶ୍ ଫାଇଲ୍‌ରେ `cache_id` [ବିକଳ୍ପ](/configuration/experimental/cache-file/#cache_id) ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.3-beta11

* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.3-beta10

* ସିଧା କପି ଉନ୍ନତ କରାଯାଇଛି **1**
* DNS କ୍ୟାଶିଂ ଉନ୍ନତ କରାଯାଇଛି
* DNS ରେ `independent_cache` [ବିକଳ୍ପ](/configuration/dns#independent_cache) ଯୋଗ କରାଯାଇଛି
* Shadowsocks କ୍ଲାଏଣ୍ଟ ପୁଣି କାର୍ଯ୍ୟକାରୀ କରାଯାଇଛି **2**
* VLESS ଆଉଟବାଉଣ୍ଡରେ ମଲ୍ଟିପ୍ଲେକ୍ସିଂ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* WireGuard gVisor TCP ସଂଯୋଗ ପାଇଁ TCP କିପ୍-ଆଲାଇଭ୍ ସେଟ୍ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

* Clash API ଭଳି ଟ୍ରାଫିକ୍ ପରିସଂଖ୍ୟାନ ବ୍ୟବସ୍ଥା ସହ splice କାମ କରିବା ବ୍ୟବସ୍ଥା ହୋଇଛି
* ନିଷ୍କ୍ରିୟ ସଂଯୋଗର ମେମୋରି ବ୍ୟବହାର ବହୁତ କମିଛି

**2**:

କାର୍ଯ୍ୟଦକ୍ଷତା ଉନ୍ନତ କରାଯାଇଛି ଓ ମେମୋରି ବ୍ୟବହାର କମାଯାଇଛି।

#### 1.3-beta9

* ମଲ୍ଟିପ୍ଲେକ୍ସିଂ ଉନ୍ନତ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

*1*:

ନୂଆ `h2mux` ମଲ୍ଟିପ୍ଲେକ୍ସିଂ ପ୍ରୋଟୋକଲ୍ ଓ `padding` ମଲ୍ଟିପ୍ଲେକ୍ସିଂ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି। [ମଲ୍ଟିପ୍ଲେକ୍ସିଂ](/configuration/shared/multiplex/) ଦେଖନ୍ତୁ।

#### 1.2.6

* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.3-beta8

* iOS ରେ `system` tun ଷ୍ଟ୍ୟାକ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* Android/iOS ରେ ନେଟୱର୍କ ମନିଟର୍ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* VLESS ଓ XUDP ପ୍ରୋଟୋକଲ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

*1*:

vision ଫ୍ଲୋ ସକ୍ରିୟ ଥିଲେ ଏହି ଅପ୍‌ଡେଟ୍ VLESS ର XUDP ସହ ଅସୁସଙ୍ଗତ।

#### 1.3-beta7

* HTTP ଆଉଟବାଉଣ୍ଡରେ `path` ଓ `headers` ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* Shadowsocks ପୁରୁଣା AEAD ଇନବାଉଣ୍ଡରେ ଏକାଧିକ ବ୍ୟବହାରକାରୀ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.2.4

* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.3-beta6

* WireGuard ପୁନଃସଂଯୋଗ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* ନେଟୱର୍କ ବଦଳିଲେ URLTest ପୁନଃଯାଞ୍ଚ ହୁଏ
* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.3-beta5

* Clash API ରେ Clash.Meta API ସୁସଙ୍ଗତତା ଯୋଗ କରାଯାଇଛି
* ନିର୍ଦ୍ଦିଷ୍ଟ Clash `external_ui` ଡିରେକ୍ଟୋରୀ ଖାଲି ଥିଲେ ଡିଫଲ୍ଟ ଭାବରେ Yacd-meta ଡାଉନଲୋଡ୍ ହୁଏ
* HTTP ଆଉଟବାଉଣ୍ଡରେ ପାଥ୍ ଓ ହେଡର୍ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

#### 1.3-beta4

* ତ୍ରୁଟି ସୁଧରାଯାଇଛି

#### 1.3-beta2

* ନିର୍ଦ୍ଦିଷ୍ଟ Clash `external_ui` ଡିରେକ୍ଟୋରୀ ଖାଲି ଥିଲେ clash-dashboard ଡାଉନଲୋଡ୍ ହୁଏ
* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.3-beta1

* [DNS ରିଭର୍ସ ମ୍ୟାପିଂ](/configuration/dns#reverse_mapping) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* [L3 ରୁଟିଂ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* `rewrite_ttl` DNS ନିୟମ କାର୍ଯ୍ୟ ଯୋଗ କରାଯାଇଛି
* [FakeIP](/configuration/dns/fakeip/) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* `store_fakeip` Clash API ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* [WireGuard](/configuration/outbound/wireguard#peers) ଆଉଟବାଉଣ୍ଡରେ ଏକାଧିକ ପିଅର୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ଲୁପ୍‌ବ୍ୟାକ୍ ଚିହ୍ନଟ ଯୋଗ କରାଯାଇଛି

*1*:

ବର୍ତ୍ତମାନ ଏହାକୁ [ସଂଯୋଗ ସିଧାସଳଖ WireGuard କୁ ରୁଟ୍ କରିବାକୁ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) କିମ୍ବା IP ସ୍ତରରେ ସଂଯୋଗ ଅବରୋଧ କରିବାକୁ ବ୍ୟବହାର କରିହୁଏ।

*2*:

ଅଧିକ ସୂଚନା ପାଇଁ [FAQ](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) ଦେଖନ୍ତୁ।

#### 1.2.3

* ଆମର [ନୂଆ Android କ୍ଲାଏଣ୍ଟ ଆପ୍ଲିକେସନ୍](/clients/android/) ଉପଲବ୍ଧ ହୋଇଛି
* UDP ଡୋମେନ୍ ଗନ୍ତବ୍ୟ NAT ଉନ୍ନତ କରାଯାଇଛି
* reality ପ୍ରୋଟୋକଲ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* DNS ଉତ୍ତରର TTL ଗଣନା ସୁଧରାଯାଇଛି
* V2Ray HTTP ଟ୍ରାନ୍ସପୋର୍ଟ୍ ସୁସଙ୍ଗତତା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.2.2

* DNS ନିୟମରେ `any` ଆଉଟବାଉଣ୍ଡ ଗ୍ରହଣ କରାଯାଏ **1**
* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

*1*:

ଆପଣ ଏବେ `domain` ନିୟମରେ ସମସ୍ତ ସର୍ଭର ଡୋମେନ୍ ଭରିବା ବଦଳରେ ସର୍ଭର ଠିକଣା କ୍ୱେରି ମେଳାଇବାକୁ `any` ଆଉଟବାଉଣ୍ଡ ନିୟମ ବ୍ୟବହାର କରିପାରିବେ।

#### 1.2.1

* V2Ray HTTP ଟ୍ରାନ୍ସପୋର୍ଟ୍ ଅନୁରୋଧରେ ଡିଫଲ୍ଟ ହୋଷ୍ଟ୍ ନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* macOS ରେ tun ଆରମ୍ଭ ବା ବନ୍ଦ କଲେ DNS କ୍ୟାଶ୍ ଖାଲି ହୁଏ
* systemd-resolved ସହ tun ର DNS ହାଇଜ୍ୟାକିଂ ସୁସଙ୍ଗତତା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

### 1.2.0

* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

1.1 ପରଠାରୁ ଗୁରୁତ୍ୱପୂର୍ଣ୍ଣ ପରିବର୍ତ୍ତନଗୁଡ଼ିକ:

* ଆମର [ନୂଆ iOS କ୍ଲାଏଣ୍ଟ ଆପ୍ଲିକେସନ୍](/clients/apple/) ଉପଲବ୍ଧ ହୋଇଛି
* [TCP ଉପରେ UDP ପ୍ରୋଟୋକଲ୍ ସଂସ୍କରଣ 2](/configuration/shared/udp-over-tcp/) ଆରମ୍ଭ କରାଯାଇଛି
* tun ଇନବାଉଣ୍ଡରେ [ପ୍ଲାଟଫର୍ମ ବିକଳ୍ପଗୁଡ଼ିକ](/configuration/inbound/tun#platform) ଯୋଗ କରାଯାଇଛି
* [ShadowTLS ପ୍ରୋଟୋକଲ୍ v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) ଯୋଗ କରାଯାଇଛି
* [VLESS ସର୍ଭର](/configuration/inbound/vless/) ଓ [vision](/configuration/outbound/vless#flow) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* [reality TLS](/configuration/shared/tls/) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* [NTP ସେବା](/configuration/ntp/) ଯୋଗ କରାଯାଇଛି
* [DHCP DNS ସର୍ଭର](/configuration/dns/server/) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* SSH [ହୋଷ୍ଟ୍ କୀ ବୈଧତା ଯାଞ୍ଚ](/configuration/outbound/ssh/) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* [query_type](/configuration/dns/rule/) DNS ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି
* V2Ray ଟ୍ରାନ୍ସପୋର୍ଟ୍‌ରେ ଫଲ୍‌ବ୍ୟାକ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* HTTP ଆଧାରିତ V2Ray ଟ୍ରାନ୍ସପୋର୍ଟ୍‌ରେ କଷ୍ଟମ୍ TLS ସର୍ଭର ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* HTTP ଆଧାରିତ V2Ray ଟ୍ରାନ୍ସପୋର୍ଟ୍‌ରେ ସ୍ୱାସ୍ଥ୍ୟ ଯାଞ୍ଚ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ଏକାଧିକ କନଫିଗରେସନ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି

#### 1.2-rc1

* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.2-beta10

* ଏକାଧିକ କନଫିଗରେସନ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

*1*:

ଆପଣ ଏବେ `--config` କିମ୍ବା `-c` ପାରାମିଟର୍ ବାରମ୍ବାର ଦେଇପାରିବେ ଅଥବା ଡିରେକ୍ଟୋରୀର ସମସ୍ତ କନଫିଗରେସନ୍ ଫାଇଲ୍ ଲୋଡ୍ କରିବାକୁ ନୂଆ `--config-directory` କିମ୍ବା `-C` ପାରାମିଟର୍ ବ୍ୟବହାର କରିପାରିବେ।

ଲୋଡ୍ ହୋଇଥିବା କନଫିଗରେସନ୍ ଫାଇଲ୍ ନାମ ଅନୁସାରେ ସଜାଯାଏ। ମିଶ୍ରଣ କ୍ରମ ନିୟନ୍ତ୍ରଣ କରିବାକୁ ଚାହିଁଲେ ଫାଇଲ୍ ନାମ ଆରମ୍ଭରେ ସଂଖ୍ୟା ଯୋଗ କରନ୍ତୁ।

#### 1.1.7

* VMess ସର୍ଭରର ସ୍ଥିରତା ଉନ୍ନତ କରାଯାଇଛି
* Windows ରେ `auto_detect_interface` ଡିଫଲ୍ଟ ଇଣ୍ଟରଫେସ୍ ଭୁଲ୍ ଚିହ୍ନଟ କରୁଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.2-beta9

* [TCP ଉପରେ UDP ପ୍ରୋଟୋକଲ୍ ସଂସ୍କରଣ 2](/configuration/shared/udp-over-tcp/) ଆରମ୍ଭ କରାଯାଇଛି
* HTTP ଆଧାରିତ V2Ray ଟ୍ରାନ୍ସପୋର୍ଟ୍‌ରେ ସ୍ୱାସ୍ଥ୍ୟ ଯାଞ୍ଚ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* reality TLS କନଫିଗରେସନ୍‌ରେ short_id ର ଦୈର୍ଘ୍ୟ ସୀମା ହଟାଯାଇଛି
* ତ୍ରୁଟି ସୁଧରାଯାଇଛି ଓ ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.2-beta8

* reality ଓ uTLS ଲାଇବ୍ରେରୀ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* Windows ରେ `auto_detect_interface` ଡିଫଲ୍ଟ ଇଣ୍ଟରଫେସ୍ ଭୁଲ୍ ଚିହ୍ନଟ କରୁଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

#### 1.2-beta7

* VLESS ର vision ଉପ-ପ୍ରୋଟୋକଲ୍ ଓ Xray-core କ୍ଲାଏଣ୍ଟ ମଧ୍ୟରେ ସୁସଙ୍ଗତତା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* VMess ସର୍ଭରର ସ୍ଥିରତା ଉନ୍ନତ କରାଯାଇଛି

#### 1.2-beta6

* ଆମର [ନୂଆ iOS କ୍ଲାଏଣ୍ଟ ଆପ୍ଲିକେସନ୍](/clients/apple/) ଉପଲବ୍ଧ ହୋଇଛି
* tun ଇନବାଉଣ୍ଡରେ [ପ୍ଲାଟଫର୍ମ ବିକଳ୍ପଗୁଡ଼ିକ](/configuration/inbound/tun#platform) ଯୋଗ କରାଯାଇଛି
* HTTP ଆଧାରିତ V2Ray ଟ୍ରାନ୍ସପୋର୍ଟ୍‌ରେ କଷ୍ଟମ୍ TLS ସର୍ଭର ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* generate କମାଣ୍ଡ ଯୋଗ କରାଯାଇଛି
* VLESS ରେ XUDP ଡିଫଲ୍ଟ ଭାବରେ ସକ୍ରିୟ କରାଯାଇଛି
* reality ସର୍ଭର ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* vision ପ୍ରୋଟୋକଲ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* [VLESS ସର୍ଭରର ବ୍ୟବହାରକାରୀ ଫ୍ଲୋ](/configuration/inbound/vless#usersflow) ସୁଧରାଯାଇଛି
* ତ୍ରୁଟି ସୁଧାର
* ନିର୍ଭରଶୀଳତା ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.2-beta5

* [VLESS ସର୍ଭର](/configuration/inbound/vless/) ଓ [vision](/configuration/outbound/vless#flow) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* [reality TLS](/configuration/shared/tls/) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ବ୍ୟକ୍ତିଗତ ଠିକଣା ମେଳାଇବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

#### 1.1.6

* VMess ଅନୁରୋଧ ଉନ୍ନତ କରାଯାଇଛି
* Linux ରେ IPv6 ରିଡାଇରେକ୍ଟ୍ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* GeoIP ର ବ୍ୟକ୍ତିଗତ ଠିକଣା ମେଳାଇବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* Hysteria UDP ବାର୍ତ୍ତା ପାର୍ସିଂ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* SOCKS CONNECT ଉତ୍ତର ସୁଧରାଯାଇଛି
* ଟ୍ରାନ୍ସପୋର୍ଟ୍ ସକ୍ରିୟ ଥିଲେ VMess ହେଡର୍ ସୁରକ୍ଷା ନିଷ୍କ୍ରିୟ ହୁଏ
* QUIC v2 ସଂସ୍କରଣ ନମ୍ବର ଓ ପ୍ରାରମ୍ଭିକ ସଲ୍ଟ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.2-beta4

* [NTP ସେବା](/configuration/ntp/) ଯୋଗ କରାଯାଇଛି
* ShadowTLS ରେ ଏକାଧିକ ସର୍ଭର ନାମ ଓ ଏକାଧିକ ବ୍ୟବହାରକାରୀ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ShadowTLS v3 ରେ କଠୋର ମୋଡ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ShadowTLS v3 ରେ uTLS ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି

#### 1.2-beta3

* QUIC v2 ସଂସ୍କରଣ ନମ୍ବର ଓ ପ୍ରାରମ୍ଭିକ ସଲ୍ଟ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* ShadowTLS v3 କାର୍ଯ୍ୟାନ୍ୱୟନର ତ୍ରୁଟି ସୁଧରାଯାଇଛି

#### 1.2-beta2

* [ShadowTLS ପ୍ରୋଟୋକଲ୍ v3](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md) ଯୋଗ କରାଯାଇଛି
* V2Ray ଟ୍ରାନ୍ସପୋର୍ଟ୍‌ରେ ଫଲ୍‌ବ୍ୟାକ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* Hysteria UDP ବାର୍ତ୍ତା ପାର୍ସିଂ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* SOCKS CONNECT ଉତ୍ତର ସୁଧରାଯାଇଛି
* ଟ୍ରାନ୍ସପୋର୍ଟ୍ ସକ୍ରିୟ ଥିଲେ VMess ହେଡର୍ ସୁରକ୍ଷା ନିଷ୍କ୍ରିୟ ହୁଏ

#### 1.2-beta1

* [DHCP DNS ସର୍ଭର](/configuration/dns/server/) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* SSH [ହୋଷ୍ଟ୍ କୀ ବୈଧତା ଯାଞ୍ଚ](/configuration/outbound/ssh/) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* [query_type](/configuration/dns/rule/) DNS ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି
* V2Ray [ବ୍ୟବହାରକାରୀ ପରିସଂଖ୍ୟାନ](/configuration/experimental/v2ray-api/#statsusers) API ଯୋଗ କରାଯାଇଛି
* ନୂଆ Clash DNS କ୍ୱେରି API ଯୋଗ କରାଯାଇଛି
* VMess ଅନୁରୋଧ ଉନ୍ନତ କରାଯାଇଛି
* Linux ରେ IPv6 ରିଡାଇରେକ୍ଟ୍ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* GeoIP ର ବ୍ୟକ୍ତିଗତ ଠିକଣା ମେଳାଇବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

#### 1.1.5

* Go 1.20 ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ଇନବାଉଣ୍ଡର ଡିଫଲ୍ଟ DF ମୂଲ୍ୟ ସୁଧରାଯାଇଛି
* Naive ଇନବାଉଣ୍ଡ ପାଇଁ auth_user ରୁଟ୍ ସୁଧରାଯାଇଛି
* gRPC lite ହେଡର୍ ସୁଧରାଯାଇଛି
* ରୁଟ୍ ନିୟମରେ ଡୋମେନ୍ ଅକ୍ଷର ବଡ଼ କି ଛୋଟ ତାହାକୁ ଅଣଦେଖା କରାଯାଏ

#### 1.1.4

* DNS ଲଗ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* h2 ସଂଯୋଗ ବନ୍ଦ ହେବା ପରେ ଏଥିରେ ଲେଖାଯାଉଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ସାଧାରଣ IPv6 ଠିକଣାରୁ UDP DNS ଟ୍ରାନ୍ସପୋର୍ଟ୍ ତିଆରି କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

#### 1.1.2

* HTTP ପ୍ରକ୍ସି ପ୍ରାମାଣୀକରଣ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* ଷ୍ଟ୍ରିମ୍ ପ୍ୟାକେଟ୍ ସଂଯୋଗରୁ ବ୍ୟବହାରକାରୀ ଚିହ୍ନଟ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* DNS ଉତ୍ତର TTL ସୁଧରାଯାଇଛି
* ପ୍ୟାକେଟ୍ ସଂଯୋଗ ଓଭରରାଇଡ୍ କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ସିଷ୍ଟମ୍ ପ୍ରକ୍ସି ବାଇପାସ୍ ତାଲିକା ଆଉ ଓଭରରାଇଡ୍ କରାଯାଏ ନାହିଁ
* DNS ଲଗ୍ ଉନ୍ନତ କରାଯାଇଛି

#### 1.1.1

* ACME କନଫିଗରେସନ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* VMess ପ୍ୟାକେଟ୍ ସଂଯୋଗ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* quic-go ରେ DF ସେଟ୍ କରିବା ତ୍ରୁଟି ଲୁଚାଯାଇଛି

#### 1.1

* Clash କ୍ୟାଶ୍ ବନ୍ଦ କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

1.0 ପରଠାରୁ ଗୁରୁତ୍ୱପୂର୍ଣ୍ଣ ପରିବର୍ତ୍ତନଗୁଡ଼ିକ:

* Android VPNService ସହ ବ୍ୟବହାର ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* WireGuard ଆଉଟବାଉଣ୍ଡରେ tun ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ସିଷ୍ଟମ୍ tun ଷ୍ଟ୍ୟାକ୍ ଯୋଗ କରାଯାଇଛି
* କନଫିଗରେସନ୍ ପାଇଁ ମନ୍ତବ୍ୟ ଫିଲ୍ଟର୍ ଯୋଗ କରାଯାଇଛି
* ପ୍ରକ୍ସି ପ୍ରୋଟୋକଲ୍ ହେଡର୍‌କୁ ଇଚ୍ଛାଧୀନ କରିବା ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* Clash ମୋଡ୍ ଓ ସ୍ଥାୟୀ ସଞ୍ଚୟ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ଆଉଟବାଉଣ୍ଡ TLS ବିକଳ୍ପରେ TLS ECH ଓ uTLS ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ଆଭ୍ୟନ୍ତରୀଣ simple-obfs ଓ v2ray-plugin ଯୋଗ କରାଯାଇଛି
* ShadowsocksR ଆଉଟବାଉଣ୍ଡ ଯୋଗ କରାଯାଇଛି
* VLESS ଆଉଟବାଉଣ୍ଡ ଓ XUDP ଯୋଗ କରାଯାଇଛି
* Hysteria TCP ହ୍ୟାଣ୍ଡସେକ୍ ଉତ୍ତରକୁ ଆଉ ଅପେକ୍ଷା କରାଯାଏ ନାହିଁ
* ସମସ୍ତ ଇନବାଉଣ୍ଡରେ V2Ray mux ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* VMess ରେ XUDP ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* WebSocket ରାଇଟର୍ ଉନ୍ନତ କରାଯାଇଛି
* TProxy ରେ ପୁଣି ଲେଖିବା ପ୍ରକ୍ରିୟା ଉନ୍ନତ କରାଯାଇଛି
* Windows ର ସାଧାରଣ ମଲ୍ଟିହୋମ୍‌ଡ୍ DNS ରିଜୋଲ୍ୟୁସନ୍ ଆଚରଣ ଯୋଗୁଁ ହେଉଥିବା DNS ଲିକ୍ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* sniff_timeout ଲିସେନ୍ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* tun ରେ କଷ୍ଟମ୍ ରୁଟ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* WireGuard ର ସଂରକ୍ଷିତ ବାଇଟ୍ ନିଜେ ସେଟ୍ କରିବାକୁ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* bind_address କୁ IPv4 ଓ IPv6 ପାଇଁ ଅଲଗା କରାଯାଇଛି
* ShadowTLS v1 ଓ v2 ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି

#### 1.1-rc1

* h2 ସର୍ଭରର TLS କନଫିଗରେସନ୍ ସୁଧରାଯାଇଛି
* Shadowsocks ବହୁ-ବ୍ୟବହାରକାରୀ ଇନବାଉଣ୍ଡରେ ଭୁଲ୍ ପଦ୍ଧତି ଦେଲେ କ୍ରାଶ୍ ହେବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* UDP ଲିସେନ୍ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* macOS ରେ ଅବୈଧ ପ୍ୟାକେଟ୍ ଯାଞ୍ଚ ସମସ୍ୟା ସୁଧରାଯାଇଛି

#### 1.1-beta18

* ShadowTLS ସର୍ଭରରେ ସକ୍ରିୟ ପ୍ରୋବ୍ ବିରୋଧରେ ସୁରକ୍ଷା ବଢ଼ାଯାଇଛି **1**

**1**:

`fallback_after` ବିକଳ୍ପ ହଟାଯାଇଛି।

#### 1.1-beta17

* ShadowTLS ସର୍ଭରର ତ୍ରୁଟି ସୁଧରାଯାଇଛି **1**

*1*:

[fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after) ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି।

#### 1.0.7

* ନୂଆ x/h2 ସମୟସୀମା ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* କପି ପାଇପ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* xplus ପ୍ୟାକେଟ୍ ଡିକ୍ରିପ୍ଟ୍ କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* macOS Ventura ରେ ପ୍ରକ୍ରିୟା ନାମ ମେଳାଇବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* smux କିପ୍-ଆଲାଇଭ୍ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* VMess ଅନୁରୋଧ ବଫର୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* h2c ଟ୍ରାନ୍ସପୋର୍ଟ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* Tor GeoIP ସମସ୍ୟା ସୁଧରାଯାଇଛି
* mux କ୍ଲାଏଣ୍ଟରେ UDP ସଂଯୋଗ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* ଡିଫଲ୍ଟ DNS ଟ୍ରାନ୍ସପୋର୍ଟ୍ ରଣନୀତି ସୁଧରାଯାଇଛି

#### 1.1-beta16

* ShadowTLS ସର୍ଭର ଉନ୍ନତ କରାଯାଇଛି
* ଡିଫଲ୍ଟ DNS ଟ୍ରାନ୍ସପୋର୍ଟ୍ ରଣନୀତି ସୁଧରାଯାଇଛି
* uTLS ର ସଂସ୍କରଣ v1.2.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.1-beta15

* ନୂଆ x/h2 ସମୟସୀମା ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* mux କ୍ଲାଏଣ୍ଟରେ UDP ସଂଯୋଗ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* DNS ବଫର୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* QUIC DNS ପୁଣି ଚେଷ୍ଟା କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* TLS କନଫିଗରେସନ୍ ତିଆରି କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* WebSocket ALPN ସମସ୍ୟା ସୁଧରାଯାଇଛି
* Tor GeoIP ସମସ୍ୟା ସୁଧରାଯାଇଛି

#### 1.1-beta14

* Hysteria ଇନବାଉଣ୍ଡରେ ଏକାଧିକ ବ୍ୟବହାରକାରୀ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ମାନକ gRPC ରେ କଷ୍ଟମ୍ TLS କ୍ଲାଏଣ୍ଟ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* smux କିପ୍-ଆଲାଇଭ୍ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* VMess ଅନୁରୋଧ ବଫର୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* ଡିଫଲ୍ଟ ସ୍ଥାନୀୟ DNS ସର୍ଭରର ଆଚରଣ ସୁଧରାଯାଇଛି
* h2c ଟ୍ରାନ୍ସପୋର୍ଟ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି

*1*:

`auth` ଓ `auth_str` ଫିଲ୍ଡ ବଦଳରେ ଏବେ `users` ଫିଲ୍ଡ ରହିଛି।

#### 1.1-beta13

* WireGuard ଆଉଟବାଉଣ୍ଡରେ ୱର୍କର୍ ସଂଖ୍ୟା ନିଜେ ସେଟ୍ କରିବାକୁ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* bind_address କୁ IPv4 ଓ IPv6 ପାଇଁ ଅଲଗା କରାଯାଇଛି
* WFP ପରିଚାଳନା କଠୋର ରୁଟିଂକୁ ସ୍ଥାନାନ୍ତର କରାଯାଇଛି
* WireGuard ଆଉଟବାଉଣ୍ଡ ବନ୍ଦ କରିବା ବେଳେ ପ୍ୟାନିକ୍ ହେବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* macOS Ventura ରେ ପ୍ରକ୍ରିୟା ନାମ ମେଳାଇବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* @HyNetwork ଙ୍କ ଦ୍ୱାରା QUIC ସଂଯୋଗ ମାଇଗ୍ରେସନ୍ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* @HyNetwork ଙ୍କ ଦ୍ୱାରା QUIC କ୍ଲାଏଣ୍ଟ SNI ପରିଚାଳନା ସମସ୍ୟା ସୁଧରାଯାଇଛି

#### 1.1-beta12

* uTLS କନଫିଗରେସନ୍ ସୁଧରାଯାଇଛି
* quic-go ର ସଂସ୍କରଣ v0.30.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* cloudflare-tls ର ସଂସ୍କରଣ go1.18.7 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.1-beta11

* WireGuard ର ସଂରକ୍ଷିତ ବାଇଟ୍ ନିଜେ ସେଟ୍ କରିବାକୁ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* ShadowTLS v2 ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* h3 DNS ଟ୍ରାନ୍ସପୋର୍ଟ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* କପି ପାଇପ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* xplus ପ୍ୟାକେଟ୍ ଡିକ୍ରିପ୍ଟ୍ କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* V2Ray API ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* ନେଟୱର୍କ ନଥିବା ତ୍ରୁଟି ଲୁଚାଯାଇଛି
* ସ୍ଥାନୀୟ DNS ଟ୍ରାନ୍ସପୋର୍ଟ୍ ଉନ୍ନତ କରାଯାଇଛି

#### 1.1-beta10

* [sniff_timeout](/configuration/shared/listen#sniff_timeout) ଲିସେନ୍ ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* tun ରେ [କଷ୍ଟମ୍ ରୁଟ୍](/configuration/inbound/tun#inet4_route_address) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ଇଣ୍ଟରଫେସ୍ ମନିଟର୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* WebSocket ହେଡରୁମ୍ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* uTLS ହ୍ୟାଣ୍ଡସେକ୍ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* SSH ଆଉଟବାଉଣ୍ଡର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* ଖଣ୍ଡିତ QUIC ClientHello ସ୍ନିଫିଂ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* Hysteria ର DF ସମସ୍ୟା ସୁଧରାଯାଇଛି
* Naive ଓଭରଫ୍ଲୋ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* UDP ସଂଯୋଗ ପୂର୍ବରୁ ଗନ୍ତବ୍ୟ ଯାଞ୍ଚ ହୁଏ
* uTLS ର ସଂସ୍କରଣ v1.1.5 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* tfo-go ର ସଂସ୍କରଣ v2.0.2 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* fsnotify ର ସଂସ୍କରଣ v1.6.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି
* grpc ର ସଂସ୍କରଣ v1.50.1 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

*1*:

Windows ରେ `strict_route` ହଟାଯାଇଛି।

#### 1.0.6

* SSH ଆଉଟବାଉଣ୍ଡର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* ଖଣ୍ଡିତ QUIC ClientHello ସ୍ନିଫିଂ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* Naive ଓଭରଫ୍ଲୋ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* UDP ସଂଯୋଗ ପୂର୍ବରୁ ଗନ୍ତବ୍ୟ ଯାଞ୍ଚ ହୁଏ

#### 1.1-beta9

* Windows ରୁଟ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି **1**
* [V2Ray ପରିସଂଖ୍ୟାନ API](/configuration/experimental/v2ray-api/) ଯୋଗ କରାଯାଇଛି
* ShadowTLS v2 ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* ତ୍ରୁଟି ସୁଧାର ଓ ଉନ୍ନତି

**1**:

* Windows ର [ସାଧାରଣ ମଲ୍ଟିହୋମ୍‌ଡ୍ DNS ରିଜୋଲ୍ୟୁସନ୍ ଆଚରଣ](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) ଯୋଗୁଁ ହେଉଥିବା DNS ଲିକ୍ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ଆରମ୍ଭ ବା ବନ୍ଦ କଲେ Windows DNS କ୍ୟାଶ୍ ଖାଲି ହୁଏ

**2**:

[ShadowTLS ଇନବାଉଣ୍ଡ](/configuration/inbound/shadowtls#version) ଓ [ShadowTLS ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/shadowtls#version) ଦେଖନ୍ତୁ

#### 1.1-beta8

* ବନ୍ଦ କରିବା ବେଳେ ହେଉଥିବା ଲିକ୍ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* WebSocket ରାଇଟର୍ ଉନ୍ନତ କରାଯାଇଛି
* TProxy ରେ ପୁଣି ଲେଖିବା ପ୍ରକ୍ରିୟା ଉନ୍ନତ କରାଯାଇଛି
* 4in6 ପ୍ରକ୍ରିୟାକରଣ ଉନ୍ନତ କରାଯାଇଛି
* Shadowsocks ପ୍ଲଗଇନ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* ଟ୍ରାନ୍ସପୋର୍ଟ୍ ସଂଯୋଗରେ ଉତ୍ସ ଠିକଣା ନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* FQDN ସହ SOCKS5 ଆଉଟବାଉଣ୍ଡ ସଂଯୋଗ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* grpc-go ରୁ ଉତ୍ସ ଠିକଣା ପଢ଼ିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

#### 1.0.5

* ଟ୍ରାନ୍ସପୋର୍ଟ୍ ସଂଯୋଗରେ ଉତ୍ସ ଠିକଣା ନଥିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* FQDN ସହ SOCKS5 ଆଉଟବାଉଣ୍ଡ ସଂଯୋଗ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* grpc-go ରୁ ଉତ୍ସ ଠିକଣା ପଢ଼ିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

#### 1.1-beta7

* VMess ଇନବାଉଣ୍ଡରେ V2Ray mux ଓ XUDP ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* VMess ଆଉଟବାଉଣ୍ଡରେ XUDP ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* Direct ଆଉଟବାଉଣ୍ଡରେ DF ଡିଫଲ୍ଟ ଭାବରେ ନିଷ୍କ୍ରିୟ
* 1.1-beta6 ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି

#### 1.1-beta6

* [URLTest ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/urltest/) ଯୋଗ କରାଯାଇଛି
* 1.1-beta5 ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି

#### 1.1-beta5

* ସଂସ୍କରଣ କମାଣ୍ଡରେ ଟ୍ୟାଗ୍ ଦେଖାଯାଏ
* Clash hello କୁ ବାହ୍ୟ UI କୁ ରିଡାଇରେକ୍ଟ୍ କରାଯାଏ
* ShadowsocksR କାର୍ଯ୍ୟାନ୍ୱୟନ Clash କୁ ସ୍ଥାନାନ୍ତର କରାଯାଇଛି
* gVisor କୁ ଇଚ୍ଛାଧୀନ କରାଯାଇଛି **1**
* miekg/dns ବ୍ୟବହାର କରିବାକୁ ପୁନର୍ଗଠନ କରାଯାଇଛି
* ବାଇଣ୍ଡ୍ ନିୟନ୍ତ୍ରଣ ପୁନର୍ଗଠନ କରାଯାଇଛି
* go1.18 ରେ ବିଲ୍ଡ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* Clash store-selected ସମସ୍ୟା ସୁଧରାଯାଇଛି
* gRPC ସଂଯୋଗ ବନ୍ଦ କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ପୋର୍ଟ୍ ନିୟମ ମେଳାଇବା ତର୍କ ସୁଧରାଯାଇଛି
* Clash API ପ୍ରକ୍ସି ପ୍ରକାର ସୁଧରାଯାଇଛି

*1*:

`no_gvisor` ବିଲ୍ଡ ଟ୍ୟାଗ୍ ବଦଳରେ ଏବେ `with_gvisor` ରହିଛି।

tun ର ଡିଫଲ୍ଟ ଷ୍ଟ୍ୟାକ୍ ଏବେ ସିଷ୍ଟମ୍

#### 1.0.4

* gRPC ସଂଯୋଗ ବନ୍ଦ କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ପୋର୍ଟ୍ ନିୟମ ମେଳାଇବା ତର୍କ ସୁଧରାଯାଇଛି
* Clash API ପ୍ରକ୍ସି ପ୍ରକାର ସୁଧରାଯାଇଛି

#### 1.1-beta4

* ଆଭ୍ୟନ୍ତରୀଣ simple-obfs ଓ v2ray-plugin [Shadowsocks ପ୍ଲଗଇନ୍](/configuration/outbound/shadowsocks#plugin) ଯୋଗ କରାଯାଇଛି
* [ShadowsocksR ଆଉଟବାଉଣ୍ଡ](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md) ଯୋଗ କରାଯାଇଛି
* [VLESS ଆଉଟବାଉଣ୍ଡ ଓ XUDP](/configuration/outbound/vless/) ଯୋଗ କରାଯାଇଛି
* Hysteria TCP ହ୍ୟାଣ୍ଡସେକ୍ ଉତ୍ତରକୁ ଆଉ ଅପେକ୍ଷା କରାଯାଏ ନାହିଁ
* SOCKS4 କ୍ଲାଏଣ୍ଟର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* Hysteria ଇନବାଉଣ୍ଡର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* ଏକାସାଙ୍ଗରେ ଲେଖିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

#### 1.0.3

* SOCKS4 କ୍ଲାଏଣ୍ଟର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* Hysteria ଇନବାଉଣ୍ଡର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* ଏକାସାଙ୍ଗରେ ଲେଖିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

#### 1.1-beta3

* HTTP/2 କ୍ଲାଏଣ୍ଟରେ କଷ୍ଟମ୍ TLS କ୍ଲାଏଣ୍ଟ ବ୍ୟବହାର କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* 1.1-beta2 ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି

#### 1.1-beta2

* Clash ମୋଡ୍ ଓ ସ୍ଥାୟୀ ସଞ୍ଚୟ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* ଆଉଟବାଉଣ୍ଡ TLS ବିକଳ୍ପରେ TLS ECH ଓ uTLS ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* SOCKS4 ଅନୁରୋଧର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* ଖାଲି DNS ଫଳାଫଳ ପ୍ରକ୍ରିୟାକରଣ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

*1*:

ଏବେ Clash API ସାହାଯ୍ୟରେ ମୋଡ୍ ବଦଳାଇବା ଓ `store-selected` ସମର୍ଥିତ। [ପରୀକ୍ଷାମୂଳକ](/configuration/experimental/) ଦେଖନ୍ତୁ।

*2*:

ECH (Encrypted Client Hello) ହେଉଛି TLS ଏକ୍ସଟେନସନ୍, ଯାହା କ୍ଲାଏଣ୍ଟକୁ ନିଜ ClientHello ବାର୍ତ୍ତାର ପ୍ରଥମ ଅଂଶ ଏନକ୍ରିପ୍ଟ୍ କରିବାକୁ ଦିଏ। [TLS#ECH](/configuration/shared/tls/#ech-ଫିଲ୍ଡଗୁଡ଼ିକ) ଦେଖନ୍ତୁ।

uTLS ହେଉଛି “crypto/tls” ର ଫର୍କ୍, ଯାହା ClientHello ଫିଙ୍ଗରପ୍ରିଣ୍ଟ୍ ଚିହ୍ନଟ ବିରୋଧରେ ସୁରକ୍ଷା ଦିଏ। [TLS#uTLS](/configuration/shared/tls#utls) ଦେଖନ୍ତୁ।

#### 1.0.2

* SOCKS4 ଅନୁରୋଧର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* ଖାଲି DNS ଫଳାଫଳ ପ୍ରକ୍ରିୟାକରଣ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

#### 1.1-beta1

* Android VPNService ସହ ବ୍ୟବହାର ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **1**
* WireGuard ଆଉଟବାଉଣ୍ଡରେ tun ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି **2**
* ସିଷ୍ଟମ୍ tun ଷ୍ଟ୍ୟାକ୍ ଯୋଗ କରାଯାଇଛି **3**
* କନଫିଗରେସନ୍ ପାଇଁ ମନ୍ତବ୍ୟ ଫିଲ୍ଟର୍ ଯୋଗ କରାଯାଇଛି **4**
* ପ୍ରକ୍ସି ପ୍ରୋଟୋକଲ୍ ହେଡର୍‌କୁ ଇଚ୍ଛାଧୀନ କରିବା ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* smux ରେ ଆଂଶିକ ଭାବେ ସଂଯୋଗ ବନ୍ଦ କରିବା ସୁବିଧା ଯୋଗ କରାଯାଇଛି
* UDP DF ଡିଫଲ୍ଟ ଭାବରେ ସେଟ୍ ହୁଏ **5**
* tun ର ଡିଫଲ୍ଟ MTU 9000 ସେଟ୍ କରାଯାଇଛି
* gVisor ର ସଂସ୍କରଣ 20220905.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

*1*:

ପୂର୍ବ ସଂସ୍କରଣରେ tun ସକ୍ରିୟ ଥିଲେ Android VPN କାମ କରୁନଥିଲା।

VPN ଉପରେ tun ଓ tun ଉପରେ VPN ବ୍ୟବହାର ଏବେ ସମର୍ଥିତ। [Tun ଇନବାଉଣ୍ଡ](/configuration/inbound/tun#auto_route) ଦେଖନ୍ତୁ।

*2*:

ପୂର୍ବ ରିଲିଜ୍‌ରେ WireGuard ଆଉଟବାଉଣ୍ଡ ସମର୍ଥନ କମ୍ କାର୍ଯ୍ୟଦକ୍ଷତା ଥିବା gVisor ଭର୍ଚୁଆଲ୍ ଇଣ୍ଟରଫେସ୍ ଉପରେ ନିର୍ଭର କରୁଥିଲା।

ସିଷ୍ଟମ୍ ଇଣ୍ଟରଫେସ୍‌ର ସ୍ୱୟଂଚାଳିତ ସମର୍ଥନ ଯୋଗାଇ ଏହା wireguard-go ଭଳି ସମାନ କାର୍ଯ୍ୟଦକ୍ଷତା ଦିଏ।

*3*:

ଏହା gVisor ଉପରେ ନିର୍ଭର କରେ ନାହିଁ ଏବଂ କିଛି କ୍ଷେତ୍ରରେ ଅଧିକ ଭଲ କାର୍ଯ୍ୟଦକ୍ଷତା ଦିଏ।

ଏହାର ସୁସଙ୍ଗତତା କମ୍ ଏବଂ କିଛି ପରିବେଶରେ ଏହା ଉପଲବ୍ଧ ନହୋଇପାରେ।

*4*:

ମନ୍ତବ୍ୟ ଥିବା JSON କନଫିଗରେସନ୍ ଫାଇଲ୍ ଏବେ ସମର୍ଥିତ।

*5*:

UDP ବିଭାଜନ ଏବେ ଡିଫଲ୍ଟ ଭାବରେ ଅବରୋଧ କରାଯାଏ।

shadowsocks-libev, shadowsocks-rust ଓ quic-go ସମେତ ସମସ୍ତେ ଡିଫଲ୍ଟ ଭାବରେ ସେଗମେଣ୍ଟେସନ୍ ନିଷ୍କ୍ରିୟ କରନ୍ତି।

[ଡାଏଲ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/dial#udp_fragment) ଓ [ଲିସେନ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/listen#udp_fragment) ଦେଖନ୍ତୁ।

#### 1.0.1

* ip_cidr ରେ 4in6 ଠିକଣା ମେଳାଇବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* Clash API ଲଗ୍ ସ୍ତର ଫର୍ମାଟ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* Clash API ର ଅଜଣା ପ୍ରକ୍ସି ପ୍ରକାର ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

#### 1.0

* WireGuard ପୁନଃସଂଯୋଗ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* Naive ଇନବାଉଣ୍ଡର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* JSON ଫର୍ମାଟ୍ ତ୍ରୁଟି ବାର୍ତ୍ତା ସୁଧରାଯାଇଛି
* VMess ସମାପ୍ତି ସିଗନାଲ୍ ପରିଚାଳନା ସମସ୍ୟା ସୁଧରାଯାଇଛି
* Hysteria ଷ୍ଟ୍ରିମ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* proxyproto ବିଫଳ ହେଲେ ଲିସେନର୍ ବନ୍ଦ କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

#### 1.0-rc1

* ଲଗ୍‌ରେ ଟାଇମଷ୍ଟାମ୍ପ୍ ଲେଖିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ଶୂନ୍ୟ ଲେଖିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* Direct ଆଉଟବାଉଣ୍ଡରେ ସମାନ୍ତରାଳ ଡାଏଲିଂ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* Trojan UDP ଲେଖିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* DNS ରୁଟିଂର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* Geosite ରେ ଆଟ୍ରିବ୍ୟୁଟ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* [ଡାଏଲ୍ ଫିଲ୍ଡଗୁଡ଼ିକ](/configuration/shared/dial/) ର ଡକ୍ୟୁମେଣ୍ଟେସନ୍ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

#### 1.0-beta3

* [ଶୃଙ୍ଖଳାବଦ୍ଧ ଇନବାଉଣ୍ଡ](/configuration/shared/listen#detour) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* process_path ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି
* macOS ରେ ରିଡାଇରେକ୍ଟ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ShadowTLS [ଇନବାଉଣ୍ଡ](/configuration/inbound/shadowtls/), [ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/shadowtls/) ଓ [ଉଦାହରଣ](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) ଯୋଗ କରାଯାଇଛି
* ମାଲିକଙ୍କ ବ୍ୟତୀତ ଅନ୍ୟ ବ୍ୟବହାରକାରୀଙ୍କ ପାଇଁ Android ପ୍ୟାକେଜ୍ ସନ୍ଧାନ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* socksaddr ପ୍ରକାର ସର୍ତ୍ତ ସୁଧରାଯାଇଛି
* smux ସେସନ୍ ସ୍ଥିତି ସୁଧରାଯାଇଛି
* ଇନବାଉଣ୍ଡ ଓ ଆଉଟବାଉଣ୍ଡ ଡକ୍ୟୁମେଣ୍ଟେସନ୍ ପୁନର୍ଗଠନ କରାଯାଇଛି
* ଛୋଟ ଛୋଟ ତ୍ରୁଟି ସୁଧାର

#### 1.0-beta2

* [Tun ଇନବାଉଣ୍ଡ](/configuration/inbound/tun#strict_route)ରେ strict_route ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି
* [VMess ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/vmess/#packet_encoding)ରେ packetaddr ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ଅଧିକ କାର୍ଯ୍ୟଦକ୍ଷତା ଥିବା ବିକଳ୍ପ gRPC କାର୍ଯ୍ୟାନ୍ୱୟନ ଯୋଗ କରାଯାଇଛି
* [Docker ଇମେଜ୍](https://github.com/SagerNet/sing-box/pkgs/container/sing-box) ଯୋଗ କରାଯାଇଛି
* ସ୍ନିଫିଂ ଦ୍ୱାରା ଗନ୍ତବ୍ୟ ଓଭରରାଇଡ୍ କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

#### 1.0-beta1

* ପ୍ରଥମ ରିଲିଜ୍

##### 2022/08/26

* Linux ରେ IPv6 ରୁଟ୍‌ର ତ୍ରୁଟି ସୁଧରାଯାଇଛି
* DNS ବାର୍ତ୍ତା ପଢ଼ିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

##### 2022/08/25

* TLS ସକ୍ରିୟ ଥିଲେ VMess ଏବେ ସ୍ୱୟଂଚାଳିତ ବଦଳରେ zero ବ୍ୟବହାର କରେ
* ALPN ପାଇଁ Trojan ଫଲ୍‌ବ୍ୟାକ୍ ଯୋଗ କରାଯାଇଛି
* ip_cidr ନିୟମ ଉନ୍ନତ କରାଯାଇଛି
* bind_address ର ଫର୍ମାଟ୍ ସୁଧରାଯାଇଛି
* ସଙ୍କୋଚିତ ଉତ୍ତର ସହ HTTP ପ୍ରକ୍ସି ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ସଂଯୋଗ ରୁଟିଂର ତ୍ରୁଟି ସୁଧରାଯାଇଛି

##### 2022/08/24

* Naive ପ୍ୟାଡିଂ ସୁଧରାଯାଇଛି
* Unix ସନ୍ଧାନ ପାଥ୍ ସୁଧରାଯାଇଛି
* ନନ୍-ଡୁପ୍ଲେକ୍ସ ସଂଯୋଗ ବନ୍ଦ କରିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ACME EAB ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* Windows ରେ ଅକାଳରେ ସଂଯୋଗ ବନ୍ଦ ହେବା ସମସ୍ୟା ସୁଧରାଯାଇଛି ଏବଂ ସମସ୍ତ କ୍ଷେତ୍ର ସମ୍ଭାଳିବା ବ୍ୟବସ୍ଥା ହୋଇଛି
* zh-CN ଡକ୍ୟୁମେଣ୍ଟେସନ୍‌ର ପ୍ରାରମ୍ଭିକ ଅନୁବାଦ

##### 2022/08/23

* VMess ଓ Trojan ରେ [V2Ray ଟ୍ରାନ୍ସପୋର୍ଟ୍](/configuration/shared/v2ray-transport/) ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* Naive ଇନବାଉଣ୍ଡରେ ସାଧାରଣ HTTP ଅନୁରୋଧକୁ ଅନୁମତି ଦିଆଯାଇଛି (ଏବେ nginx ସହ ବ୍ୟବହାର କରିହୁଏ)
* ପ୍ରକ୍ସି ପ୍ରୋଟୋକଲ୍ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି
* ଆରମ୍ଭ ପରେ ମେମୋରି ମୁକ୍ତ କରାଯାଏ
* HTTP ଅନୁରୋଧରେ X-Forward-For ପାର୍ସ କରାଯାଏ
* SIGHUP ସିଗନାଲ୍ ପରିଚାଳନା କରାଯାଏ

##### 2022/08/22

* ପ୍ରତ୍ୟେକ [DNS ସର୍ଭର](/configuration/dns/server/) ପାଇଁ ରଣନୀତି ସେଟିଂ ଯୋଗ କରାଯାଇଛି
* ଆଉଟବାଉଣ୍ଡ ବିକଳ୍ପରେ ବାଇଣ୍ଡ୍ ଠିକଣା ଯୋଗ କରାଯାଇଛି

##### 2022/08/21

* [Tor ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/tor/) ଯୋଗ କରାଯାଇଛି
* [SSH ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/ssh/) ଯୋଗ କରାଯାଇଛି

##### 2022/08/20

* ip-in-fqdn socksaddr ଖୋଲିବାକୁ ଚେଷ୍ଟା କରାଯାଏ
* Android 12 ରେ ପ୍ୟାକେଜ୍ ପଢ଼ିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* କିଛି Android ଡିଭାଇସ୍‌ରେ ରୁଟିଂ ସମସ୍ୟା ସୁଧରାଯାଇଛି
* Linux ପ୍ରକ୍ରିୟା ସନ୍ଧାନ ବ୍ୟବସ୍ଥା ଉନ୍ନତ କରାଯାଇଛି
* SOCKS5 ବ୍ୟବହାରକାରୀ ନାମ ଓ ପାସୱାର୍ଡ ପ୍ରାମାଣୀକରଣ ଅନୁରୋଧ ଲେଖିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ବ୍ୟକ୍ତିଗତ ଗନ୍ତବ୍ୟ ଥିବା ସଂଯୋଗକୁ ଇଣ୍ଟରଫେସ୍‌ରେ ବାଇଣ୍ଡ୍ କରାଯାଏ ନାହିଁ
* [Trojan ସଂଯୋଗ ଫଲ୍‌ବ୍ୟାକ୍](/configuration/inbound/trojan#fallback) ଯୋଗ କରାଯାଇଛି

##### 2022/08/19

* Hysteria [ଇନବାଉଣ୍ଡ](/configuration/inbound/hysteria/) ଓ [ଆଉଟବାଉଣ୍ଡ](/configuration/outbound/hysteria/) ଯୋଗ କରାଯାଇଛି
* [ACME TLS ସାର୍ଟିଫିକେଟ୍ ଜାରିକାରୀ](/configuration/shared/tls/) ଯୋଗ କରାଯାଇଛି
* stdin ରୁ କନଫିଗରେସନ୍ ପଢ଼ିବାକୁ ଅନୁମତି ଦିଆଯାଇଛି (-c stdin)
* gVisor ର ସଂସ୍କରଣ 20220815.0 କୁ ଅପ୍‌ଡେଟ୍ କରାଯାଇଛି

##### 2022/08/18

* lwIP ଷ୍ଟ୍ୟାକ୍ ସହ ପ୍ରକ୍ରିୟା ଖୋଜିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* Shadowsocks ସର୍ଭରରେ କ୍ରାଶ୍ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* Darwin tun ରେ କ୍ରାଶ୍ ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି
* ଫାଇଲ୍‌ରେ ଲଗ୍ ଲେଖିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

##### 2022/08/17

* ଅସମକାଳୀନ DNS ଟ୍ରାନ୍ସପୋର୍ଟ୍ ଉନ୍ନତ କରାଯାଇଛି

##### 2022/08/16

* ip_version (ରୁଟ୍/DNS) ନିୟମ ଆଇଟମ୍ ଯୋଗ କରାଯାଇଛି
* [WireGuard](/configuration/outbound/wireguard/) ଆଉଟବାଉଣ୍ଡ ଯୋଗ କରାଯାଇଛି

##### 2022/08/15

* [Tun](/configuration/inbound/tun/) ରୁଟିଂରେ uid, Android ବ୍ୟବହାରକାରୀ ଓ ପ୍ୟାକେଜ୍ ନିୟମ ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି।

##### 2022/08/13

* DNS ରେ ଏକାସାଙ୍ଗରେ ଲେଖିବା ସମସ୍ୟା ସମାଧାନ କରାଯାଇଛି

##### 2022/08/12

* କାର୍ଯ୍ୟଦକ୍ଷତାରେ ଉନ୍ନତି
* [SOCKS](/configuration/outbound/socks/) ଆଉଟବାଉଣ୍ଡରେ UoT ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି

##### 2022/08/11

* [Shadowsocks](/configuration/outbound/shadowsocks/) ଆଉଟବାଉଣ୍ଡରେ UoT ବିକଳ୍ପ ଯୋଗ କରାଯାଇଛି ଓ ସମସ୍ତ ଇନବାଉଣ୍ଡରେ UoT ପାଇଁ ସମର୍ଥନ ଯୋଗ କରାଯାଇଛି

##### 2022/08/10

* ସମସ୍ତ ସୁବିଧା ଥିବା [Naive](/configuration/inbound/naive/) ଇନବାଉଣ୍ଡ ଯୋଗ କରାଯାଇଛି
* iKirby ଡିଫଲ୍ଟ DNS ସର୍ଭର ବିକଳ୍ପର ତ୍ରୁଟି ସୁଧାରିଛନ୍ତି [#9]

##### 2022/08/09

ଏହା ପୂର୍ବରୁ କୌଣସି ପରିବର୍ତ୍ତନ ତାଲିକା ନାହିଁ।

[#9]: https://github.com/SagerNet/sing-box/pull/9
