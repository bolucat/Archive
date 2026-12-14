---
title: Registro de Alterações
---

#### 1.15.0-beta.1

* Suporte a cliente e servidor IKEv2 **1**
* Melhorias na interoperabilidade do cliente MASQUE **2**
* Correções e melhorias

**1**:

Os novos endpoints [Cliente IKEv2](/configuration/endpoint/ikev2-client/) e [Servidor IKEv2](/configuration/endpoint/ikev2-server/) oferecem suporte a VPNs IKEv2/IPsec. O novo [servidor DNS IKEv2](/configuration/dns/server/ikev2/) usa as configurações de DNS fornecidas pelo servidor VPN.

**2**:

O [cliente MASQUE](/configuration/endpoint/masque-client/) agora aceita endereços de túnel estáticos e novas opções de protocolo para garantir a compatibilidade com mais servidores.

#### 1.15.0-alpha.18

* Suporte à reautenticação do endpoint Tailscale **1**
* Correções e melhorias

**1**:

Agora você pode reautenticar um endpoint [Tailscale](/configuration/endpoint/tailscale/) sem encerrar a sessão, pelos clientes gráficos, pelo Dashboard ou com `sing-box api tailscale reauthenticate`.

#### 1.14.9

* iOS/tvOS: rejeição de `tun.loopback_address` nas versões da App Store
* Correções e melhorias

#### 1.15.0-alpha.17

* Atualização de tailscale para v1.106.3
* Correções e melhorias

#### 1.14.8

* Correções e melhorias

#### 1.15.0-alpha.16

* Correções e melhorias

#### 1.14.7

* Correções e melhorias

#### 1.15.0-alpha.15

* Correções e melhorias

#### 1.14.6

* Correções e melhorias

#### 1.15.0-alpha.14

* Fim do suporte a go1.25 **1**
* Correção do conflito entre o pacote do cliente de desktop para Linux e o pacote da CLI **2**
* Atualização de quic-go para v0.66.0
* Atualização de tailscale para v1.106.1
* Correções e melhorias

**1**:

Devido a dificuldades de manutenção, é preciso ter pelo menos o Go 1.26.11 para compilar o sing-box 1.15.0.

**2**:

O pacote do [cliente de desktop](/clients/desktop/) para Linux (`SFL`) passou de `sing-box` a `sfl` e não instala mais `/usr/bin/sing-box`. Quem já usa o SFL precisa remover o pacote antigo `sing-box` uma única vez antes de instalar o novo pacote (os dados do daemon em `/var/lib/sing-box-daemon` são preservados).

#### 1.14.5

* Atualização de NaiveProxy para 154.0.8037.49-2
* Correção do conflito entre o pacote do cliente de desktop para Linux e o pacote da CLI **1**
* Correções e melhorias

**1**:

O pacote do [cliente de desktop](/clients/desktop/) para Linux (`SFL`) passou de `sing-box` a `sfl` e não instala mais `/usr/bin/sing-box`. Quem já usa o SFL precisa remover o pacote antigo `sing-box` uma única vez antes de instalar o novo pacote (os dados do daemon em `/var/lib/sing-box-daemon` são preservados).

#### 1.15.0-alpha.13

* Correções e melhorias

#### 1.14.4

* Correções e melhorias

#### 1.15.0-alpha.12

* Correções e melhorias

#### 1.15.0-alpha.11

* Correções e melhorias

#### 1.14.3

* Correções e melhorias

#### 1.15.0-alpha.10

* Correções e melhorias

#### 1.15.0-alpha.9

* Atualização de NaiveProxy para 154.0.8037.49-2
* Correções e melhorias

#### 1.15.0-alpha.8

* Novos itens de regra `dns_server_address` e `dns_search_domain` **1**
* Correções e melhorias

**1**:

Permitem verificar a correspondência com os endereços de servidor e os domínios de pesquisa que os servidores DNS obtêm do sistema, do DHCP ou da VPN.

Consulte [Regra de roteamento](/configuration/route/rule/#dns_server_address) e [Regra de DNS](/configuration/dns/rule/#dns_server_address).

#### 1.14.2

* Correções e melhorias

#### 1.15.0-alpha.7

* Suporte a cliente e servidor MASQUE **1**
* Suporte a HTTP/2, HTTP/3 e UDP no proxy HTTP **2**
* Suporte à fixação do certificado completo no TLS **3**
* Correções e melhorias

**1**:

Os novos endpoints [Cliente MASQUE](/configuration/endpoint/masque-client/) e [Servidor MASQUE](/configuration/endpoint/masque-server/) permitem usar um proxy IP sobre HTTP (CONNECT-IP), com suporte a HTTP/1.1, HTTP/2 e HTTP/3, atribuição de endereços e anúncio de rotas. Podem usar a pilha de rede interna ou uma interface TUN do sistema.

**2**:

A implementação do proxy HTTP foi reescrita. As entradas e saídas HTTP agora oferecem suporte a HTTP/2, HTTP/3 e proxy UDP via CONNECT-UDP.

As saídas HTTP agora usam HTTP/2 por padrão e recorrem automaticamente ao HTTP/1.1 se necessário. As configurações que usam `path` ou o cabeçalho `Host` continuam usando HTTP/1.1. Você pode ativar o HTTP/3 com a opção `version`.

O termo “MASQUE VPN” geralmente se refere ao CONNECT-IP. A combinação de CONNECT e CONNECT-UDP é uma extensão do proxy HTTP. A IETF agrupa o CONNECT-UDP e o CONNECT-IP sob o nome [MASQUE](https://datatracker.ietf.org/wg/masque/about/). O método CONNECT tradicional para proxy TCP não é, por si só, um protocolo MASQUE.

Consulte [Entrada HTTP](/configuration/inbound/http/) e [Saída HTTP](/configuration/outbound/http/).

**3**:

As novas opções de TLS `certificate_sha256` e `client_certificate_sha256` permitem fixar o hash SHA-256 do certificado inteiro e complementam as opções de fixação da chave pública já existentes.

Consulte [TLS](/configuration/shared/tls/).

#### 1.15.0-alpha.6

* Correções e melhorias

#### 1.15.0-alpha.5

* Suporte ao Tailcat **1**
* Correções e melhorias

**1**:

[Tailcat](https://github.com/tailscale/tailcat) é o plano de dados do Tailscale sem o plano de controle. Ele estabelece túneis WireGuard ponto a ponto via DERP, com travessia de NAT.

Consulte [Entrada Tailcat](/configuration/inbound/tailcat/) e [Saída Tailcat](/configuration/outbound/tailcat/).

O serviço DERP pode verificar os clientes Tailcat com as novas opções `verify_client_inbound` e `verify_client_key`. Consulte [Serviço DERP](/configuration/service/derp/#verify_client_inbound).

#### 1.15.0-alpha.4

* Correções e melhorias

#### 1.14.1

* Correções e melhorias

#### 1.15.0-alpha.3

* Melhoria significativa no desempenho do TUN com uma nova pilha TCP/IP **1**
* Correções e melhorias

**1**:

Desde a versão 1.15.0, o sing-tun usa sua própria pilha TCP/IP, com melhorias substanciais no desempenho de pico, na eficiência energética e no uso de memória em relação a todas as implementações anteriores. Remova a opção `stack` para usá-la.

A opção `stack` está obsoleta e será removida no sing-box 1.17.0. Consulte [Migração](/migration/#migrar-a-pilha-tun-migrate-tun-stack).

#### 1.15.0-alpha.1

* Implementação completa de `auto_redirect` no Android **1**
* Nova opção `on_demand` para endpoints **2**
* Gravação em buffer no arquivo de cache **3**
* Correções e melhorias

**1**:

O Android agora oferece suporte completo a `auto_redirect` pelo serviço root do cliente gráfico ou por um shell root.

Consulte [TUN](/configuration/inbound/tun/#auto_redirect).

**2**:

Permite desconectar o endpoint quando necessário.

Consulte [WireGuard](/configuration/endpoint/wireguard/#on_demand), [Tailscale](/configuration/endpoint/tailscale/#on_demand), [Cliente OpenVPN](/configuration/endpoint/openvpn-client/#on_demand) e [OpenConnect](/configuration/endpoint/openconnect/#on_demand).

**3**:

Consulte [Arquivo de cache](/configuration/experimental/cache-file/#buffer_size).

#### 1.14.0

Principais alterações desde a versão 1.13

* Clientes para iOS e tvOS de volta à [App Store](https://apps.apple.com/us/app/sing-box-mt/id6785326793) **1**
* Suporte a cliente e servidor OpenVPN **2**
* Suporte ao cliente OpenConnect **3**
* Suporte ao protocolo Snell **4**
* Suporte ao encaminhamento em L3 e nova saída bridge **5**
* Suporte a espaços de nomes de rede **6**
* Apresentação do serviço de API do sing-box, do Dashboard e do controle remoto **7**
* Novo comando `api` **8**
* Novos serviços USB/IP **9**
* Novo serviço Hysteria Realm e suporte à travessia de NAT no Hysteria2 **10**
* Hysteria2: imitação da assinatura QUIC do Chrome, perfil BBR, intervalo aleatório entre saltos e ofuscação gecko **11**
* Nova ação `evaluate` nas regras de DNS, campos de correspondência de resposta e avaliação paralela de respostas DNS **12**
* `ip_version` e `query_type` agora também se aplicam às consultas DNS internas. **13**
* Correção da semântica indefinida de correspondência dos conjuntos de regras **14**
* Novo cache DNS otimista **15**
* Novas opções de tempo limite para consultas DNS **16**
* Novo servidor DNS mDNS e item `preferred_by` para regras de DNS **17**
* Novos itens de regra `source_mac_address` e `source_hostname` **18**
* Possibilidade de personalizar o modo DNS do TUN e interceptação do DNS da interface por padrão **19**
* Novas opções de NAT para UDP **20**
* Suporte a `sniff` na pré-correspondência **21**
* Unificação do cliente HTTP **22**
* Unificação dos parâmetros de HTTP/2 e QUIC **23**
* Refatoração do suporte a ACME para usar o sistema de provedores de certificados **24**
* Novos provedores de certificados Cloudflare Origin CA e Tailscale **25**
* Suporte à falsificação de ClientHello TLS **26**
* Novos mecanismos TLS do Windows e da Apple e mecanismo HTTP da Apple **27**
* Suporte ao servidor SSH do Tailscale e ao Taildrop **28**
* Suporte a JSON Schema **29**
* Suporte a várias tags e a `initial_path` nos conjuntos de regras **30**
* Novo item `package_name_regex` para regras de roteamento, de DNS e headless
* Novos itens `query_client_subnet` e `query_dnssec` para regras de DNS e nova opção `remove_client_subnet` para ações de regras de DNS
* Novas opções de cifra, MAC e algoritmo de troca de chaves para a saída SSH
* Nova entrada cloudflared
* Novas opções `include_mac_address` e `exclude_mac_address` para TUN
* Nova opção `handshake_timeout` para TLS
* Novas opções `listen_port` e `accept_search_domain` para Tailscale
* Preservação dos comentários ao formatar
* Remoção dos [recursos obsoletos](/deprecated/) conforme acordado
* Apresentação do [sing-box for Desktop](/clients/desktop/) para Windows e Linux **31**
* Nova versão para iOS com jailbreak **32**
* Apple/Android/Desktop: preenchimento automático no editor JSON, relatório de consumo de energia, criptografia dos relatórios exportados e melhorias no atualizador
* Novos canais de distribuição beta, testing e oldstable para pacotes Linux e Docker **33**
* Fim do suporte a go1.24 **34**
* Atualização de quic-go para v0.61.0
* Atualização de gVisor para 20260727.0
* Atualização de Tailscale para v1.102.1
* Atualização de uTLS para v1.8.7
* Atualização de NaiveProxy para v150.0.7871.63-2

**1**:

Os clientes para plataformas Apple migraram para uma nova conta de desenvolvedor da Apple. Os clientes para iOS e tvOS estão disponíveis novamente na App Store com o nome sing-box MT. Quem usa a versão anterior da App Store (sing-box VT) precisa instalar o novo aplicativo.

Devido a restrições de permissões, o SFM não está mais disponível na App Store do macOS. Use a [versão independente](/clients/apple/#download-versão-independente-para-macos). Ela não herda os perfis e ajustes do aplicativo anterior. Consulte [Migração](/migration/#migrar-os-dados-do-cliente-independente-do-macos-migrate-the-macos-standalone-client-data).

**2**:

Os novos endpoints [Cliente OpenVPN](/configuration/endpoint/openvpn-client/) e [Servidor OpenVPN](/configuration/endpoint/openvpn-server/) são compatíveis com os clientes e servidores OpenVPN padrão. Oferecem suporte ao modo de chave estática, a cifras e funções de hash legadas, a verificações de certificados compatíveis com o OpenVPN e a opções de endereçamento do túnel, cálculo de MSS, janelas de proteção contra repetição, temporizadores e renegociação de TLS. O novo [servidor DNS OpenVPN](/configuration/dns/server/openvpn/) usa as opções de DNS enviadas pelos servidores OpenVPN. A autenticação interativa do cliente está disponível nos clientes gráficos do sing-box e no [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**3**:

O novo endpoint [Cliente OpenConnect](/configuration/endpoint/openconnect/) é compatível com servidores VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure e Juniper Network Connect. Oferece login único (SSO) para AnyConnect, uso de sessões de autenticação existentes, autenticação OIDC Bearer, compactação AnyConnect e verificação de host da Fortinet via [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check). O novo [servidor DNS OpenConnect](/configuration/dns/server/openconnect/) usa os resolvedores de DNS dividido enviados pelo servidor. A autenticação interativa está disponível nos clientes gráficos do sing-box e no [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**4**:

A equipe do Surge acredita que manter o código fechado e limitar a distribuição do [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) pode evitar que ele seja identificado, mas em 2026 isso já é impossível. O Snell ainda tem vantagens que outros protocolos de tráfego aleatório não oferecem, como multiplexação com semântica TCP completa e diversidade de características de tráfego. Por isso, em vez de reinventar a roda, [implementamos o Snell em Go](https://github.com/SagerNet/sing-snell) com todos os recursos, exceto o proxy QUIC da v5. O comportamento é o mais próximo possível do da implementação oficial e o desempenho é, no mínimo, equivalente.

Consulte [Entrada Snell](/configuration/inbound/snell/) e [Saída Snell](/configuration/outbound/snell/).

**5**:

Com base no suporte a proxy ICMP introduzido no sing-box 1.13.0, agora é possível encaminhar o tráfego TCP e UDP de entradas L3 (TUN, WireGuard e Tailscale) diretamente para endpoints WireGuard e Tailscale na camada L3, sem conversão de L3 para L4.

A nova saída [`bridge`](/configuration/outbound/bridge/) equivale a `direct` na camada L3. Ela encaminha o tráfego L3 (TCP, UDP e ICMP) de uma interface TUN ou de outros endpoints L3 diretamente para uma interface de rede. Requer privilégios e funciona no Linux, macOS, Windows (via WinDivert), Android com root e iOS com jailbreak. Também funciona com o item [`preferred_by`](/configuration/route/rule/#preferred_by) das regras de roteamento.

Consulte [Pré-correspondência](/configuration/shared/pre-match/).

**6**:

A nova opção [`network_namespaces`](/configuration/network-namespace/) define espaços de nomes de rede do Linux para entradas e saídas. O novo campo [`netns`](/configuration/inbound/tun/#netns) do TUN e os campos `netns` já existentes de [escuta](/configuration/shared/listen/#netns) e [discagem](/configuration/shared/dial/#netns) fazem referência a esses espaços por tag.

O tipo [`unshare`](/configuration/network-namespace/unshare/) cria o espaço de nomes na inicialização sem exigir privilégios de root. Mesmo sem root, o sing-box pode disponibilizar uma interface TUN (com `auto_route` e `auto_redirect`) dentro de um espaço de nomes. Use `nsenter` para entrar nele.

**7**:

O novo [serviço de API do sing-box](/configuration/service/api/) é um servidor gRPC que permite monitorar e controlar a instância do sing-box em execução. Disponibiliza a mesma interface que os clientes gráficos usam localmente, com o estado do serviço, registros, grupos de saídas (seleção e testes de URL), modo Clash, rastreamento de conexões e ferramentas como testes de qualidade da rede, testes STUN e operações do Tailscale. Com a opção [`dashboard`](/configuration/service/api/#dashboard), também pode baixar, atualizar e servir o [sing-box-dashboard](/configuration/service/api/#dashboard) diretamente pela porta de escuta.

Os clientes gráficos podem controlar instâncias remotas do sing-box que executam o serviço de API. O [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) é um novo cliente web para esse serviço e oferece uma experiência quase idêntica à dos clientes gráficos. Há uma instância pública em <http://sing-box-dashboard.sagernet.org> (atalho: dash.sing-box.app).

**8**:

O novo comando `sing-box api` é um cliente de linha de comando para o [serviço de API](/configuration/service/api/). Oferece as mesmas operações disponíveis nos clientes gráficos e no Dashboard.

**9**:

Os novos serviços [Servidor USB/IP](/configuration/service/usbip-server/) e [Cliente USB/IP](/configuration/service/usbip-client/) exportam e importam dispositivos USB pelo protocolo [USB/IP](https://usbip.sourceforge.net/). Eles usam o [sing-usbip](https://github.com/SagerNet/sing-usbip), que permite conectar e desconectar dispositivos a quente e mantém a interoperabilidade com o USB/IP padrão. A exportação dos dispositivos locais selecionados na configuração (`provider: default`) é feita pela CLI no Linux, Windows e macOS e requer privilégios elevados (o macOS exige também uma compilação com CGO e a Proteção da Integridade do Sistema desativada). Com `provider: dynamic`, os clientes gráficos ou o [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) fornecem os dispositivos em tempo de execução pelo serviço de API.

**10**:

O novo [serviço Hysteria Realm](/configuration/service/hysteria-realm/) serve de ponto de encontro para a travessia de NAT no Hysteria2. Os servidores Hysteria2 atrás de NAT se registram no realm com o novo campo de entrada [`realm`](/configuration/inbound/hysteria2/#realm). Os clientes se conectam a eles pelo realm com o novo campo de saída [`realm`](/configuration/outbound/hysteria2/#realm). A opção [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) restringe as conexões ao realm a uma única versão de IP e [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) mantém um mapeamento de porta UDP no gateway local via UPnP ou NAT-PMP.

**11**:

Por padrão, as conexões do cliente Hysteria2 agora imitam o handshake QUIC do Chrome, o que dificulta identificar o tráfego pela assinatura do handshake. Como o Chrome não declara suporte a Ed25519, o handshake falha em servidores com certificados Ed25519. Consulte [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

Também foram adicionados [`bbr_profile`](/configuration/outbound/hysteria2/#bbr_profile) e [`hop_interval_max`](/configuration/outbound/hysteria2/#hop_interval_max). Além de `salamander`, agora você pode usar `gecko` como novo tipo de ofuscação de tráfego QUIC, com [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) e [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) configuráveis.

**12**:

Os campos de correspondência de resposta ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) e [`response_extra`](/configuration/dns/rule/#response_extra)) verificam a resposta DNS avaliada. O novo campo [`match_response`](/configuration/dns/rule/#match_response) controla o uso desses campos, que são preenchidos por uma ação de regra de DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) anterior. A ação [`respond`](/configuration/dns/rule_action/#respond) também pode retornar diretamente a resposta avaliada.

A ação `evaluate` pode atribuir uma `tag` a cada resposta. Isso permite que várias respostas avaliadas coexistam e sejam selecionadas por regras `match_response` com tags. O novo campo [`race`](/configuration/dns/rule_action/#race) permite que as regras que dependem da resposta concorram em paralelo. A primeira regra correspondente entra em vigor e as demais consultas são canceladas. A opção `speculative` pode iniciar consultas `evaluate` e `route` enquanto as regras em disputa ainda estão pendentes.

Com isso, ficam obsoletos os campos legados de filtro de endereço (`ip_cidr` e `ip_is_private` sem `match_response`) nas regras de DNS, a opção legada `strategy` das ações de regras de DNS e o item legado `rule_set_ip_cidr_accept_empty` das regras de DNS. Os três serão removidos no sing-box 1.16.0. Consulte [Migração](/migration/#migrar-campos-de-filtro-de-endereço-para-correspondência-de-resposta-migrate-address-filter-fields-to-response-matching).

**13**:

Os campos `ip_version` e `query_type` das regras de DNS e `query_type` dos conjuntos de regras referenciados agora se aplicam a toda avaliação das regras de DNS. Isso inclui as correspondências em resoluções internas de domínios sem um servidor DNS específico como destino (por exemplo, uma ação `resolve` de regra de roteamento sem `server` definido). Não é mais possível combinar esses campos com os campos de DNS legados declarados obsoletos em **12** na mesma configuração de DNS. Essa combinação é rejeitada na inicialização. Consulte [Migração](/migration/#alterações-de-comportamento-de-ip_version-e-query_type-em-regras-de-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**14**:

A correspondência de conjuntos de regras sempre foi descrita como uma mesclagem dos campos das regras do conjunto com os da regra que o referencia. No entanto, essa descrição só é intuitiva quando o conjunto contém uma única regra `default` sem `invert`. A mesclagem agora se limita a esse caso. Qualquer outro conjunto referenciado é tratado como um `other field`, que corresponde se alguma de suas regras corresponder por si só. Nos casos corrigidos, o comportamento anterior era, na prática, indefinido, contraintuitivo e difícil de entender. Por isso, só consideramos que essa mudança quebra a compatibilidade com as configurações que funcionavam sem que seus autores soubessem por quê.

**15**:

O cache DNS otimista retorna de imediato a resposta expirada que está no cache e a atualiza em segundo plano. Isso reduz a latência de cauda das consultas repetidas. Ative esse recurso com [`optimistic`](/configuration/dns/#optimistic) nas opções de DNS. A nova opção [`store_dns`](/configuration/experimental/cache-file/#store_dns) do arquivo de cache permite preservar os dados entre reinicializações. As ações de regras de DNS e a ação `resolve` das regras de roteamento também oferecem o campo [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) por consulta.

Com isso, a opção de DNS `independent_cache` e a opção `store_rdrc` do arquivo de cache (substituída por `store_dns`) ficam obsoletas. Ambas serão removidas no sing-box 1.16.0. Consulte [Migração](/migration/#migrar-o-cache-dns-independente-migrate-independent-dns-cache).

**16**:

Nova opção [`dns.timeout`](/configuration/dns/#timeout), cujo valor pode ser alterado a cada consulta pela [ação de regra de DNS](/configuration/dns/rule_action/#timeout) ou pela [ação `resolve` de regra de roteamento](/configuration/route/rule_action/#timeout), e novo campo `timeout` em [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

**17**:

O novo [servidor DNS mDNS](/configuration/dns/server/mdns/) envia consultas por multicast na rede local. O [servidor DNS local](/configuration/dns/server/local/) padrão também resolve `*.local.` e zonas inversas de endereços IPv4/IPv6 de link local. A nova opção [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) permite responder a consultas de nomes de host de um único rótulo com dados do [resolvedor de vizinhos](/configuration/shared/neighbor/).

O novo item [`preferred_by`](/configuration/dns/rule/#preferred_by) das regras de DNS corresponde aos domínios que os servidores DNS listados consideram nomes preferenciais. Os tipos de servidor compatíveis são `hosts`, `local`, `mdns`, `tailscale`, `openvpn`, `openconnect` e `resolved`.

**18**:

Novos itens de regra para identificar dispositivos da LAN pelo endereço MAC e pelo nome de host por meio da [resolução de vizinhos](/configuration/shared/neighbor/). Disponíveis no Linux e macOS e nos clientes gráficos para Android e macOS.

Consulte [Regra de roteamento](/configuration/route/rule/#source_mac_address) e [Regra de DNS](/configuration/dns/rule/#source_mac_address).

**19**:

A entrada TUN passa a contar com [`dns_mode`](/configuration/inbound/tun/#dns_mode) e [`dns_address`](/configuration/inbound/tun/#dns_address). O modo `hijack`, ativo por padrão, agora configura o DNS nativo da interface (`systemd-resolved` no Linux e DNS por interface no Windows e nas plataformas Apple) e instala a interceptação de DNS no sistema (regra `iproute2` no Linux, DNAT com nftables quando `auto_redirect` está ativado e filtros WFP no Windows quando `strict_route` está ativado).

**20**:

Os novos campos [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) e [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) de [NAT UDP](/configuration/shared/udp-nat/#udp_nat_max) configuram o comportamento de mapeamento e filtragem do NAT e o número máximo de sessões de NAT UDP para as entradas TUN e TProxy e o endpoint WireGuard.

**21**:

A ação `sniff` agora funciona na pré-correspondência de conexões UDP.

Consulte [Pré-correspondência](/configuration/shared/pre-match/#sniff).

**22**:

A nova opção de nível superior [`http_clients`](/configuration/shared/http-client/) define clientes HTTP reutilizáveis (mecanismo, versão, discador, TLS e parâmetros de HTTP/2 e QUIC). Os componentes que fazem solicitações HTTP de saída (conjuntos de regras remotos, provedores de certificados ACME e Cloudflare Origin CA e `verify_client_url` do DERP) agora aceitam um objeto de cliente HTTP inline ou a tag de uma entrada de `http_clients`. Essas opções substituem os campos de discagem e TLS antes definidos diretamente em cada componente.

[`route.default_http_client`](/configuration/route/#default_http_client) seleciona o cliente padrão dos conjuntos de regras remotos. O mecanismo legado de fallback (usar a saída padrão quando `http_clients` está totalmente vazio) está obsoleto e será removido no sing-box 1.16.0, junto com a opção legada `download_detour` dos conjuntos de regras remotos.

**23**:

As saídas baseadas em QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/) e [TUIC](/configuration/outbound/tuic/)) e os clientes HTTP que usam HTTP/2 ou HTTP/3 agora compartilham os parâmetros de [HTTP/2](/configuration/shared/http2/) e [QUIC](/configuration/shared/quic/).

Com isso, os campos de ajuste do Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` e `disable_mtu_discovery` ficam obsoletos e serão removidos no sing-box 1.16.0.

**24**:

As opções de ACME inline no TLS estão obsoletas. Em seu lugar, use o sistema de [provedores de certificados](/configuration/shared/certificate-provider/), referenciado pelo novo campo TLS [`certificate_provider`](/configuration/shared/tls/#certificate_provider). O provedor [ACME](/configuration/shared/certificate-provider/acme/) passa a oferecer as opções `account_key`, `key_type`, `profile` (incluindo certificados de endereço IP) e `http_client`, e os provedores de [desafio DNS-01](/configuration/shared/dns01_challenge/) ganham as opções `ttl`, `propagation_delay`, `propagation_timeout`, `resolvers` e `override_domain`. Consulte [Migração](/migration/#migrar-o-acme-inline-para-o-provedor-de-certificados-migrate-inline-acme-to-certificate-provider).

**25**:

Consulte [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca/) e [Tailscale](/configuration/shared/certificate-provider/tailscale/).

**26**:

Novos campos [`spoof`](/configuration/shared/tls/#spoof) e [`spoof_method`](/configuration/shared/tls/#spoof_method) do TLS de saída e [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) e [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) das ações de regras de roteamento. Quando ativados, enviam um ClientHello forjado com um SNI da lista de permissões antes do handshake real para enganar os equipamentos intermediários que filtram o SNI. No Linux e no macOS, são necessários `CAP_NET_RAW` + `CAP_NET_ADMIN` ou privilégios de root. No Windows, são necessários privilégios de administrador (sem suporte a ARM64).

**27**:

O novo valor `windows` de [`engine`](/configuration/shared/tls/#engine) no TLS de saída direciona o handshake TLS para o Schannel via SSPI no Windows a partir da compilação 17763.

O novo valor `apple` de `engine` no TLS de saída direciona o handshake TLS para `Network.framework` e o novo valor `apple` de [`engine` do cliente HTTP](/configuration/shared/http-client/#engine) direciona as solicitações HTTP para `NSURLSession`.

**28**:

O novo campo [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) executa um servidor SSH do Tailscale na porta 22 da tailnet. A ACL de SSH no console de administração do Tailscale controla o acesso.

Os endpoints [Tailscale](/configuration/endpoint/tailscale/) agora também oferecem suporte ao [Taildrop](https://tailscale.com/kb/1106/taildrop). Os arquivos recebidos ficam armazenados no diretório configurado em [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory). Você pode enviar e gerenciar arquivos pelos clientes gráficos, pelo Dashboard ou com o comando `sing-box api`.

**29**:

O sing-box agora fornece um [JSON Schema](/configuration/schema/) para a configuração, com preenchimento automático e validação em editores compatíveis. O novo campo de nível superior `$schema` permite selecionar o esquema publicado com a documentação. O novo comando `sing-box schema` gera um esquema de acordo com o binário atual e suas tags de build.

**30**:

O campo [`tag`](/configuration/rule-set/#tag) dos conjuntos de regras agora aceita uma lista de tags para definir de uma só vez vários conjuntos de regras que compartilham as demais opções. Cada tag substitui o marcador `{tag}` em `path` ou `url`. A nova opção [`initial_path`](/configuration/rule-set/#initial_path) fornece o conteúdo inicial dos conjuntos de regras remotos.

**31**:

O novo cliente [sing-box for Desktop](/clients/desktop/) oferece a mesma experiência dos demais clientes gráficos padrão do sing-box. Está disponível para Windows 10 ou posterior (x64 / x86 / arm64) e Linux (x64 / arm64 / armv7l) no [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

**32**:

Já está disponível uma nova versão do cliente [sing-box for Apple](/clients/apple/) para iOS com jailbreak, distribuída como pacote `.deb` para iOS 15.0 ou posterior com jailbreak rootless no [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Ao contrário das versões da App Store e do TestFlight, ela pode executar um [servidor SSH do Tailscale](/configuration/endpoint/tailscale/#ssh_server) no dispositivo e oferece suporte à [correspondência de processos](/configuration/route/rule/#process_name) nas regras de roteamento e de DNS.

**33**:

Os pacotes para Linux e as imagens Docker agora são publicados em quatro canais: `sing-box` / `latest` (versão estável), `sing-box-beta` / `latest-beta` (pré-lançamento estável), `sing-box-testing` / `latest-testing` (branch de testes) e `sing-box-oldstable` / `latest-oldstable` (branch estável anterior).

**34**:

Devido a dificuldades de manutenção, é preciso ter pelo menos o Go 1.25 para compilar o sing-box 1.14.0.

#### 1.14.0-rc.5

* Correções e melhorias

#### 1.13.21

* Correções e melhorias

#### 1.14.0-rc.4

* Correções e melhorias

#### 1.13.20

* Correções e melhorias

#### 1.14.0-rc.2

* Migração dos clientes para plataformas Apple para uma nova conta de desenvolvedor da Apple **1**
* Correções e melhorias

**1**:

O cliente independente do macOS não herda os perfis e ajustes. Consulte [Migração](/migration/#migrar-os-dados-do-cliente-independente-do-macos-migrate-the-macos-standalone-client-data).

#### 1.14.0-rc.1

* Correções e melhorias

#### 1.13.19

* Correções e melhorias

#### 1.14.0-beta.16

* Correções e melhorias

#### 1.14.0-beta.15

* Novo comando `api` **1**
* Suporte ao Taildrop **2**
* Nova opção `listen_port` para o endpoint Tailscale
* Correções e melhorias

**1**:

O novo comando `sing-box api` é um cliente de linha de comando para o [serviço de API](/configuration/service/api/). Oferece as mesmas operações disponíveis nos clientes gráficos e no Dashboard.

**2**:

Os endpoints [Tailscale](/configuration/endpoint/tailscale/) agora oferecem suporte ao [Taildrop](https://tailscale.com/kb/1106/taildrop), o recurso de compartilhamento de arquivos do Tailscale. Os arquivos recebidos ficam armazenados no diretório configurado pela nova opção [`taildrop_directory`](/configuration/endpoint/tailscale/#taildrop_directory) (`Taildrop` por padrão). Você pode enviar e gerenciar arquivos pelos clientes gráficos, pelo Dashboard ou com o novo comando `sing-box api`.

#### 1.14.0-beta.14

* Correções e melhorias

#### 1.13.18

* Atualização de naiveproxy para v150.0.7871.63-1
* Correções e melhorias

#### 1.14.0-beta.10

* Correções e melhorias

#### 1.14.0-beta.7

* Imitação da assinatura QUIC do Chrome no Hysteria2 **1**
* Atualização de quic-go para v0.61.0
* Atualização de tailscale para v1.102.1
* Atualização de gvisor para 20260727.0
* Correções e melhorias

**1**:

Por padrão, as conexões do cliente Hysteria2 agora imitam o handshake QUIC do Chrome, o que dificulta identificar o tráfego pela assinatura do handshake. Como o Chrome não declara suporte a Ed25519, o handshake falha em servidores com certificados Ed25519. Consulte [disable_chrome_parrot](/configuration/outbound/hysteria2/#disable_chrome_parrot).

#### 1.14.0-beta.5

* Remoção por padrão dos metadados do cliente nas solicitações AnyTLS **1**
* Atualização de naiveproxy para v150.0.7871.63-1
* Correções e melhorias

**1**:

Descobrimos que a implementação do cliente AnyTLS envia metadados que **o servidor de código aberto não usa**. Há relatos de que fornecedores usam esses dados para criar perfis de usuários e discriminá-los. Por padrão, agora deixamos esses metadados em branco e você pode personalizá-los. Consulte [Metadados do cliente AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.13.16

* Remoção por padrão dos metadados do cliente nas solicitações AnyTLS **1**
* Correções e melhorias

**1**:

Descobrimos que a implementação do cliente AnyTLS envia metadados que **o servidor de código aberto não usa**. Há relatos de que fornecedores usam esses dados para criar perfis de usuários e discriminá-los. Por padrão, agora deixamos esses metadados em branco e você pode personalizá-los. Consulte [Metadados do cliente AnyTLS](/manual/misc/anytls-client-metadata/).

#### 1.14.0-beta.4

* Correções e melhorias

#### 1.13.15

* Correções e melhorias

#### 1.14.0-beta.2

* Suporte a [JSON Schema](/configuration/schema/) **1**
* Correções e melhorias

**1**:

O sing-box agora fornece um JSON Schema para a configuração, com preenchimento automático e validação em editores compatíveis. O novo campo de nível superior `$schema` permite selecionar o esquema publicado com a documentação. O novo comando `sing-box schema` gera um esquema de acordo com o binário atual e suas tags de build.

Também melhoramos a experiência de edição de JSON nos clientes gráficos para macOS, Android, Windows e Linux e adicionamos suporte ao preenchimento automático baseado no esquema.

#### 1.14.0-beta.1

* Correção da semântica indefinida de correspondência dos conjuntos de regras **1**
* Suporte à avaliação paralela de respostas DNS **2**
* Correções e melhorias

**1**:

A correspondência de conjuntos de regras sempre foi descrita como uma mesclagem dos campos das regras do conjunto com os da regra que o referencia. No entanto, essa descrição só é intuitiva quando o conjunto contém uma única regra `default` sem `invert`. A mesclagem agora se limita a esse caso. Qualquer outro conjunto referenciado é tratado como um `other field`, que corresponde se alguma de suas regras corresponder por si só. Nos casos corrigidos, o comportamento anterior era, na prática, indefinido, contraintuitivo e difícil de entender. Por isso, só consideramos que essa mudança quebra a compatibilidade com as configurações que funcionavam sem que seus autores soubessem por quê.

**2**:

A ação [`evaluate`](/configuration/dns/rule_action/#evaluate) agora pode atribuir uma `tag` a cada resposta. Isso permite que várias respostas avaliadas coexistam e sejam selecionadas por regras [`match_response`](/configuration/dns/rule/#match_response) com tags. O novo campo [`race`](/configuration/dns/rule_action/#race) permite que as regras que dependem da resposta concorram em paralelo. A primeira regra correspondente entra em vigor e as demais consultas são canceladas. A nova opção `speculative` pode iniciar consultas `evaluate` e `route` enquanto as regras em disputa ainda estão pendentes, o que reduz a latência, mas pode gerar consultas que não serão usadas.

#### 1.14.0-alpha.50

* Melhorias na interoperabilidade do OpenVPN **1**
* Melhorias na interoperabilidade do OpenConnect **2**
* Suporte à verificação de host da Fortinet **3**
* Correções e melhorias

**1**:

O cliente e o servidor OpenVPN agora são compatíveis com mais implantações graças ao modo de chave estática e ao suporte a mais cifras e funções de hash legadas. As verificações de finalidade e perfil do certificado, uso da chave e uso estendido da chave são compatíveis com o OpenVPN. Também aceitam mais opções do OpenVPN para endereçamento do túnel, cálculo de MSS, janelas de proteção contra repetição, temporizadores e renegociação de TLS. O novo [servidor DNS OpenVPN](/configuration/dns/server/openvpn/) pode usar opções de DNS modernas e legadas enviadas pelos servidores OpenVPN, e o servidor do sing-box pode enviar os dois formatos.

**2**:

O cliente OpenConnect agora aceita sessões de autenticação existentes, autenticação OIDC Bearer, campos adicionais de plataforma e de identidade móvel do AnyConnect, compactação AnyConnect e controles de MTU, DPD, tempo de reconexão, keep-alive TCP, confiança TLS e fixação de certificados. O novo [servidor DNS OpenConnect](/configuration/dns/server/openconnect/) pode usar os resolvedores de DNS dividido enviados pelo servidor e, quando ativados, os resolvedores gerais também enviados pelo servidor.

**3**:

O endpoint [Cliente OpenConnect](/configuration/endpoint/openconnect/) agora pode enviar os resultados da verificação de host da Fortinet com a nova opção [`fortinet_host_check`](/configuration/endpoint/openconnect/#fortinet_host_check).

#### 1.14.0-alpha.48

* Suporte a SSO para AnyConnect **1**
* Suporte a Linux no [cliente de desktop](/clients/desktop/) **2**
* Correções e melhorias

**1**:

O endpoint [Cliente OpenConnect](/configuration/endpoint/openconnect/) agora oferece login único (SSO) em servidores Cisco AnyConnect pelos clientes gráficos do sing-box.

**2**:

O cliente [sing-box for Desktop](/clients/desktop/) já está disponível para Linux (x64 / arm64 / armv7l) no [GitHub Releases](https://github.com/SagerNet/sing-box/releases).

#### 1.14.0-alpha.47

* Suporte a cliente e servidor OpenVPN **1**
* Suporte ao cliente OpenConnect **2**
* Correções e melhorias

**1**:

Os novos endpoints [Cliente OpenVPN](/configuration/endpoint/openvpn-client/) e [Servidor OpenVPN](/configuration/endpoint/openvpn-server/) são compatíveis com os clientes e servidores OpenVPN padrão. A autenticação interativa do cliente está disponível nos clientes gráficos do sing-box e no [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

**2**:

O novo endpoint [Cliente OpenConnect](/configuration/endpoint/openconnect/) é compatível com servidores VPN Cisco AnyConnect, GlobalProtect, Fortinet, F5, Pulse Connect Secure e Juniper Network Connect. A autenticação interativa está disponível nos clientes gráficos do sing-box e no [Dashboard](https://github.com/SagerNet/sing-box-dashboard).

#### 1.14.0-alpha.46

* Suporte a várias tags nos conjuntos de regras **1**
* Novas opções de NAT para UDP **2**
* Correções e melhorias

**1**:

O campo [`tag`](/configuration/rule-set/#tag) dos conjuntos de regras agora aceita uma lista de tags para definir de uma só vez vários conjuntos de regras que compartilham as demais opções. Cada tag substitui o marcador `{tag}` em `path` ou `url`.

**2**:

Os novos campos [`udp_mapping`](/configuration/shared/udp-nat/#udp_mapping), [`udp_filtering`](/configuration/shared/udp-nat/#udp_mapping) e [`udp_nat_max`](/configuration/shared/udp-nat/#udp_filtering) de [NAT UDP](/configuration/shared/udp-nat/#udp_nat_max) configuram o comportamento de mapeamento e filtragem do NAT e o número máximo de sessões de NAT UDP para as entradas TUN e TProxy e o endpoint WireGuard.

#### 1.14.0-alpha.45

* Melhorias no cliente para Windows **1**
* Correções e melhorias

**1**:

O [cliente para Windows](/clients/desktop/) agora inclui um atualizador, oferece suporte ao compartilhamento nativo de perfis do sing-box e arquivos JSON no Windows e corrige o terminal SSH do Tailscale. No cliente gráfico, o [servidor SSH do Tailscale](/configuration/endpoint/tailscale/#ssh_server) já pode abrir sessões para qualquer usuário local. Na linha de comando, continua restrito ao usuário que executa o sing-box. Além disso, configurações que usam privilégios sem relação com a rede agora são rejeitadas por padrão. Há um modo inseguro para permiti-las.

#### 1.14.0-alpha.44

* Apresentação do nosso novo [cliente para Windows](/clients/desktop/) **1**
* Correções e melhorias

**1**:

O novo [cliente para Windows](/clients/desktop/) oferece a mesma experiência dos demais clientes gráficos padrão do sing-box. Está disponível para Windows 10 ou posterior (x64 / x86 / arm64) e é distribuído como instalador no [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFW-<version>-<architecture>.exe`).

#### 1.14.0-alpha.43

* Suporte a espaços de nomes de rede **1**
* Correções e melhorias

**1**:

A nova opção [`network_namespaces`](/configuration/network-namespace/) define espaços de nomes de rede do Linux para entradas e saídas. O novo campo [`netns`](/configuration/inbound/tun/#netns) do TUN e os campos `netns` já existentes de [escuta](/configuration/shared/listen/#netns) e [discagem](/configuration/shared/dial/#netns) fazem referência a esses espaços por tag.

O tipo [`unshare`](/configuration/network-namespace/unshare/) cria o espaço de nomes na inicialização sem exigir privilégios de root. Mesmo sem root, o sing-box pode disponibilizar uma interface TUN (com `auto_route` e `auto_redirect`) dentro de um espaço de nomes. Use `nsenter` para entrar nele.

#### 1.14.0-alpha.42

* Correções e melhorias

#### 1.14.0-alpha.41

* Suporte à saída bridge no Windows **1**
* Suporte a `preferred_by` na saída bridge **2**
* Restrição da versão de IP no realm do Hysteria2 **3**
* Mapeamento de portas no realm do Hysteria2 **4**
* Correções e melhorias

**1**:

A saída [`bridge`](/configuration/outbound/bridge/) agora funciona no Windows, com implementação via WinDivert. Requer privilégios de administrador.

**2**:

A saída [`bridge`](/configuration/outbound/bridge/) agora funciona com o item [`preferred_by`](/configuration/route/rule/#preferred_by) das regras de roteamento. Recomendamos usar `preferred_by` como condição na regra `route`, pois esse item só se aplica na [pré-correspondência](/configuration/shared/pre-match/) e exclui endereços locais que não podem ser roteados.

**3**:

O novo campo [`realm.ip_version`](/configuration/outbound/hysteria2/#realmip_version) de entrada e saída restringe as conexões ao realm (STUN, hole punching e o caminho QUIC resultante) a uma única versão de IP.

**4**:

O novo campo [`realm.port_mapping`](/configuration/outbound/hysteria2/#realmport_mapping) de entrada e saída mantém um mapeamento de porta UDP no gateway local via UPnP ou NAT-PMP, o que torna o hole punching mais confiável atrás de gateways compatíveis.

#### 1.14.0-alpha.40

* Nova saída bridge **1**
* Correções e melhorias

**1**:

A nova saída `bridge` equivale a `direct` na camada L3. Ela encaminha o tráfego L3 (TCP, UDP e ICMP) de uma interface TUN ou de outros endpoints L3 diretamente para uma interface de rede, sem conversão de L3 para L4. Requer privilégios e funciona no Linux, macOS, Android com root e iOS com jailbreak.

Consulte [Bridge](/configuration/outbound/bridge/).

#### 1.14.0-alpha.39

* Suporte ao encaminhamento em L3 **1**
* Correções e melhorias

**1**:

Com base no suporte a proxy ICMP introduzido no sing-box 1.13.0, agora é possível encaminhar o tráfego TCP e UDP de entradas L3 (TUN, WireGuard e Tailscale) diretamente para endpoints WireGuard e Tailscale na camada L3, sem conversão de L3 para L4.

Consulte [Pré-correspondência](/configuration/shared/pre-match/).

#### 1.14.0-alpha.38

* Suporte ao protocolo Snell **1**
* Correções e melhorias

**1**:

A equipe do Surge acredita que manter o código fechado e limitar a distribuição do [Snell](https://kb.nssurge.com/surge-knowledge-base/release-notes/snell) pode evitar que ele seja identificado, mas em 2026 isso já é impossível. O Snell ainda tem vantagens que outros protocolos de tráfego aleatório não oferecem, como multiplexação com semântica TCP completa e diversidade de características de tráfego. Por isso, em vez de reinventar a roda, [implementamos o Snell em Go](https://github.com/SagerNet/sing-snell) com todos os recursos, exceto o proxy QUIC da v5. O comportamento é o mais próximo possível do da implementação oficial e o desempenho é, no mínimo, equivalente.

Consulte [Entrada Snell](/configuration/inbound/snell/) e [Saída Snell](/configuration/outbound/snell/).

#### 1.13.14

* Correções e melhorias

#### 1.14.0-alpha.33

* Nova versão para iOS com jailbreak **1**
* Correções e melhorias

**1**:

Já está disponível uma nova versão do cliente [sing-box for Apple](/clients/apple/) para iOS com jailbreak, distribuída como pacote `.deb` para iOS 15.0 ou posterior com jailbreak rootless no [GitHub Releases](https://github.com/SagerNet/sing-box/releases) (`SFI-iphoneos-arm64.deb`). Ao contrário das versões da App Store e do TestFlight, ela pode executar um [servidor SSH do Tailscale](/configuration/endpoint/tailscale/#ssh_server) no dispositivo e oferece suporte à [correspondência de processos](/configuration/route/rule/#process_name) (`process_name`, `process_path`, `user` etc.) nas regras de roteamento e de DNS.

#### 1.14.0-alpha.32

* Suporte ao Dashboard no serviço de API **1**
* Novo serviço USB/IP **2**
* Correções e melhorias

**1**:

O [serviço de API do sing-box](/configuration/service/api/) agora pode baixar, atualizar e servir o [sing-box-dashboard](https://github.com/SagerNet/sing-box-dashboard) diretamente pela porta de escuta com a nova opção [`dashboard`](/configuration/service/api/#dashboard).

**2**:

Os novos serviços [Servidor USB/IP](/configuration/service/usbip-server/) e [Cliente USB/IP](/configuration/service/usbip-client/) exportam e importam dispositivos USB pelo protocolo [USB/IP](https://usbip.sourceforge.net/). Eles usam o [sing-usbip](https://github.com/SagerNet/sing-usbip), que permite conectar e desconectar dispositivos a quente e mantém a interoperabilidade com o USB/IP padrão. A exportação dos dispositivos locais selecionados na configuração (`provider: default`) é feita pela CLI no Linux, Windows e macOS e requer privilégios elevados (o macOS exige também uma compilação com CGO e a Proteção da Integridade do Sistema desativada). Com `provider: dynamic`, os clientes gráficos para macOS e Android ou o [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) fornecem os dispositivos em tempo de execução pelo serviço de API.

#### 1.14.0-alpha.31

* Correções e melhorias

#### 1.14.0-alpha.30

* Apresentação do serviço de API do sing-box **1**
* Apple/Android: novo controle remoto **2**
* Apresentação do sing-box Dashboard **3**
* Correções e melhorias

**1**:

O novo [serviço de API do sing-box](/configuration/service/api/) é um servidor gRPC que permite monitorar e controlar a instância do sing-box em execução. Disponibiliza a mesma interface que os clientes gráficos usam localmente, com o estado do serviço, registros, grupos de saídas (seleção e testes de URL), modo Clash, rastreamento de conexões e ferramentas como testes de qualidade da rede, testes STUN e operações do Tailscale.

**2**:

Os clientes gráficos para plataformas Apple e Android agora podem controlar instâncias remotas do sing-box que executam o serviço de API. Você pode gerenciar os servidores remotos (URL e segredo) nos ajustes e alternar entre o serviço local e as instâncias remotas nas páginas do painel, de registros, de conexões, de grupos e de ferramentas.

**3**:

O [sing-box Dashboard](https://github.com/SagerNet/sing-box-dashboard) é um novo cliente web para o serviço de API e oferece uma experiência quase idêntica à dos clientes gráficos. Há uma instância pública em <http://sing-box-dashboard.sagernet.org> (atalho: dash.sing-box.app).

#### 1.14.0-alpha.29

* Correções e melhorias

#### 1.13.13

* Correções e melhorias

#### 1.14.0-alpha.27

* Novo servidor SSH do Tailscale **1**
* Correções e melhorias

**1**:

O novo campo [`ssh_server`](/configuration/endpoint/tailscale/#ssh_server) dos endpoints [Tailscale](/configuration/endpoint/tailscale/) executa um servidor SSH do Tailscale na porta 22 da tailnet. A ACL de SSH no console de administração do Tailscale controla o acesso e associa cada conexão a um usuário local (o comportamento varia de acordo com a plataforma e ainda não há suporte a iOS e tvOS). O valor pode ser `true` (equivalente a `{ "enabled": true }`) ou um objeto que também define [`disable_pty`](/configuration/endpoint/tailscale/#ssh_serverdisable_pty), [`disable_sftp`](/configuration/endpoint/tailscale/#ssh_serverdisable_sftp) e [`disable_forwarding`](/configuration/endpoint/tailscale/#ssh_serverdisable_forwarding).

#### 1.14.0-alpha.26

* Ofuscação gecko para Hysteria2 **1**
* Correções e melhorias

**1**:

Além de `salamander`, a [entrada Hysteria2](/configuration/inbound/hysteria2/#obfstype) e a [saída](/configuration/outbound/hysteria2/#obfstype) agora aceitam `gecko` como novo tipo de ofuscação de tráfego QUIC. No Gecko, você pode configurar os campos [`min_packet_size`](/configuration/inbound/hysteria2/#obfsmin_packet_size) (512 por padrão) e [`max_packet_size`](/configuration/inbound/hysteria2/#obfsmax_packet_size) (1200 por padrão).

#### 1.14.0-alpha.25

* Reversão da obsolescência dos campos de discagem do endpoint Tailscale e remoção de `control_http_client` **1**
* Correções e melhorias

**1**:

O campo `control_http_client` dos endpoints [Tailscale](/configuration/endpoint/tailscale/), introduzido na versão `1.14.0-alpha.13`, foi removido. Os [campos de discagem](/configuration/endpoint/tailscale/#campos-de-discagem) não são mais considerados obsoletos.

#### 1.13.12

* Atualização de naiveproxy para v148.0.7778.96-1
* Correções e melhorias

#### 1.14.0-alpha.22

* Novo serviço Hysteria Realm e suporte à travessia de NAT no Hysteria2 **1**
* Correções e melhorias

**1**:

O novo [serviço Hysteria Realm](/configuration/service/hysteria-realm/) serve de ponto de encontro para a travessia de NAT no Hysteria2. Os servidores Hysteria2 atrás de NAT se registram no realm com o novo campo de entrada [`realm`](/configuration/inbound/hysteria2/#realm). Os clientes se conectam a eles pelo realm com o novo campo de saída [`realm`](/configuration/outbound/hysteria2/#realm).

#### 1.14.0-alpha.21

* Possibilidade de personalizar o modo DNS do TUN e interceptação do DNS da interface por padrão **1**
* Novo servidor DNS mDNS **2**
* Novo item `preferred_by` para regras de DNS **3**
* Resolução de nomes de host com base nos vizinhos no servidor DNS local **4**
* Atualização de NaiveProxy para 148.0.7778.96-1
* Novos métodos de falsificação de ClientHello TLS e suporte a ações de regras de roteamento **5**
* Correções e melhorias

**1**:

A entrada TUN passa a contar com [`dns_mode`](/configuration/inbound/tun/#dns_mode) e [`dns_address`](/configuration/inbound/tun/#dns_address). O modo `hijack`, ativo por padrão, agora configura o DNS nativo da interface (`systemd-resolved` no Linux e DNS por interface no Windows e nas plataformas Apple) e instala a interceptação de DNS no sistema (regra `iproute2` no Linux, DNAT com nftables quando `auto_redirect` está ativado e filtros WFP no Windows quando `strict_route` está ativado).

**2**:

O novo [servidor DNS mDNS](/configuration/dns/server/mdns/) envia consultas por multicast na rede local. O [servidor DNS local](/configuration/dns/server/local/) padrão também resolve `*.local.` e zonas inversas de endereços IPv4/IPv6 de link local.

**3**:

O novo item [`preferred_by`](/configuration/dns/rule/#preferred_by) das regras de DNS corresponde aos domínios que os servidores DNS listados consideram nomes preferenciais. Os tipos de servidor compatíveis são `hosts`, `local`, `mdns`, `tailscale` e `resolved`. As páginas de exemplos de [Tailscale](/configuration/dns/server/tailscale/), [Hosts](/configuration/dns/server/hosts/) e [Resolved](/configuration/dns/server/resolved/) foram atualizadas para usar esse item de regra em vez da combinação anterior de `evaluate` + `ip_accept_any` + `respond`.

**4**:

Nova opção [`neighbor_domain`](/configuration/dns/server/local/#neighbor_domain) no servidor DNS local. Para os sufixos listados (cada um iniciado por `.`), as consultas A/AAAA de nomes de host com um único rótulo antes do sufixo são respondidas pelo [resolvedor de vizinhos](/configuration/shared/neighbor/) em vez do servidor upstream (por exemplo, `[".", ".lan"]`).

**5**:

Novos [métodos de falsificação](/configuration/shared/tls/#spoof_method) `wrong-ack`, `wrong-md5` e `wrong-timestamp`. Os campos [`tls_spoof`](/configuration/route/rule_action/#tls_spoof) e [`tls_spoof_method`](/configuration/route/rule_action/#tls_spoof_method) das ações de regras de roteamento permitem falsificar o ClientHello TLS por regra sem configurar o TLS de saída.

#### 1.14.0-alpha.20

* Correções e melhorias

#### 1.14.0-alpha.19

* Preservação dos comentários ao formatar
* Novas opções de cifra, MAC e algoritmo de troca de chaves para a saída SSH **1**
* Novas opções de tempo limite para consultas DNS **2**
* Correções e melhorias

**1**:

Consulte [SSH](/configuration/outbound/ssh/#cipher).

**2**:

Nova opção [`dns.timeout`](/configuration/dns/#timeout), cujo valor pode ser alterado a cada consulta pela [ação de regra de DNS](/configuration/dns/rule_action/#timeout) ou pela [ação `resolve` de regra de roteamento](/configuration/route/rule_action/#timeout), e novo campo `timeout` em [`domain_resolver`](/configuration/shared/dial/#domain_resolver).

#### 1.14.0-alpha.18

* Novo mecanismo TLS do Windows **1**
* Correções e melhorias

**1**:

O novo valor `windows` de [`engine`](/configuration/shared/tls/#engine) no TLS de saída direciona o handshake TLS para o Schannel via SSPI. Disponível apenas no Windows a partir da compilação 17763 (Windows 10 versão 1809, Windows Server 2019 ou posterior). A negociação de TLS 1.3 só está disponível no Windows 11, Windows Server 2022 e versões posteriores.

#### 1.13.11

* Correção da falha na busca de processos introduzida na versão 1.13.9
* Correções e melhorias

#### 1.14.0-alpha.16

* Suporte a perfis ACME para certificados de endereço IP **1**
* Correções e melhorias

**1**:

Consulte [Provedor de certificados ACME](/configuration/shared/certificate-provider/acme/#profile).

#### 1.13.10

* Correção da falha na busca de processos introduzida na versão 1.13.9

#### 1.14.0-alpha.15

* Suporte a domínios de pesquisa no DNS do Tailscale **1**
* Correções e melhorias

**1**:

Consulte [Servidor DNS Tailscale](/configuration/dns/server/tailscale/#accept_search_domain).

#### 1.13.9

* Correções e melhorias

#### 1.14.0-alpha.13

* Unificação do cliente HTTP **1**
* Novos mecanismos HTTP e TLS da Apple **2**
* Unificação dos parâmetros de HTTP/2 e QUIC **3**
* Suporte à falsificação de ClientHello TLS **4**
* Correções e melhorias

**1**:

A nova opção de nível superior [`http_clients`](/configuration/shared/http-client/) define clientes HTTP reutilizáveis (mecanismo, versão, discador, TLS e parâmetros de HTTP/2 e QUIC). Os componentes que fazem solicitações HTTP de saída (conjuntos de regras remotos, provedores de certificados ACME e Cloudflare Origin CA, `verify_client_url` do DERP e `control_http_client` do Tailscale) agora aceitam um objeto de cliente HTTP inline ou a tag de uma entrada de `http_clients`. Essas opções substituem os campos de discagem e TLS antes definidos diretamente em cada componente.

[`route.default_http_client`](/configuration/route/#default_http_client) seleciona o cliente HTTP padrão dos conjuntos de regras remotos. Se estiver vazio, será usada a primeira entrada de `http_clients`. O mecanismo legado de fallback (usar a saída padrão quando `http_clients` está totalmente vazio) está obsoleto e será removido no sing-box 1.16.0, junto com a opção legada `download_detour` dos conjuntos de regras remotos e os campos legados de discagem dos endpoints Tailscale.

**2**:

O novo mecanismo `apple` está disponível nas plataformas Apple em dois locais independentes.

* O campo [`engine` do cliente HTTP](/configuration/shared/http-client/#engine) direciona as solicitações HTTP para `NSURLSession`.
* O campo [`engine`](/configuration/shared/tls/#engine) do TLS de saída direciona o handshake TLS para `Network.framework` nas conexões TLS diretas do cliente sobre TCP.

As restrições de plataforma de cada mecanismo estão documentadas no respectivo campo.

**3**:

As saídas baseadas em QUIC ([Hysteria](/configuration/outbound/hysteria/), [Hysteria2](/configuration/outbound/hysteria2/) e [TUIC](/configuration/outbound/tuic/)) e os clientes HTTP que usam HTTP/2 ou HTTP/3 agora compartilham os parâmetros de [HTTP/2](/configuration/shared/http2/) e [QUIC](/configuration/shared/quic/) (`idle_timeout`, `keep_alive_period`, `stream_receive_window`, `connection_receive_window`, `max_concurrent_streams`, `initial_packet_size`, `disable_path_mtu_discovery`).

Com isso, os campos de ajuste do Hysteria v1 `recv_window_conn`, `recv_window`, `recv_window_client`, `max_conn_client` e `disable_mtu_discovery` ficam obsoletos e serão removidos no sing-box 1.16.0.

**4**:

Novos campos [`spoof`](/configuration/shared/tls/#spoof) e [`spoof_method`](/configuration/shared/tls/#spoof_method) do TLS de saída. Quando ativados, enviam um ClientHello forjado com um SNI da lista de permissões antes do handshake real para enganar os equipamentos intermediários que filtram o SNI. No Linux e no macOS, são necessários `CAP_NET_RAW` + `CAP_NET_ADMIN` ou privilégios de root. No Windows, são necessários privilégios de administrador (sem suporte a ARM64). Os nomes de servidor que são endereços IP literais são rejeitados.

#### 1.14.0-alpha.12

* Correção do servidor DNS fake-ip para retornar SUCCESS quando o tipo de endereço não está configurado
* Correções e melhorias

#### 1.13.8

* Atualização de naiveproxy para v147.0.7727.49-1
* Correção do servidor DNS fake-ip para retornar SUCCESS quando o tipo de endereço não está configurado
* Correções e melhorias

#### 1.14.0-alpha.11

* Novo cache DNS otimista **1**
* Atualização de NaiveProxy para 147.0.7727.49
* Correções e melhorias

**1**:

O cache DNS otimista retorna de imediato a resposta expirada que está no cache e a atualiza em segundo plano. Isso reduz a latência de cauda das consultas repetidas. Ative esse recurso com [`optimistic`](/configuration/dns/#optimistic) nas opções de DNS. A nova opção [`store_dns`](/configuration/experimental/cache-file/#store_dns) do arquivo de cache permite preservar os dados entre reinicializações. As ações de regras de DNS e a ação `resolve` das regras de roteamento também oferecem o campo [`disable_optimistic_cache`](/configuration/dns/rule_action/#disable_optimistic_cache) por consulta.

Com isso, a opção de DNS `independent_cache` e a opção `store_rdrc` do arquivo de cache (substituída por `store_dns`) ficam obsoletas. Ambas serão removidas no sing-box 1.16.0. Consulte [Migração](/migration/#migrar-o-cache-dns-independente-migrate-independent-dns-cache).

#### 1.14.0-alpha.10

* Nova ação `evaluate` nas regras de DNS e campos de correspondência de resposta **1**
* `ip_version` e `query_type` agora também se aplicam às consultas DNS internas. **2**
* Novo item `package_name_regex` para regras de roteamento, de DNS e headless **3**
* Nova entrada cloudflared **4**
* Correções e melhorias

**1**:

Os campos de correspondência de resposta ([`response_rcode`](/configuration/dns/rule/#response_rcode), [`response_answer`](/configuration/dns/rule/#response_answer), [`response_ns`](/configuration/dns/rule/#response_ns) e [`response_extra`](/configuration/dns/rule/#response_extra)) verificam a resposta DNS avaliada. O novo campo [`match_response`](/configuration/dns/rule/#match_response) controla o uso desses campos, que são preenchidos por uma ação de regra de DNS [`evaluate`](/configuration/dns/rule_action/#evaluate) anterior. A ação [`respond`](/configuration/dns/rule_action/#respond) também pode retornar diretamente a resposta avaliada.

Com isso, ficam obsoletos os campos legados de filtro de endereço (`ip_cidr` e `ip_is_private` sem `match_response`) nas regras de DNS, a opção legada `strategy` das ações de regras de DNS e o item legado `rule_set_ip_cidr_accept_empty` das regras de DNS. Os três serão removidos no sing-box 1.16.0. Consulte [Migração](/migration/#migrar-campos-de-filtro-de-endereço-para-correspondência-de-resposta-migrate-address-filter-fields-to-response-matching).

**2**:

Os campos `ip_version` e `query_type` das regras de DNS e `query_type` dos conjuntos de regras referenciados agora se aplicam a toda avaliação das regras de DNS. Isso inclui as correspondências em resoluções internas de domínios sem um servidor DNS específico como destino (por exemplo, uma ação `resolve` de regra de roteamento sem `server` definido). Não é mais possível combinar esses campos com os campos de DNS legados declarados obsoletos em **1** na mesma configuração de DNS. Essa combinação é rejeitada na inicialização. Consulte [Migração](/migration/#alterações-de-comportamento-de-ip_version-e-query_type-em-regras-de-dns-ip_version-and-query_type-behavior-changes-in-dns-rules).

**3**:

Consulte [Regra de roteamento](/configuration/route/rule/#package_name_regex), [Regra de DNS](/configuration/dns/rule/#package_name_regex) e [Regra headless](/configuration/rule-set/headless-rule/#package_name_regex).

**4**:

Consulte [Cloudflared](/configuration/inbound/cloudflared/).

#### 1.13.7

* Correções e melhorias

#### 1.13.6

* Correções e melhorias

#### 1.14.0-alpha.8

* Perfil BBR e intervalo aleatório entre saltos para Hysteria2 **1**
* Correções e melhorias

**1**:

Consulte [Entrada Hysteria2](/configuration/inbound/hysteria2/#bbr_profile) e [Saída Hysteria2](/configuration/outbound/hysteria2/#bbr_profile).

#### 1.13.5

* Correções e melhorias

#### 1.14.0-alpha.7

* Correções e melhorias

#### 1.13.4

* Correções e melhorias

#### 1.14.0-alpha.4

* Refatoração do suporte a ACME para usar o sistema de provedores de certificados **1**
* Novo provedor de certificados Cloudflare Origin CA **2**
* Novo provedor de certificados Tailscale **3**
* Correções e melhorias

**1**:

Consulte [Provedor de certificados](/configuration/shared/certificate-provider/) e [Migração](/migration/#migrar-o-acme-inline-para-o-provedor-de-certificados-migrate-inline-acme-to-certificate-provider).

**2**:

Consulte [Cloudflare Origin CA](/configuration/shared/certificate-provider/cloudflare-origin-ca).

**3**:

Consulte [Tailscale](/configuration/shared/certificate-provider/tailscale).

#### 1.13.3

* Inclusão dos pacotes APK para OpenWrt e Alpine na versão publicada **1**
* Adaptação para macOS 10.13 High Sierra **2**
* Serviço OCM: suporte a WebSocket na Responses API **3**
* Correções e melhorias

**1**:

Os arquivos APK do Alpine usam `linux` no nome para diferenciá-los dos pacotes APK do OpenWrt, que usam o prefixo `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Os binários legados para macOS (com o sufixo `-legacy-macos-10.13`) agora são compatíveis com o macOS 10.13 High Sierra. São compilados com Go 1.25 e correções de [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Consulte [OCM](/configuration/service/ocm).

#### 1.12.24

* Correções e melhorias

#### 1.14.0-alpha.2

* Inclusão dos pacotes APK para OpenWrt e Alpine na versão publicada **1**
* Adaptação para macOS 10.13 High Sierra **2**
* Serviço OCM: suporte a WebSocket na Responses API **3**
* Correções e melhorias

**1**:

Os arquivos APK do Alpine usam `linux` no nome para diferenciá-los dos pacotes APK do OpenWrt, que usam o prefixo `openwrt`.

- OpenWrt: `sing-box_{version}_openwrt_{architecture}.apk`
- Alpine: `sing-box_{version}_linux_{architecture}.apk`

**2**:

Os binários legados para macOS (com o sufixo `-legacy-macos-10.13`) agora são compatíveis com o macOS 10.13 High Sierra. São compilados com Go 1.25 e correções de [SagerNet/go](https://github.com/SagerNet/go).

**3**:

Consulte [OCM](/configuration/service/ocm).

#### 1.14.0-alpha.1

* Novos itens de regra `source_mac_address` e `source_hostname` **1**
* Novas opções `include_mac_address` e `exclude_mac_address` para TUN **2**
* Atualização de NaiveProxy para 145.0.7632.159 **3**
* Correções e melhorias

**1**:

Novos itens de regra para identificar dispositivos da LAN pelo endereço MAC e pelo nome de host por meio da resolução de vizinhos. Disponíveis no Linux e macOS e nos clientes gráficos para Android e macOS.

Consulte [Regra de roteamento](/configuration/route/rule/#source_mac_address), [Regra de DNS](/configuration/dns/rule/#source_mac_address) e [Resolução de vizinhos](/configuration/shared/neighbor/).

**2**:

Permite restringir o roteamento TUN a determinados dispositivos ou excluí-los pelo endereço MAC. Disponível apenas no Linux com `auto_route` e `auto_redirect` ativados.

Consulte [TUN](/configuration/inbound/tun/#include_mac_address).

**3**:

O Project S mantém esta atualização do código do Chromium, que não é uma versão oficial do NaiveProxy.

#### 1.13.2

* Correções e melhorias

#### 1.13.1

* Correções e melhorias

#### 1.12.14

* Adaptação de correções de versões mais recentes

#### 1.13.0

Principais alterações desde a versão 1.12

* Nova saída NaiveProxy **1**
* Suporte à pré-correspondência em `auto_redirect` **2**
* Melhorias em `auto_redirect` **3**
* Nova opção de certificados do Chrome Root Store **4**
* Novas opções para provedores do desafio DNS-01 do ACME **5**
* Suporte ao estado do Wi-Fi no Linux e Windows **6**
* Novas opções de TLS para preferências de curvas, fixação do SHA-256 da chave pública, mTLS e `query_server_name` do ECH **7**
* Suporte a kTLS **8**
* Suporte a proxy de eco ICMP (ping) **9**
* Novos itens de regra `interface_address`, `network_interface_address` e `default_interface_address` **10**
* Novo item `preferred_by` para regras de roteamento **11**
* Melhorias no servidor DNS `local` **12**
* Novas opções `disable_tcp_keep_alive`, `tcp_keep_alive` e `tcp_keep_alive_interval` nos campos de escuta e discagem **13**
* Nova opção `bind_address_no_port` nos campos de discagem **14**
* Novas opções de interface do sistema, servidor de retransmissão e anúncio de tags no endpoint Tailscale **15**
* Novo serviço Claude Code Multiplexer **16**
* Novo serviço OpenAI Codex Multiplexer **17**
* Apple/Android: refatoração da interface gráfica
* Apple/Android: suporte ao compartilhamento de configurações via [QRS](https://github.com/qifi-dev/qrs)
* Android: suporte ao uso do Xposed para resistir à detecção de VPN
* Fim do suporte a go1.23 **18**
* Fim do suporte ao Android 5.0 **19**
* Atualização de uTLS para v1.8.2 **20**
* Atualização de quic-go para v0.59.0
* Atualização de gVisor para v20250811
* Atualização de Tailscale para v1.92.4

**1**:

A saída NaiveProxy agora oferece suporte a QUIC, ECH, UDP sobre TCP e controle de congestionamento QUIC configurável.

Disponível apenas nas plataformas Apple, no Android, no Windows e em algumas arquiteturas Linux. Cada versão para Windows inclui `libcronet.dll`. Confira se esse arquivo está no mesmo diretório que `sing-box.exe` ou em um diretório listado em `PATH`.

Consulte [Saída NaiveProxy](/configuration/outbound/naive/).

**2**:

`auto_redirect` agora permite que as conexões ignorem o sing-box com base em regras de roteamento.

A nova ação de regra `bypass` permite esse comportamento. Se houver correspondência durante a pré-correspondência, a conexão será feita diretamente, sem passar pelo sing-box.

Esse recurso requer Linux com `auto_redirect` ativado.

Consulte [Pré-correspondência](/configuration/shared/pre-match/) e [Ação de regra](/configuration/route/rule_action/#bypass).

**3**:

`auto_redirect` agora rejeita conexões MPTCP por padrão para corrigir problemas de compatibilidade. Você pode usar a nova opção `exclude_mptcp` para que essas conexões não passem pelo sing-box.

Nova regra de fallback do iproute2, verificada após as regras padrão do sistema (32766: main, 32767: default). Se não houver rota nas tabelas do sistema, o tráfego será direcionado para a tabela do sing-box. Você pode personalizar o índice da regra com `auto_redirect_iproute2_fallback_rule_index` (32768 por padrão).

Consulte [TUN](/configuration/inbound/tun/#exclude_mptcp).

**4**:

Além de `mozilla`, agora é possível selecionar `chrome` como repositório de certificados. Ambos os repositórios excluem certificados de autoridades certificadoras sediadas na China.

Consulte [Certificado](/configuration/certificate/#store).

**5**:

Consulte [Desafio DNS-01](/configuration/shared/dns01_challenge/).

**6**:

O sing-box agora pode monitorar o estado do Wi-Fi no Linux e no Windows para aplicar regras de roteamento baseadas em `wifi_ssid` e `wifi_bssid`.

Consulte [Estado do Wi-Fi](/configuration/shared/wifi-state/).

**7**:

Consulte [TLS](/configuration/shared/tls/).

**8**:

As novas opções `kernel_tx` e `kernel_rx` do TLS de entrada permitem transferir o processamento TLS para o kernel via `splice(2)` no Linux 5.1 ou posterior com TLS 1.3.

Consulte [TLS](/configuration/shared/tls/).

**9**:

O sing-box agora pode atuar como proxy para solicitações de eco ICMP (ping). As regras de roteamento ganham um novo tipo de rede `icmp`. Há suporte para o tráfego das entradas TUN, WireGuard e Tailscale para as saídas Direct, WireGuard e Tailscale. A ação `reject` também pode responder a solicitações de eco ICMP.

**10**:

Novos itens para verificar a correspondência com os endereços IP das interfaces nas regras de roteamento, regras de DNS e conjuntos de regras.

**11**:

Corresponde às rotas preferenciais das saídas. No Tailscale, inclui os domínios MagicDNS e os IPs permitidos dos pares. No WireGuard, inclui os IPs permitidos dos pares.

**12**:

O servidor DNS `local` agora usa a resolução nativa da plataforma, com `getaddrinfo`/libresolv nas plataformas Apple e D-Bus do systemd-resolved no Linux. A nova opção `prefer_go` permite desativar esse comportamento.

Consulte [DNS local](/configuration/dns/server/local/).

**13**:

O intervalo inicial padrão do keep-alive TCP passou de 10 para 5 minutos.

Consulte [Campos de discagem](/configuration/shared/dial/#tcp_keep_alive).

**14**:

Suporte à opção de socket `IP_BIND_ADDRESS_NO_PORT` do Linux ao vincular explicitamente o socket a um endereço de origem.

Isso permite reutilizar a mesma porta de origem em várias conexões e melhora a escalabilidade do proxy em cenários de alta concorrência.

Consulte [Campos de discagem](/configuration/shared/dial/#bind_address_no_port).

**15**:

O endpoint Tailscale agora pode criar uma interface TUN do sistema para tratar o tráfego diretamente. As novas opções `relay_server_port` e `relay_server_static_endpoints` configuram conexões de retransmissão de entrada. A nova opção `advertise_tags` permite anunciar tags de ACL.

Consulte [Endpoint Tailscale](/configuration/endpoint/tailscale/).

**16**:

O serviço CCM (Claude Code Multiplexer) permite acessar remotamente sua assinatura local do Claude Code com tokens personalizados, sem necessidade de autenticação OAuth nos clientes remotos.

Consulte [CCM](/configuration/service/ccm).

**17**:

Consulte [OCM](/configuration/service/ocm).

**18**:

Devido a dificuldades de manutenção, é preciso ter pelo menos o Go 1.24 para compilar o sing-box 1.13.0.

**19**:

Devido a dificuldades de manutenção, o sing-box 1.13.0 será a última versão compatível com Android 5.0 e apenas em uma compilação legada separada (com o sufixo `-legacy-android-5`).

Para os binários independentes, a versão mínima do Android passou a ser a 6.0, pois o Termux requer Android 7.0 ou posterior.

**20**:

Esta atualização corrige a ausência da extensão de preenchimento nas assinaturas do Chrome 120 e versões posteriores.

Também atualizamos a documentação com um aviso sobre as vulnerabilidades da imitação de assinaturas pelo uTLS. Devido a limitações fundamentais da arquitetura, não recomendamos usar o uTLS para contornar a censura. Para resistir à identificação pela assinatura TLS, use o NaiveProxy.

#### 1.12.23

* Correções e melhorias

#### 1.13.0-rc.5

* Suporte a `mipsle`, `mips64le`, `riscv64` e `loong64` na saída NaiveProxy

#### 1.12.22

* Correções e melhorias

#### 1.13.0-rc.3

* Correções e melhorias

#### 1.12.21

* Correções e melhorias

#### 1.13.0-rc.2

* Correções e melhorias

#### 1.12.20

* Correções e melhorias

#### 1.13.0-rc.1

* Correções e melhorias

#### 1.12.19

* Correções e melhorias

#### 1.13.0-beta.8

* Nova regra de roteamento de fallback para `auto_redirect` **1**
* Correções e melhorias

**1**:

Nova regra de fallback do iproute2, verificada após as regras padrão do sistema (32766: main, 32767: default). Se não houver rota nas tabelas do sistema, o tráfego será direcionado para a tabela do sing-box.

Você pode personalizar o índice da regra com `auto_redirect_iproute2_fallback_rule_index` (32768 por padrão).

#### 1.12.18

* Nova regra de roteamento de fallback para `auto_redirect` **1**
* Correções e melhorias

**1**:

Nova regra de fallback do iproute2, verificada após as regras padrão do sistema (32766: main, 32767: default). Se não houver rota nas tabelas do sistema, o tráfego será direcionado para a tabela do sing-box.

Você pode personalizar o índice da regra com `auto_redirect_iproute2_fallback_rule_index` (32768 por padrão).

#### 1.13.0-beta.6

* Atualização de uTLS para v1.8.2 **1**
* Correções e melhorias

**1**:

Esta atualização corrige a ausência da extensão de preenchimento nas assinaturas do Chrome 120 e versões posteriores.

Também atualizamos a documentação com um aviso sobre as vulnerabilidades da imitação de assinaturas pelo uTLS. Devido a limitações fundamentais da arquitetura, não recomendamos usar o uTLS para contornar a censura. Para resistir à identificação pela assinatura TLS, use o NaiveProxy.

#### 1.12.17

* Atualização de uTLS para v1.8.2 **1**
* Correções e melhorias

**1**:

Esta atualização corrige a ausência da extensão de preenchimento nas assinaturas do Chrome 120 e versões posteriores.

Também atualizamos a documentação com um aviso sobre as vulnerabilidades da imitação de assinaturas pelo uTLS. Devido a limitações fundamentais da arquitetura, não recomendamos usar o uTLS para contornar a censura. Para resistir à identificação pela assinatura TLS, use o NaiveProxy.

#### 1.13.0-beta.5

* Correções e melhorias

#### 1.12.16

* Correções e melhorias

#### 1.13.0-beta.4

* Apple/Android: suporte ao compartilhamento de configurações via [QRS](https://github.com/qifi-dev/qrs)
* Android: suporte ao uso do Xposed para resistir à detecção de VPN
* Atualização de quic-go para v0.59.0
* Correções e melhorias

#### 1.13.0-beta.2

* Nova opção `bind_address_no_port` nos campos de discagem **1**
* Correções e melhorias

**1**:

Suporte à opção de socket `IP_BIND_ADDRESS_NO_PORT` do Linux ao vincular explicitamente o socket a um endereço de origem.

Isso permite reutilizar a mesma porta de origem em várias conexões e melhora a escalabilidade do proxy em cenários de alta concorrência.

Consulte [Campos de discagem](/configuration/shared/dial/#bind_address_no_port).

#### 1.13.0-beta.1

* Suporte à interface do sistema no endpoint Tailscale **1**
* Correções e melhorias

**1**:

O endpoint Tailscale agora pode criar uma interface TUN do sistema para tratar o tráfego diretamente.

Consulte [Endpoint Tailscale](/configuration/endpoint/tailscale/#system_interface).

#### 1.12.15

* Correções e melhorias

#### 1.13.0-alpha.36

* Reversão do quic-go para v0.57.1
* Correções e melhorias

#### 1.13.0-alpha.35

* Suporte à pré-correspondência em `auto_redirect` **1**
* Correções e melhorias

**1**:

`auto_redirect` agora permite que as conexões ignorem o sing-box com base em regras de roteamento.

A nova ação de regra `bypass` permite esse comportamento. Se houver correspondência durante a pré-correspondência, a conexão será feita diretamente, sem passar pelo sing-box.

Esse recurso requer Linux com `auto_redirect` ativado.

Consulte [Pré-correspondência](/configuration/shared/pre-match/) e [Ação de regra](/configuration/route/rule_action/#bypass).

#### 1.13.0-alpha.34

* Nova opção de certificados do Chrome Root Store **1**
* Novas opções para provedores do desafio DNS-01 do ACME **2**
* Suporte ao estado do Wi-Fi no Linux e Windows **3**
* Atualização de naiveproxy para 143.0.7499.109
* Atualização de quic-go para v0.58.0
* Atualização de tailscale para v1.92.4
* Fim do suporte a go1.23 **4**
* Fim do suporte ao Android 5.0 **5**

**1**:

Além de `mozilla`, agora é possível selecionar `chrome` como repositório de certificados. Ambos os repositórios excluem certificados de autoridades certificadoras sediadas na China.

Consulte [Certificado](/configuration/certificate/#store).

**2**:

Consulte [Desafio DNS-01](/configuration/shared/dns01_challenge/).

**3**:

O sing-box agora pode monitorar o estado do Wi-Fi no Linux e no Windows para aplicar regras de roteamento baseadas em `wifi_ssid` e `wifi_bssid`.

Consulte [Estado do Wi-Fi](/configuration/shared/wifi-state/).

**4**:

Devido a dificuldades de manutenção, é preciso ter pelo menos o Go 1.24 para compilar o sing-box 1.13.0.

**5**:

Devido a dificuldades de manutenção, o sing-box 1.13.0 será a última versão compatível com Android 5.0 e apenas em uma compilação legada separada (com o sufixo `-legacy-android-5`).

Para os binários independentes, a versão mínima do Android passou a ser a 6.0, pois o Termux requer Android 7.0 ou posterior.

#### 1.12.14

* Correções e melhorias

#### 1.13.0-alpha.33

* Correções e melhorias

#### 1.13.0-alpha.32

* Remoção da opção `certificate_public_key_sha256` da saída NaiveProxy **1**
* Correções e melhorias

**1**:

Os certificados autoassinados alteram significativamente o comportamento do tráfego, o que compromete o objetivo do NaiveProxy de resistir à análise de tráfego. Por isso e pelos custos de manutenção, não se justifica manter o suporte a `certificate_public_key_sha256`, opção criada para simplificar o uso de certificados autoassinados.

#### 1.13.0-alpha.31

* Suporte a QUIC na saída NaiveProxy **1**
* Nova opção de controle de congestionamento QUIC no NaiveProxy **2**
* Correções e melhorias

**1**:

A saída NaiveProxy agora oferece suporte a QUIC.

Consulte [Saída NaiveProxy](/configuration/outbound/naive/#quic).

**2**:

A entrada e a saída NaiveProxy agora permitem configurar os algoritmos de controle de congestionamento QUIC, incluindo BBR e BBRv2.

Consulte [Entrada NaiveProxy](/configuration/inbound/naive/#quic_congestion_control) e [Saída NaiveProxy](/configuration/outbound/naive/#quic_congestion_control).

#### 1.13.0-alpha.30

* Suporte a ECH na saída NaiveProxy **1**
* Nova opção `tls.ech.query_server_name` **2**
* Correção da saída NaiveProxy no Windows **3**
* Novo serviço OpenAI Codex Multiplexer **4**
* Correções e melhorias

**1**:

Consulte [Saída NaiveProxy](/configuration/outbound/naive/#tls).

**2**:

Consulte [TLS](/configuration/shared/tls/#query_server_name).

**3**:

Cada versão para Windows agora inclui `libcronet.dll`. Confira se esse arquivo está no mesmo diretório que `sing-box.exe` ou em um diretório listado em `PATH`.

**4**:

Consulte [OCM](/configuration/service/ocm).

#### 1.13.0-alpha.29

* Suporte a UDP sobre TCP na saída NaiveProxy **1**
* Correções e melhorias

**1**:

Consulte [Saída NaiveProxy](/configuration/outbound/naive/#udp_over_tcp).

#### 1.13.0-alpha.28

* Nova saída NaiveProxy **1**
* Novas opções `disable_tcp_keep_alive`, `tcp_keep_alive` e `tcp_keep_alive_interval` nos campos de discagem **2**
* Redução do intervalo inicial padrão do keep-alive TCP de 10 para 5 minutos
* Atualização de quic-go para v0.57.1
* Correções e melhorias

**1**:

Disponível apenas nas plataformas Apple, no Android, no Windows e em algumas arquiteturas Linux.

Consulte [Saída NaiveProxy](/configuration/outbound/naive/).

**2**:

Consulte [Campos de discagem](/configuration/shared/dial/#tcp_keep_alive).

* __Infelizmente, por motivos não técnicos, no momento não podemos obter a notarização da versão independente do cliente para macOS. Como as extensões do sistema precisam de assinaturas para funcionar, tivemos de suspender temporariamente a distribuição dessa versão.__

__Planejamos resolver o problema de publicação na App Store e lançar um novo cliente de desktop independente. Até lá, apenas os clientes do TestFlight estarão disponíveis (a menos que você participe do Apple Developer Program e compile o cliente a partir do código-fonte).__

#### 1.12.13

* Correção da entrada Naive
* Correções e melhorias

__Infelizmente, por motivos não técnicos, no momento não podemos obter a notarização da versão independente do cliente para macOS. Como as extensões do sistema precisam de assinaturas para funcionar, tivemos de suspender temporariamente a distribuição dessa versão.__

__Planejamos resolver o problema de publicação na App Store e lançar um novo cliente de desktop independente. Até lá, apenas os clientes do TestFlight estarão disponíveis (a menos que você participe do Apple Developer Program e compile o cliente a partir do código-fonte).__

#### 1.12.12

* Correções e melhorias

#### 1.13.0-alpha.26

* Atualização de quic-go para v0.55.0
* Correção de vazamento de memória no Hysteria2
* Correções e melhorias

#### 1.12.11

* Correções e melhorias

#### 1.13.0-alpha.24

* Novo serviço Claude Code Multiplexer **1**
* Correções e melhorias

**1**:

O serviço CCM (Claude Code Multiplexer) permite acessar remotamente sua assinatura local do Claude Code com tokens personalizados, sem necessidade de autenticação OAuth nos clientes remotos.

Consulte [CCM](/configuration/service/ccm).

#### 1.13.0-alpha.23

* Correção da compatibilidade com MPTCP **1**
* Correções e melhorias

**1**:

`auto_redirect` agora rejeita conexões MPTCP por padrão para corrigir problemas de compatibilidade, mas você pode usar a nova opção `exclude_mptcp` para que essas conexões não passem pelo sing-box.

Consulte [TUN](/configuration/inbound/tun/#exclude_mptcp).

#### 1.13.0-alpha.22

* Atualização de uTLS para v1.8.1 **1**
* Correções e melhorias

**1**:

Esta atualização corrige um problema crítico que podia permitir a detecção das assinaturas simuladas do Chrome. Consulte <https://github.com/refraction-networking/utls/pull/375>.

#### 1.12.10

* Atualização de uTLS para v1.8.1 **1**
* Correções e melhorias

**1**:

Esta atualização corrige um problema crítico que podia permitir a detecção das assinaturas simuladas do Chrome. Consulte <https://github.com/refraction-networking/utls/pull/375>.

#### 1.13.0-alpha.21

* Correção da falta de suporte a mTLS nas opções do cliente **1**
* Correções e melhorias

Consulte [TLS](/configuration/shared/tls/).

#### 1.12.9

* Correções e melhorias

#### 1.13.0-alpha.16

* Novas opções de TLS para preferências de curvas, fixação do SHA-256 da chave pública e mTLS **1**
* Correções e melhorias

Consulte [TLS](/configuration/shared/tls/).

#### 1.13.0-alpha.15

* Atualização de quic-go para v0.54.0
* Atualização de gVisor para v20250811
* Atualização de Tailscale para v1.86.5
* Correções e melhorias

#### 1.12.8

* Correções e melhorias

#### 1.13.0-alpha.11

* Correções e melhorias

#### 1.12.5

* Correções e melhorias

#### 1.13.0-alpha.10

* Melhorias no suporte a kTLS **1**
* Correções e melhorias

**1**:

O kTLS agora é compatível com implementações personalizadas de TLS, exceto o uTLS.

#### 1.12.4

* Correções e melhorias

#### 1.12.3

* Correções e melhorias

#### 1.12.2

* Correções e melhorias

#### 1.12.1

* Correções e melhorias

#### 1.12.0

* Refatoração dos servidores DNS **1**
* Novas opções de resolvedor de domínio**2**
* Suporte à fragmentação de TLS e de registros TLS nas opções de rota e de TLS de saída **3**
* Novas opções de certificados **4**
* Novo endpoint e servidor DNS do Tailscale **5**
* Fim do suporte a go1.22 **6**
* Novo protocolo AnyTLS **7**
* Migração para a implementação de ECH da biblioteca padrão **8**
* Novo detector de NTP **9**
* Suporte a caracteres curinga no SNI da entrada ShadowTLS **10**
* Melhorias em `auto_redirect` **11**
* Novas opções de controle para sockets de escuta **12**
* Novo serviço DERP **13**
* Novo serviço e servidor DNS Resolved **14**
* Novo serviço SSM API **15**
* Suporte a endereços de loopback no TUN **16**
* Melhorias no desempenho do TUN nas plataformas Apple **17**
* Atualização de quic-go para v0.52.0
* Atualização de gVisor para 20250319.0
* Atualização sobre a situação dos clientes gráficos nas lojas **18**

**1**:

Os servidores DNS foram refatorados para melhorar o desempenho e a escalabilidade.

Consulte [Servidor DNS](/configuration/dns/server/).

Para fazer a migração, consulte [Migrar para os novos formatos de servidor DNS](/migration/#migrar-para-os-novos-formatos-de-servidor-dns-migrate-to-new-dns-server-formats).

A compatibilidade com os formatos antigos será removida no sing-box 1.14.0.

**2**:

As regras de DNS legadas com `outbound` estão obsoletas e podem ser substituídas pela nova opção `domain_resolver`.

Consulte [Campos de discagem](/configuration/shared/dial/#domain_resolver) e [Roteamento](/configuration/route/#default_domain_resolver).

Para fazer a migração, consulte [Migrar itens de saída das regras de DNS para o resolvedor de domínio](/migration/#migrar-itens-outbound-de-regras-de-dns-para-o-resolvedor-de-domínio-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

Consulte [Ação de roteamento](/configuration/route/rule_action/#tls_fragment) e [TLS](/configuration/shared/tls/).

**4**:

As novas opções de certificados permitem gerenciar a lista padrão de certificados X.509 de autoridades certificadoras confiáveis.

Na lista de certificados do sistema, corrigimos um problema que impedia o Go de ler corretamente os certificados confiáveis do Android.

Você também pode usar a Mozilla Included List ou adicionar certificados confiáveis por conta própria.

Consulte [Certificado](/configuration/certificate/).

**5**:

Consulte [Tailscale](/configuration/endpoint/tailscale/).

**6**:

Devido a dificuldades de manutenção, é preciso ter pelo menos o Go 1.23 para compilar o sing-box 1.12.0.

Para os usuários do Windows 7, os binários legados continuam a ser compilados com Go 1.23 e correções de [MetaCubeX/go](https://github.com/MetaCubeX/go).

**7**:

O novo protocolo AnyTLS promete atenuar as características que identificam o tráfego de proxy TLS e inclui um novo esquema de multiplexação.

Consulte [Entrada AnyTLS](/configuration/inbound/anytls/) e [Saída AnyTLS](/configuration/outbound/anytls/).

**8**:

Consulte [TLS](/configuration/shared/tls).

A tag de build `with_ech` deixou de ser necessária e foi removida.

**9**:

Consulte [Detecção de protocolo](/configuration/route/sniff/).

**10**:

Consulte [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

**11**:

`auto_redirect` agora corrige problemas de compatibilidade entre o TUN e as redes bridge do Docker. Consulte [TUN](/configuration/inbound/tun/#auto_redirect).

**12**:

Agora você pode definir `bind_interface`, `routing_mark` e `reuse_addr` nos campos de escuta.

Consulte [Campos de escuta](/configuration/shared/listen/).

**13**:

O serviço DERP é um servidor DERP do Tailscale, semelhante ao [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Consulte [Serviço DERP](/configuration/service/derp/).

**14**:

O serviço Resolved simula o serviço D-Bus do systemd-resolved para receber configurações de DNS de outros programas (por exemplo, o NetworkManager) e fornecer resolução de DNS.

Consulte [Serviço Resolved](/configuration/service/resolved/) e [Servidor DNS Resolved](/configuration/dns/server/resolved/).

**15**:

O serviço SSM API é um servidor de API RESTful para gerenciar servidores Shadowsocks.

Consulte [Serviço SSM API](/configuration/service/ssm-api/).

**16**:

O TUN agora implementa o StosVPN do SideStore.

Consulte [TUN](/configuration/inbound/tun/#loopback_address).

**17**:

Melhoramos significativamente o desempenho da entrada TUN nas plataformas Apple, em especial na pilha gVisor.

Os dados a seguir foram obtidos em testes com [tun_bench](https://github.com/SagerNet/sing-box/blob/dev-next/cmd/internal/tun_bench/main.go) em um MacBook Pro com chip M4.

| Versão | Pilha | MTU | Envio | Recebimento |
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

Continuamos com dificuldades para atualizar os aplicativos do sing-box na App Store e na Play Store. Consideramos que não será possível recuperá-los até que sejam reescritos e reenviados. Por isso, após esta versão, só repetiremos este aviso se houver novidades.

### 1.11.15

* Correções e melhorias

_No momento, não podemos atualizar os aplicativos do sing-box na App Store porque o revisor concluiu por engano que violamos as regras (os usuários do TestFlight não são afetados)._

#### 1.12.0-beta.32

* Melhorias no desempenho do TUN nas plataformas Apple **1**
* Correções e melhorias

**1**:

Melhoramos significativamente o desempenho da entrada TUN nas plataformas Apple, em especial na pilha gVisor.

### 1.11.14

* Correções e melhorias

_No momento, não podemos atualizar os aplicativos do sing-box na App Store porque o revisor concluiu por engano que violamos as regras (os usuários do TestFlight não são afetados)._

#### 1.12.0-beta.24

* Possibilidade de ativar `tls_fragment` e `tls_record_fragment` ao mesmo tempo **1**
* Novas opções de fragmentação também na configuração do cliente TLS **2**
* Correções e melhorias

**1**:

Apenas para depuração. Recomendamos desativar a opção se a fragmentação de registros funcionar.

Consulte [Ação de roteamento](/configuration/route/rule_action/#tls_fragment).

**2**:

Consulte [TLS](/configuration/shared/tls/).

#### 1.12.0-beta.23

* Suporte a endereços de loopback no TUN **1**
* Suporte a cache no ssm-api **2**
* Correções e melhorias

**1**:

O TUN agora implementa o StosVPN do SideStore.

Consulte [TUN](/configuration/inbound/tun/#loopback_address).

**2**:

Consulte [Serviço SSM API](/configuration/service/ssm-api/#cache_path).

#### 1.12.0-beta.21

* Correção da ausência da opção `home` no serviço DERP **1**
* Correções e melhorias

**1**:

Agora você pode escolher o que aparece na página inicial do DERP, como com a flag `-home` do derper.

Consulte [DERP](/configuration/service/derp/#home).

### 1.11.13

* Correções e melhorias

_No momento, não podemos atualizar os aplicativos do sing-box na App Store porque o revisor concluiu por engano que violamos as regras (os usuários do TestFlight não são afetados)._

#### 1.12.0-beta.17

* Atualização de quic-go para v0.52.0
* Correções e melhorias

#### 1.12.0-beta.15

* Novo serviço DERP **1**
* Novo serviço e servidor DNS Resolved **2**
* Novo serviço SSM API **3**
* Correções e melhorias

**1**:

O serviço DERP é um servidor DERP do Tailscale, semelhante ao [derper](https://pkg.go.dev/tailscale.com/cmd/derper).

Consulte [Serviço DERP](/configuration/service/derp/).

**2**:

O serviço Resolved simula o serviço D-Bus do systemd-resolved para receber configurações de DNS de outros programas (por exemplo, o NetworkManager) e fornecer resolução de DNS.

Consulte [Serviço Resolved](/configuration/service/resolved/) e [Servidor DNS Resolved](/configuration/dns/server/resolved/).

**3**:

O serviço SSM API é um servidor de API RESTful para gerenciar servidores Shadowsocks.

Consulte [Serviço SSM API](/configuration/service/ssm-api/).

### 1.11.11

* Correções e melhorias

_No momento, não podemos atualizar os aplicativos do sing-box na App Store porque o revisor concluiu por engano que violamos as regras (os usuários do TestFlight não são afetados)._

#### 1.12.0-beta.13

* Novas opções de rota para fragmentação de registros TLS **1**
* Inclusão da opção `accept_routes` que faltava no Tailscale **2**
* Correções e melhorias

**1**:

Consulte [Ação de roteamento](/configuration/route/rule_action/#tls_record_fragment).

**2**:

Consulte [Tailscale](/configuration/endpoint/tailscale/#accept_routes).

#### 1.12.0-beta.10

* Novas opções de controle para sockets de escuta **1**
* Correções e melhorias

**1**:

Agora você pode definir `bind_interface`, `routing_mark` e `reuse_addr` nos campos de escuta.

Consulte [Campos de escuta](/configuration/shared/listen/).

### 1.11.10

* Reversão da obsolescência da saída `block` **1**
* Correções e melhorias

**1**:

Como ainda não temos uma alternativa ao uso da saída `block` em seletores, decidimos deixar de considerar a saída `block` obsoleta até haver uma alternativa.

_No momento, não podemos atualizar os aplicativos do sing-box na App Store porque o revisor concluiu por engano que violamos as regras (os usuários do TestFlight não são afetados)._

#### 1.12.0-beta.9

* Atualização de quic-go para v0.51.0
* Correções e melhorias

### 1.11.9

* Correções e melhorias

_No momento, não podemos atualizar os aplicativos do sing-box na App Store porque o revisor concluiu por engano que violamos as regras (os usuários do TestFlight não são afetados)._

#### 1.12.0-beta.5

* Correções e melhorias

### 1.11.8

* Melhorias em `auto_redirect` **1**
* Correções e melhorias

**1**:

`auto_redirect` agora corrige problemas de compatibilidade entre o TUN e as redes bridge do Docker. Consulte [TUN](/configuration/inbound/tun/#auto_redirect).

_No momento, não podemos atualizar os aplicativos do sing-box na App Store porque o revisor concluiu por engano que violamos as regras (os usuários do TestFlight não são afetados)._

#### 1.12.0-beta.3

* Correções e melhorias

### 1.11.7

* Correções e melhorias

_No momento, não podemos atualizar os aplicativos do sing-box na App Store porque o revisor concluiu por engano que violamos as regras (os usuários do TestFlight não são afetados)._

#### 1.12.0-beta.1

* Correções e melhorias

**1**:

`auto_redirect` agora corrige problemas de compatibilidade entre o TUN e as redes bridge do Docker. Consulte [TUN](/configuration/inbound/tun/#auto_redirect).

### 1.11.6

* Correções e melhorias

_No momento, não podemos atualizar os aplicativos do sing-box na App Store porque o revisor concluiu por engano que violamos as regras (os usuários do TestFlight não são afetados)._

#### 1.12.0-alpha.19

* Atualização de gVisor para 20250319.0
* Correções e melhorias

#### 1.12.0-alpha.18

* Suporte a caracteres curinga no SNI da entrada ShadowTLS **1**
* Correções e melhorias

**1**:

Consulte [ShadowTLS](/configuration/inbound/shadowtls/#wildcard_sni).

#### 1.12.0-alpha.17

* Novo detector de NTP **1**
* Correções e melhorias

**1**:

Consulte [Detecção de protocolo](/configuration/route/sniff/).

#### 1.12.0-alpha.16

* Alteração do comportamento de `domain_resolver` **1**
* Correções e melhorias

**1**:

Quando há apenas um servidor DNS configurado, agora é opcional definir `route.default_domain_resolver` ou `outbound.domain_resolver`.

Consulte [Campos de discagem](/configuration/shared/dial/#domain_resolver).

### 1.11.5

* Correções e melhorias

_No momento, não podemos atualizar os aplicativos do sing-box na App Store porque o revisor concluiu por engano que violamos as regras (os usuários do TestFlight não são afetados)._

#### 1.12.0-alpha.13

* Conversão do servidor DNS `predefined` em uma ação de regra de DNS **1**
* Correções e melhorias

**1**:

Consulte [Ação de regra de DNS](/configuration/dns/rule_action/#predefined).

### 1.11.4

* Correções e melhorias

#### 1.12.0-alpha.11

* Correções e melhorias

#### 1.12.0-alpha.10

* Novo protocolo AnyTLS **1**
* Melhorias na ação de roteamento `resolve` **2**
* Migração para a implementação de ECH da biblioteca padrão **3**
* Correções e melhorias

**1**:

O novo protocolo AnyTLS promete atenuar as características que identificam o tráfego de proxy TLS e inclui um novo esquema de multiplexação.

Consulte [Entrada AnyTLS](/configuration/inbound/anytls/) e [Saída AnyTLS](/configuration/outbound/anytls/).

**2**:

A ação de roteamento `resolve` agora aceita `disable_cache` e outras opções, como nas ações de roteamento de DNS. Consulte [Ação de roteamento](/configuration/route/rule_action).

**3**:

Consulte [TLS](/configuration/shared/tls).

A tag de build `with_ech` deixou de ser necessária e foi removida.

#### 1.12.0-alpha.7

* Novo servidor DNS do Tailscale **1**
* Correções e melhorias

**1**:

Consulte [Tailscale](/configuration/dns/server/tailscale/).

#### 1.12.0-alpha.6

* Novo endpoint Tailscale **1**
* Fim do suporte a go1.22 **2**
* Correções e melhorias

**1**:

Consulte [Tailscale](/configuration/endpoint/tailscale/).

**2**:

Devido a dificuldades de manutenção, é preciso ter pelo menos o Go 1.23 para compilar o sing-box 1.12.0.

Para os usuários do Windows 7, os binários legados continuam a ser compilados com Go 1.23 e correções de [MetaCubeX/go](https://github.com/MetaCubeX/go).

### 1.11.3

* Correções e melhorias

_Esta versão substitui a 1.11.2, pois um erro no processo de integração contínua levou à publicação de binários incorretos._

#### 1.12.0-alpha.5

* Correções e melhorias

### 1.11.1

* Correções e melhorias

#### 1.12.0-alpha.2

* Atualização de quic-go para v0.49.0
* Correções e melhorias

#### 1.12.0-alpha.1

* Refatoração dos servidores DNS **1**
* Novas opções de resolvedor de domínio**2**
* Novas opções de rota para fragmentação de TLS **3**
* Novas opções de certificados **4**

**1**:

Os servidores DNS foram refatorados para melhorar o desempenho e a escalabilidade.

Consulte [Servidor DNS](/configuration/dns/server/).

Para fazer a migração, consulte [Migrar para os novos formatos de servidor DNS](/migration/#migrar-para-os-novos-formatos-de-servidor-dns-migrate-to-new-dns-server-formats).

A compatibilidade com os formatos antigos será removida no sing-box 1.14.0.

**2**:

As regras de DNS legadas com `outbound` estão obsoletas e podem ser substituídas pela nova opção `domain_resolver`.

Consulte [Campos de discagem](/configuration/shared/dial/#domain_resolver) e [Roteamento](/configuration/route/#default_domain_resolver).

Para fazer a migração, consulte [Migrar itens de saída das regras de DNS para o resolvedor de domínio](/migration/#migrar-itens-outbound-de-regras-de-dns-para-o-resolvedor-de-domínio-migrate-outbound-dns-rule-items-to-domain-resolver).

**3**:

As novas opções de rota para fragmentação de TLS permitem fragmentar handshakes TLS para contornar firewalls.

Esse recurso se destina a contornar firewalls simples baseados na **correspondência de pacotes em texto simples** e não deve ser usado para contornar censura real.

Como o desempenho não foi uma prioridade no projeto desse recurso, aplique-o apenas aos nomes de servidor que você sabe que estão bloqueados, evitando aplicá-lo a todas as conexões.

Consulte [Ação de roteamento](/configuration/route/rule_action/#tls_fragment).

**4**:

As novas opções de certificados permitem gerenciar a lista padrão de certificados X.509 de autoridades certificadoras confiáveis.

Na lista de certificados do sistema, corrigimos um problema que impedia o Go de ler corretamente os certificados confiáveis do Android.

Você também pode usar a Mozilla Included List ou adicionar certificados confiáveis por conta própria.

Consulte [Certificado](/configuration/certificate/).

### 1.11.0

Principais alterações desde a versão 1.10

* Introdução das ações de regra **1**
* Melhorias na compatibilidade do TUN **3**
* Integração das opções de rota nas ações de roteamento **4**
* Novos itens de regra `network_type`, `network_is_expensive` e `network_is_constrainted` **5**
* Suporte a conexões por várias redes **6**
* Nova opção de DNS `cache_capacity` **7**
* Novas opções de rota `override_address` e `override_port` **8**
* Conversão da saída WireGuard em endpoint **9**
* Suporte a GSO de UDP no WireGuard
* GSO adaptativo **10**
* Nova opção de rota para o tempo limite de UDP **11**
* Mais opções de disfarce no Hysteria2 **12**
* Novo comando `rule-set merge`
* Suporte à alternância de portas no Hysteria2 **13**
* Alteração do comportamento de `ignore_client_bandwidth` no Hysteria2 **14**

**1**:

As novas ações de regra substituem os campos legados de entrada e os campos especiais de saída e podem ser usadas na pré-correspondência **2**.

Consulte [Regra](/configuration/route/rule/), [Ação de regra](/configuration/route/rule_action/), [Regra de DNS](/configuration/dns/rule/) e [Ação de regra de DNS](/configuration/dns/rule_action/).

Para fazer a migração, consulte [Migrar saídas especiais legadas para ações de regra](/migration/#migrar-saídas-especiais-legadas-para-ações-de-regra-migrate-legacy-special-outbounds-to-rule-actions), [Migrar campos legados de entrada para ações de regra](/migration/#migrar-campos-legados-de-entrada-para-ações-de-regra-migrate-legacy-inbound-fields-to-rule-actions) e [Migrar opções legadas de roteamento de DNS para ações de regra](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Semelhante à pré-correspondência do Surge.

Em particular, as novas ações de regra permitem rejeitar conexões antes de estabelecê-las, com TCP RST para conexões TCP e ICMP de porta inacessível para pacotes UDP. Isso melhora a compatibilidade do TUN.

Consulte [Ação de regra](/configuration/route/rule_action/).

**3**:

Com a pilha TUN `gvisor` ativada, mesmo que a solicitação passe pelo roteamento, se a conexão de saída falhar, não é preciso estabelecer a conexão de entrada e a resposta é um TCP RST.

**4**:

As opções de rota nas ações de roteamento de DNS não serão mais consideradas obsoletas. Consulte [Ação de roteamento de DNS](/configuration/dns/rule_action/).

Agora também é possível configurar `udp_disable_domain_unmapping` e `udp_connect` na ação de roteamento. Consulte [Ação de roteamento](/configuration/route/rule_action/).

**5**:

Nos clientes gráficos, os novos itens de regra de roteamento permitem verificar o tipo de rede (Wi-Fi, celular etc.), se a rede tem custo elevado e se o Modo de Economia de Dados está ativado.

Consulte [Regra de roteamento](/configuration/route/rule/), [Regra de roteamento de DNS](/configuration/dns/rule/) e [Regra headless](/configuration/rule-set/headless-rule/).

**6**:

Semelhante à estratégia do Surge.

As novas opções permitem se conectar por várias interfaces de rede, dar preferência a um tipo de interface ou usar apenas esse tipo e definir um tempo limite para recorrer a outras interfaces.

Consulte [Campos de discagem](/configuration/shared/dial/#network_strategy), [Ação de regra](/configuration/route/rule_action/#network_strategy) e [Roteamento](/configuration/route/#default_network_strategy).

**7**:

Consulte [DNS](/configuration/dns/#cache_capacity).

**8**:

Consulte [Ação de regra](/configuration/route/rule_action/#override_address) e [Migrar campos de substituição de destino para opções de rota](/migration/#migrar-campos-de-substituição-de-destino-para-opções-de-rota-migrate-destination-override-fields-to-route-options).

**9**:

O novo endpoint WireGuard reúne recursos de entrada e saída. A saída antiga será removida no sing-box 1.13.0.

Consulte [Endpoint](/configuration/endpoint/), [Endpoint WireGuard](/configuration/endpoint/wireguard/) e [Migrar campos da saída WireGuard para opções de rota](/migration/#migrar-a-saída-wireguard-para-endpoint-migrate-wireguard-outbound-to-endpoint).

**10**:

Na saída e no endpoint WireGuard, o GSO será ativado automaticamente quando disponível. Consulte [Saída WireGuard](/configuration/outbound/wireguard/#gso).

O GSO foi removido do TUN. Consulte [Recursos obsoletos](/deprecated/#opção-gso-no-tun-gso-option-in-tun).

**11**:

Consulte [Ação de regra](/configuration/route/rule_action/#udp_timeout).

**12**:

Consulte [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

**13**:

Consulte [Hysteria2](/configuration/outbound/hysteria2/).

**14**:

Quando `up_mbps` e `down_mbps` estão definidos, `ignore_client_bandwidth` passa a impedir que os clientes usem o controle de congestionamento BBR.

### 1.10.7

* Correções e melhorias

#### 1.11.0-beta.20

* Alteração do comportamento de `ignore_client_bandwidth` no Hysteria2 **1**
* Correções e melhorias

**1**:

Quando `up_mbps` e `down_mbps` estão definidos, `ignore_client_bandwidth` passa a impedir que os clientes usem o controle de congestionamento BBR.

Consulte [Hysteria2](/configuration/inbound/hysteria2/#ignore_client_bandwidth).

#### 1.11.0-beta.17

* Suporte à alternância de portas no Hysteria2 **1**
* Correções e melhorias

**1**:

Consulte [Hysteria2](/configuration/outbound/hysteria2/).

#### 1.11.0-beta.14

* Possibilidade de adicionar conjuntos de endereços de rota ou de exclusão às rotas **1**
* Correções e melhorias

**1**:

Quando `auto_redirect` não está ativado, `route[_exclude]_address_set` é adicionado diretamente às rotas do TUN (equivalente a `route[_exclude]_address`).

Esse recurso **não funciona no cliente gráfico para Android** porque o VpnService do Android não consegue lidar com um grande número de rotas (DeadSystemException). Funciona normalmente em todos os clientes de linha de comando e nas plataformas Apple.

Consulte [route_address_set](/configuration/inbound/tun/#route_address_set) e [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.11.0-beta.12

* Novo comando `rule-set merge`
* Correções e melhorias

#### 1.11.0-beta.3

* Mais opções de disfarce no Hysteria2 **1**
* Correções e melhorias

**1**:

Consulte [Hysteria2](/configuration/inbound/hysteria2/#masquerade).

#### 1.11.0-alpha.25

* Atualização de quic-go para v0.48.2
* Correções e melhorias

#### 1.11.0-alpha.22

* Nova opção de rota para o tempo limite de UDP **1**
* Correções e melhorias

**1**:

Consulte [Ação de regra](/configuration/route/rule_action/#udp_timeout).

#### 1.11.0-alpha.20

* Suporte a GSO de UDP no WireGuard
* GSO adaptativo **1**

**1**:

Na saída e no endpoint WireGuard, o GSO será ativado automaticamente quando disponível. Consulte [Saída WireGuard](/configuration/outbound/wireguard/#gso).

O GSO foi removido do TUN. Consulte [Recursos obsoletos](/deprecated/#opção-gso-no-tun-gso-option-in-tun).

#### 1.11.0-alpha.19

* Conversão da saída WireGuard em endpoint **1**
* Correções e melhorias

**1**:

O novo endpoint WireGuard reúne recursos de entrada e saída. A saída antiga será removida no sing-box 1.13.0.

Consulte [Endpoint](/configuration/endpoint/), [Endpoint WireGuard](/configuration/endpoint/wireguard/) e [Migrar campos da saída WireGuard para opções de rota](/migration/#migrar-a-saída-wireguard-para-endpoint-migrate-wireguard-outbound-to-endpoint).

### 1.10.2

* Novos avisos de obsolescência
* Correção do proxy de conexões WebSocket nas entradas HTTP e mixed
* Correções e melhorias

#### 1.11.0-alpha.18

* Correções e melhorias

#### 1.11.0-alpha.16

* Nova opção de DNS `cache_capacity` **1**
* Novas opções de rota `override_address` e `override_port` **2**
* Correções e melhorias

**1**:

Consulte [DNS](/configuration/dns/#cache_capacity).

**2**:

Consulte [Ação de regra](/configuration/route/rule_action/#override_address) e [Migrar campos de substituição de destino para opções de rota](/migration/#migrar-campos-de-substituição-de-destino-para-opções-de-rota-migrate-destination-override-fields-to-route-options).

#### 1.11.0-alpha.15

* Melhorias nas conexões por várias redes **1**
* Correções e melhorias

**1**:

As novas opções permitem configurar a estratégia de rede de forma flexível.

Consulte [Campos de discagem](/configuration/shared/dial/#network_strategy), [Ação de regra](/configuration/route/rule_action/#network_strategy) e [Roteamento](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.14

* Suporte a conexões por várias redes **1**
* Correções e melhorias

**1**:

Semelhante à estratégia do Surge.

As novas opções permitem se conectar por várias interfaces de rede, dar preferência a um tipo de interface ou usar apenas esse tipo e definir um tempo limite para recorrer a outras interfaces.

Consulte [Campos de discagem](/configuration/shared/dial/#network_strategy), [Ação de regra](/configuration/route/rule_action/#network_strategy) e [Roteamento](/configuration/route/#default_network_strategy).

#### 1.11.0-alpha.13

* Correções e melhorias

#### 1.11.0-alpha.12

* Integração das opções de rota nas ações de roteamento **1**
* Novos itens de regra `network_type`, `network_is_expensive` e `network_is_constrainted` **2**
* Correções e melhorias

**1**:

As opções de rota nas ações de roteamento de DNS não serão mais consideradas obsoletas. Consulte [Ação de roteamento de DNS](/configuration/dns/rule_action/).

Agora também é possível configurar `udp_disable_domain_unmapping` e `udp_connect` na ação de roteamento. Consulte [Ação de roteamento](/configuration/route/rule_action/).

**2**:

Nos clientes gráficos, os novos itens de regra de roteamento permitem verificar o tipo de rede (Wi-Fi, celular etc.), se a rede tem custo elevado e se o Modo de Economia de Dados está ativado.

Consulte [Regra de roteamento](/configuration/route/rule/), [Regra de roteamento de DNS](/configuration/dns/rule/) e [Regra headless](/configuration/rule-set/headless-rule/).

#### 1.11.0-alpha.9

* Melhorias na compatibilidade do TUN **1**
* Correções e melhorias

**1**:

Com a pilha TUN `gvisor` ativada, mesmo que a solicitação passe pelo roteamento, se a conexão de saída falhar, não é preciso estabelecer a conexão de entrada e a resposta é um TCP RST.

#### 1.11.0-alpha.7

* Introdução das ações de regra **1**

**1**:

As novas ações de regra substituem os campos legados de entrada e os campos especiais de saída e podem ser usadas na pré-correspondência **2**.

Consulte [Regra](/configuration/route/rule/), [Ação de regra](/configuration/route/rule_action/), [Regra de DNS](/configuration/dns/rule/) e [Ação de regra de DNS](/configuration/dns/rule_action/).

Para fazer a migração, consulte [Migrar saídas especiais legadas para ações de regra](/migration/#migrar-saídas-especiais-legadas-para-ações-de-regra-migrate-legacy-special-outbounds-to-rule-actions), [Migrar campos legados de entrada para ações de regra](/migration/#migrar-campos-legados-de-entrada-para-ações-de-regra-migrate-legacy-inbound-fields-to-rule-actions) e [Migrar opções legadas de roteamento de DNS para ações de regra](https://github.com/SagerNet/sing-box/blob/05ea0ca00effea4a8e58acdc6c239e153218acfe/docs/migration.md#migrate-legacy-dns-route-options-to-rule-actions).

**2**:

Semelhante à pré-correspondência do Surge.

Em particular, as novas ações de regra permitem rejeitar conexões antes de estabelecê-las, com TCP RST para conexões TCP e ICMP de porta inacessível para pacotes UDP. Isso melhora a compatibilidade do TUN.

Consulte [Ação de regra](/configuration/route/rule_action/).

#### 1.11.0-alpha.6

* Atualização de quic-go para v0.48.1
* Correção da configuração do gateway do TUN
* Correções e melhorias

#### 1.11.0-alpha.2

* Novos avisos sobre o uso de recursos obsoletos
* Correções e melhorias

#### 1.11.0-alpha.1

* Atualização de quic-go para v0.48.0
* Correções e melhorias

### 1.10.1

* Correções e melhorias

### 1.10.0

Principais alterações desde a versão 1.9

* Introdução do redirecionamento automático **1**
* Suporte ao AdGuard DNS Filter **2**
* Mesclagem dos campos de endereço do TUN **3**
* Novas opções de personalização para `auto-route` e `auto-redirect` **4**
* Fim do suporte a go1.18 e go1.19 **5**
* Suporte a vírgulas finais na configuração JSON
* Melhorias nos detectores de protocolos **6**
* Novo tipo `inline` de conjunto de regras **7**
* Novas opções de controle de acesso para a Clash API **8**
* Novo item `rule_set_ip_cidr_accept_empty` para regras de filtro de endereço de DNS **9**
* Suporte ao recarregamento automático de conjuntos de regras locais
* Atualização do uso de fsnotify **10**
* Suporte a endereços IP no comando `rule-set match`
* Novo comando `rule-set decompile`
* Novo item de regra `process_path_regex`
* Atualização de uTLS para v1.6.7 **11**
* Otimização do uso de memória dos conjuntos de regras **12**

**1**:

O novo recurso de redirecionamento automático permite que o TUN configure automaticamente o redirecionamento de conexões para melhorar o desempenho do proxy.

Com o redirecionamento automático ativado, as novas opções de conjuntos de endereços de rota permitem configurar automaticamente no firewall as regras CIDR de IP de destino de um conjunto de regras especificado.

Os destinos especificados ou não especificados podem deixar de passar pelas rotas do sing-box para melhorar o desempenho (por exemplo, manter a aceleração por hardware do tráfego direto no roteador).

Consulte [TUN](/configuration/inbound/tun).

**2**:

O novo recurso permite usar listas do AdGuard DNS Filter no sing-box sem o AdGuard Home.

Consulte [AdGuard DNS Filter](/configuration/rule-set/adguard/).

**3**:

Consulte [Migração](/migration/#mesclagem-dos-campos-de-endereço-do-tun-tun-address-fields-are-merged).

**4**:

Consulte [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) e [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

**5**:

Devido a dificuldades de manutenção, é preciso ter pelo menos o Go 1.20 para compilar o sing-box 1.10.0.

**6**:

Novos detectores de BitTorrent, DTLS, RDP e SSH.

O detector de QUIC agora consegue extrair corretamente o nome do servidor das solicitações do Chromium e identificar clientes QUIC comuns, como Chromium, Safari, Firefox e quic-go (inclusive uquic disfarçado de Chrome).

**7**:

O novo tipo inline de [conjunto de regras](/configuration/rule-set/), que também passa a ser o padrão, permite escrever regras headless diretamente, sem criar um arquivo de conjunto de regras.

**8**:

Com as novas opções de controle de acesso, você pode permitir que os painéis do Clash acessem a Clash API na rede local e limitar manualmente quais sites podem acessar a API, em vez de permitir o acesso a todos.

Consulte [Clash API](/configuration/experimental/clash-api/).

**9**:

Consulte [Regra de DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

**10**:

O sing-box agora usa o fsnotify corretamente e não interrompe o monitoramento se o arquivo de destino for excluído ou recriado por renomeação (por exemplo, `mv`).

Isso afeta todas as opções de caminho que permitem recarregamento, incluindo `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` e `rule_set.path`.

**11**:

Algumas assinaturas antigas do Chrome foram removidas. Nesses casos, será usada a assinatura chrome. Consulte [uTLS](/configuration/shared/tls#utls).

**12**:

Consulte [Formato de origem](/configuration/rule-set/source-format/#version).

### 1.9.7

* Correções e melhorias

#### 1.10.0-beta.11

* Atualização de uTLS para v1.6.7 **1**

**1**:

Algumas assinaturas antigas do Chrome foram removidas. Nesses casos, será usada a assinatura chrome. Consulte [uTLS](/configuration/shared/tls#utls).

#### 1.10.0-beta.10

* Novo item de regra `process_path_regex`
* Correções e melhorias

_As versões independentes do sing-box para macOS (>=1.9.5/<1.10.0-beta.11) agora falham sem aviso. Para que sejam iniciadas, é preciso conceder manualmente à extensão do sistema a permissão de **Acesso Total ao Disco**, provavelmente devido a uma alteração na política de segurança da Apple. Avisaremos os usuários sobre isso nas próximas versões._

### 1.9.6

* Correções e melhorias

### 1.9.5

* Atualização de quic-go para v0.47.0
* Correção da falha de resolução de domínios no discador direto
* Correção da ausência de erro ao recuperar um cache DNS vazio
* Correção da compilação com go1.23
* Correção do detector de fluxos
* Correção de redirecionamento incorreto na clash-api
* Correção de vazamento no canal de eventos do WireGuard
* Correção da perda de prazos de leitura em conexões em cache
* Correção da seleção de uma interface desconectada como padrão no Windows
* Atualização dos identificadores de pacote dos clientes para plataformas Apple **1**

**1**:

Consulte [Migração](/migration/#atualizações-do-bundle-identifier-nos-clientes-para-plataformas-apple-bundle-identifier-updates-in-apple-platform-clients).

Ainda estamos trabalhando para recolocar todos os aplicativos do sing-box na App Store. A previsão é concluir o processo em uma semana (o SFI já está disponível na App Store e os demais no TestFlight).

#### 1.10.0-beta.8

* Correções e melhorias

_Com a ajuda de um internauta, estamos trabalhando para levar os aplicativos do sing-box de volta à App Store. A previsão é concluir o processo em um mês (o TestFlight já está disponível)._

#### 1.10.0-beta.7

* Atualização de quic-go para v0.47.0
* Correções e melhorias

#### 1.10.0-beta.6

* Novo detector de RDP
* Correções e melhorias

#### 1.10.0-beta.5

* Suporte a PNA na [Clash API](/configuration/experimental/clash-api/)
* Correções e melhorias

#### 1.10.0-beta.3

* Novo detector de SSH
* Correções e melhorias

#### 1.10.0-beta.2

* Compilação com go1.23
* Correções e melhorias

### 1.9.4

* Atualização de quic-go para v0.46.0
* Atualização do controle de congestionamento BBR do Hysteria2
* Filtragem de ipv4hint/ipv6hint dos registros HTTPS com a estratégia de domínio
* Correção de travamento no Android ao usar regras de processo
* Correção da aceitação de consultas que não pedem endereços IP por regras de filtragem de endereços
* Correção do servidor UDP para entradas Shadowsocks AEAD com vários usuários
* Correção dos protocolos padrão de negociação no transporte QUIC do V2Ray
* Correção do valor final padrão nas opções de configuração de intervalos de portas
* Correção da redefinição dos transportes V2Ray
* Correção de um panic causado pela geração de chaves duplicadas para `domain_suffix` nos conjuntos de regras
* Correção de vazamento de conexões UDP durante a detecção de protocolos
* Correções e melhorias

_Devido a problemas com nossa conta de desenvolvedor da Apple, os aplicativos do sing-box para plataformas Apple estão temporariamente indisponíveis para download ou atualização. Se sua empresa ou organização puder nos ajudar a voltar à App Store, [entre em contato conosco](mailto:contact@sagernet.org)._

#### 1.10.0-alpha.29

* Atualização de quic-go para v0.46.0
* Correções e melhorias

#### 1.10.0-alpha.25

* Suporte ao AdGuard DNS Filter **1**

**1**:

O novo recurso permite usar listas do AdGuard DNS Filter no sing-box sem o AdGuard Home.

Consulte [AdGuard DNS Filter](/configuration/rule-set/adguard/).

#### 1.10.0-alpha.23

* Suporte ao Chromium no detector de QUIC
* Suporte à detecção do tipo de cliente no detector de QUIC **1**
* Correções e melhorias

**1**:

O detector de QUIC agora consegue extrair corretamente o nome do servidor das solicitações do Chromium e identificar clientes QUIC comuns, como Chromium, Safari, Firefox e quic-go (inclusive uquic disfarçado de Chrome).

Consulte [Detecção de protocolo](/configuration/route/sniff/) e [Regra de roteamento](/configuration/route/rule/#client).

#### 1.10.0-alpha.22

* Otimização do uso de memória dos conjuntos de regras **1**
* Correções e melhorias

**1**:

Consulte [Formato de origem](/configuration/rule-set/source-format/#version).

#### 1.10.0-alpha.20

* Novo detector de DTLS
* Correções e melhorias

#### 1.10.0-alpha.19

* Novo comando `rule-set decompile`
* Suporte a endereços IP no comando `rule-set match`
* Correções e melhorias

#### 1.10.0-alpha.18

* Novo tipo `inline` de conjunto de regras **1**
* Suporte ao recarregamento automático de conjuntos de regras locais
* Atualização do uso de fsnotify **2**
* Correções e melhorias

**1**:

O novo tipo inline de [conjunto de regras](/configuration/rule-set/), que também passa a ser o padrão, permite escrever regras headless diretamente, sem criar um arquivo de conjunto de regras.

**2**:

O sing-box agora usa o fsnotify corretamente e não interrompe o monitoramento se o arquivo de destino for excluído ou recriado por renomeação (por exemplo, `mv`).

Isso afeta todas as opções de caminho que permitem recarregamento, incluindo `tls.certificate_path`, `tls.key_path`, `tls.ech.key_path` e `rule_set.path`.

#### 1.10.0-alpha.17

* Algumas mudanças caóticas **1**
* Alteração do nome dos itens de regra `rule_set_ipcidr_match_source` **2**
* Novo item `rule_set_ip_cidr_accept_empty` para regras de filtro de endereço de DNS **3**
* Atualização de quic-go para v0.45.1
* Correções e melhorias

**1**:

Algo pode ter parado de funcionar. Relate os problemas que encontrar nesta versão.

**2**:

Os itens `rule_set_ipcidr_match_source` das regras de roteamento e de DNS passaram a se chamar `rule_set_ip_cidr_match_source`. O nome antigo será removido no sing-box 1.11.0.

**3**:

Consulte [Regra de DNS](/configuration/dns/rule/#rule_set_ip_cidr_accept_empty).

#### 1.10.0-alpha.16

* Novas opções de personalização para `auto-route` e `auto-redirect` **1**
* Correções e melhorias

**1**:

Consulte [iproute2_table_index](/configuration/inbound/tun/#iproute2_table_index), [iproute2_rule_index](/configuration/inbound/tun/#iproute2_rule_index), [auto_redirect_input_mark](/configuration/inbound/tun/#auto_redirect_input_mark) e [auto_redirect_output_mark](/configuration/inbound/tun/#auto_redirect_output_mark).

#### 1.10.0-alpha.13

* Mesclagem dos campos de endereço do TUN **1**
* Suporte a conjuntos de endereços de rota no redirecionamento automático **2**

**1**:

Consulte [Migração](/migration/#mesclagem-dos-campos-de-endereço-do-tun-tun-address-fields-are-merged).

**2**:

O novo recurso permitirá configurar automaticamente no firewall as regras CIDR de IP de destino dos conjuntos de regras especificados.

Os destinos especificados ou não especificados podem deixar de passar pelas rotas do sing-box para melhorar o desempenho (por exemplo, manter a aceleração por hardware do tráfego direto no roteador).

Consulte [route_address_set](/configuration/inbound/tun/#route_address_set) e [route_exclude_address_set](/configuration/inbound/tun/#route_exclude_address_set).

#### 1.10.0-alpha.12

* Correção da configuração da cadeia forward do nftables pelo redirecionamento automático
* Correções e melhorias

### 1.9.3

* Correções e melhorias

#### 1.10.0-alpha.10

* Correções e melhorias

### 1.9.2

* Correções e melhorias

#### 1.10.0-alpha.8

* Fim do suporte a go1.18 e go1.19 **1**
* Atualização de quic-go para v0.45.0
* Atualização do controle de congestionamento BBR do Hysteria2
* Correções e melhorias

**1**:

Devido a dificuldades de manutenção, é preciso ter pelo menos o Go 1.20 para compilar o sing-box 1.10.0.

### 1.9.1

* Correções e melhorias

#### 1.10.0-alpha.7

* Correções e melhorias

#### 1.10.0-alpha.5

* Melhorias no redirecionamento automático **1**

**1**:

Adicionado suporte a nftables e à interceptação de DNS.

As entradas TUN com `auto_route` e `auto_redirect` agora funcionam como esperado em roteadores **sem intervenção**.

#### 1.10.0-alpha.4

* Correção do redirecionamento automático **1**
* Melhorias no roteamento automático no Linux **2**

**1**:

As entradas TUN com `auto_route` e `auto_redirect` agora funcionam como esperado em roteadores.

**2**:

As entradas TUN com `auto_route` e `strict_route` agora funcionam como esperado em roteadores e servidores, mas é necessário atualizar o uso de [exclude_interface](/configuration/inbound/tun/#exclude_interface).

#### 1.10.0-alpha.2

* Transferência do redirecionamento automático para o TUN **1**
* Correções e melhorias

**1**:

Suporte a Linux.

Consulte [TUN](/configuration/inbound/tun/#auto_redirect).

#### 1.10.0-alpha.1

* Suporte a vírgulas finais na configuração JSON
* Redirecionamento automático simples para Android **1**
* Novo detector de BitTorrent **2**

**1**:

Permite usar a entrada redirect no cliente sing-box para Android e configura automaticamente o redirecionamento TCP IPv4 via su.

Isso pode aliviar os sintomas de algumas pessoas com TOC que acreditam que o redirect economiza mais energia do que o proxy HTTP do sistema.

Consulte [Redirect](/configuration/inbound/redirect/).

**2**:

Consulte [Detecção de protocolo](/configuration/route/sniff/).

### 1.9.0

* Correções e melhorias

Principais alterações desde a versão 1.8

* Alteração do comportamento de `domain_suffix` **1**
* Atualização do formato de `process_path` no Windows **2**
* Novos itens de regra de DNS para filtragem de endereços **3**
* Suporte às opções de DNS `client-subnet` **4**
* Suporte a cache de respostas DNS rejeitadas **5**
* Novas opções `bypass_domain` e `search_domain` do proxy HTTP da plataforma **6**
* Inclusão do item `rule_set_ipcidr_match_source` que faltava nas regras de DNS **7**
* Tratamento de eventos de energia do Windows
* Desativação permanente do cache no transporte DNS fake-ip quando `dns.independent_cache` está desativado
* Melhorias no truncamento de respostas DNS
* Atualização do protocolo Hysteria
* Atualização de quic-go para v0.43.1
* Atualização de gVisor para 20240422.0
* Mitigação de ataques TunnelVision **8**

**1**:

Consulte [Migração](/migration/#atualização-do-comportamento-de-domain_suffix-domain_suffix-behavior-update).

**2**:

Consulte [Migração](/migration/#atualização-do-formato-de-process_path-no-windows-process_path-format-update-on-windows).

**3**:

O novo recurso de DNS permite direcionar o acesso a sites chineses para fora do proxy com mais precisão por meio de **vazamentos de DNS**. Não use DNS local sem criptografia se usar esse método.

Consulte [Campos legados de filtro de endereço](/configuration/dns/rule#campos-legados-de-filtro-de-endereço-legacy-address-filter-fields).

[Exemplo de cliente](/manual/proxy/client#uso-de-desvio-de-tráfego-para-usuários-na-china-traffic-bypass-usage-for-chinese-users) atualizado.

**4**:

Consulte [DNS](/configuration/dns), [Servidor DNS](/configuration/dns/server) e [Regras de DNS](/configuration/dns/rule).

Como esse recurso evita o vazamento de consultas DNS no cenário mencionado em `alpha.1`, atualizamos o [exemplo de cliente](/manual/proxy/client#uso-de-desvio-de-tráfego-para-usuários-na-china-traffic-bypass-usage-for-chinese-users).

**5**:

O novo recurso permite armazenar em cache os resultados da verificação dos [campos legados de filtro de endereço](/configuration/dns/rule/#campos-legados-de-filtro-de-endereço-legacy-address-filter-fields) até que expirem.

**6**:

Consulte a entrada [TUN](/configuration/inbound/tun).

**7**:

Consulte [Regra de DNS](/configuration/dns/rule/).

**8**:

Consulte [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.22

* Correções e melhorias

#### 1.9.0-rc.20

* Prioridade para `*_route_address` no roteamento automático do Linux
* Correção de `*_route_address` no roteamento automático do Darwin

#### 1.8.14

* Correção de um panic no Hysteria2
* Correções e melhorias

#### 1.9.0-rc.18

* Suporte a prefixos personalizados nas opções de sub-rede do cliente EDNS0
* Correção de travamento no Hysteria2
* Correção da corrupção de `store_rdrc`
* Atualização de quic-go para v0.43.1
* Correções e melhorias

#### 1.9.0-rc.16

* Mitigação de ataques TunnelVision **1**
* Correções e melhorias

**1**:

Consulte [TunnelVision](/manual/misc/tunnelvision).

#### 1.9.0-rc.15

* Correções e melhorias

#### 1.8.13

* Correção do mapeamento fake-ip
* Correções e melhorias

#### 1.9.0-rc.14

* Correções e melhorias

#### 1.9.0-rc.13

* Atualização do protocolo Hysteria
* Atualização de quic-go para v0.43.0
* Atualização de gVisor para 20240422.0
* Correções e melhorias

#### 1.8.12

* Novos repositórios oficiais APT e DNF **1**
* Correção da MTU dos pacotes nos protocolos QUIC
* Correções e melhorias

**1**:

Incluem versões estáveis e beta. Consulte <https://sing-box.sagernet.org/installation/package-manager/>.

#### 1.9.0-rc.11

* Correções e melhorias

#### 1.8.11

* Correções e melhorias

#### 1.8.10

* Correções e melhorias

#### 1.9.0-beta.17

* Atualização de `quic-go` para v0.42.0
* Correções e melhorias

#### 1.9.0-beta.16

* Correções e melhorias

_A Apple bloqueou temporariamente nossa distribuição pelo TestFlight (possivelmente pelo excesso de versões beta). No momento, não é possível participar do teste, instalar ou atualizar o aplicativo beta do sing-box. Aguarde a resolução do problema._

#### 1.9.0-beta.14

* Atualização de gVisor para 20240212.0-65-g71212d503
* Correções e melhorias

#### 1.8.9

* Correções e melhorias

#### 1.8.8

* Correções e melhorias

#### 1.9.0-beta.7

* Correções e melhorias

#### 1.9.0-beta.6

* Correção dos itens de regra de DNS para filtragem de endereços **1**
* Correção de respostas com dados incorretos na saída DNS
* Correções e melhorias

**1**:

Correção de um problema que, em determinadas circunstâncias, fazia uma regra de DNS de filtragem de endereços ser rejeitada indevidamente. Se você ativou `store_rdrc` para salvar os resultados, considere limpar o arquivo de cache.

#### 1.8.7

* Correções e melhorias

#### 1.9.0-alpha.15

* Correções e melhorias

#### 1.9.0-alpha.14

* Melhorias no truncamento de respostas DNS
* Correções e melhorias

#### 1.9.0-alpha.13

* Correções e melhorias

#### 1.8.6

* Correções e melhorias

#### 1.9.0-alpha.12

* Tratamento de eventos de energia do Windows
* Desativação permanente do cache no transporte DNS fake-ip quando `dns.independent_cache` está desativado
* Correções e melhorias

#### 1.9.0-alpha.11

* Inclusão do item `rule_set_ipcidr_match_source` que faltava nas regras de DNS **1**
* Correções e melhorias

**1**:

Consulte [Regra de DNS](/configuration/dns/rule/).

#### 1.9.0-alpha.10

* Novas opções `bypass_domain` e `search_domain` do proxy HTTP da plataforma **1**
* Correções e melhorias

**1**:

Consulte a entrada [TUN](/configuration/inbound/tun).

#### 1.9.0-alpha.8

* Suporte a cache de respostas DNS rejeitadas **1**
* Correções e melhorias

**1**:

O novo recurso permite armazenar em cache os resultados da verificação dos [campos legados de filtro de endereço](/configuration/dns/rule/#campos-legados-de-filtro-de-endereço-legacy-address-filter-fields) até que expirem.

#### 1.9.0-alpha.7

* Atualização de gVisor para 20240206.0
* Correções e melhorias

#### 1.9.0-alpha.6

* Correções e melhorias

#### 1.9.0-alpha.3

* Atualização de `quic-go` para v0.41.0
* Correções e melhorias

#### 1.9.0-alpha.2

* Suporte às opções de DNS `client-subnet` **1**
* Correções e melhorias

**1**:

Consulte [DNS](/configuration/dns), [Servidor DNS](/configuration/dns/server) e [Regras de DNS](/configuration/dns/rule).

Como esse recurso evita o vazamento de consultas DNS no cenário mencionado em `alpha.1`, atualizamos o [exemplo de cliente](/manual/proxy/client#uso-de-desvio-de-tráfego-para-usuários-na-china-traffic-bypass-usage-for-chinese-users).

#### 1.9.0-alpha.1

* Alteração do comportamento de `domain_suffix` **1**
* Atualização do formato de `process_path` no Windows **2**
* Novos itens de regra de DNS para filtragem de endereços **3**

**1**:

Consulte [Migração](/migration/#atualização-do-comportamento-de-domain_suffix-domain_suffix-behavior-update).

**2**:

Consulte [Migração](/migration/#atualização-do-formato-de-process_path-no-windows-process_path-format-update-on-windows).

**3**:

O novo recurso de DNS permite direcionar o acesso a sites chineses para fora do proxy com mais precisão por meio de **vazamentos de DNS**. Não use DNS local sem criptografia se usar esse método.

Consulte [Campos legados de filtro de endereço](/configuration/dns/rule#campos-legados-de-filtro-de-endereço-legacy-address-filter-fields).

[Exemplo de cliente](/manual/proxy/client#uso-de-desvio-de-tráfego-para-usuários-na-china-traffic-bypass-usage-for-chinese-users) atualizado.

#### 1.8.5

* Correções e melhorias

#### 1.8.4

* Correções e melhorias

#### 1.8.2

* Correções e melhorias

#### 1.8.1

* Correções e melhorias

### 1.8.0

* Correções e melhorias

Principais alterações desde a versão 1.7

* Migração do arquivo de cache da Clash API para opções independentes **1**
* Introdução dos [conjuntos de regras](/configuration/rule-set/) **2**
* Novos comandos `sing-box geoip`, `sing-box geosite` e `sing-box rule-set` **3**
* Suporte a regras lógicas aninhadas **4**
* Regras independentes `source_ip_is_private` e `ip_is_private` **5**
* Inclusão de contexto na mensagem de erro de decodificação de JSON **6**
* Rejeição de consultas internas de fake-ip **7**
* Suporte a GSO no TUN e na interface de sistema do WireGuard **8**
* Nova opção `idle_timeout` para a saída URLTest **9**
* Detecção simples de loopback
* Otimização do uso de memória das conexões ociosas
* Atualização de uTLS para 1.5.4 **10**
* Atualização das dependências **11**

**1**:

Consulte [Arquivo de cache](/configuration/experimental/cache-file/) e [Migração](/migration/#migrar-o-arquivo-de-cache-da-clash-api-para-opções-independentes-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Os conjuntos de regras são coleções independentes de regras que podem ser compiladas em formato binário para melhorar o desempenho. Em comparação com os recursos legados GeoIP e Geosite, eles podem incluir mais tipos de regras, carregar mais rápido, usar menos memória e ser atualizados automaticamente.

Consulte [Roteamento#rule_set](/configuration/route/#rule_set), [Regra de roteamento](/configuration/route/rule/), [Regra de DNS](/configuration/dns/rule/), [Conjunto de regras](/configuration/rule-set/), [Formato de origem](/configuration/rule-set/source-format/) e [Regra headless](/configuration/rule-set/headless-rule/).

Para migrar os recursos GEO, consulte [Migrar o GeoIP para conjuntos de regras](/migration/#migrar-o-geoip-para-conjuntos-de-regras-migrate-geoip-to-rule-sets) e [Migrar o Geosite para conjuntos de regras](/migration/#migrar-o-geosite-para-conjuntos-de-regras-migrate-geosite-to-rule-sets).

**3**:

Os novos comandos permitem gerenciar os recursos GeoIP, Geosite e conjuntos de regras e ajudam a migrar os recursos GEO para conjuntos de regras.

**4**:

As regras lógicas nas regras de roteamento, nas regras de DNS e na nova regra headless agora permitem aninhar outras regras lógicas.

**5**:

O país `private` nunca existiu no GeoIP. Na verdade, era implementado no próprio V2Ray. Como o GeoIP ficou obsoleto, tornamos essa regra independente. Consulte [Migração](/migration/#migrar-o-geoip-para-conjuntos-de-regras-migrate-geoip-to-rule-sets).

**6**:

Os erros de análise de JSON agora incluem o caminho da chave atual. Só funciona em compilações com Go 1.21 ou posterior.

**7**:

Todas as consultas DNS internas agora ignoram as regras de DNS com `server` do tipo `fakeip`, e o servidor DNS padrão não pode mais ser `fakeip`.

Essa mudança visa impedir o uso incorreto e, em geral, não exige nenhuma ação.

**8**:

Consulte a entrada [TUN](/configuration/inbound/tun/) e a saída [WireGuard](/configuration/outbound/wireguard/).

**9**:

Quando o URLTest fica ocioso por um certo tempo, o teste de latência agendado é pausado.

**10**:

Foram adicionadas novas [assinaturas](/configuration/shared/tls#utls). Além disso, a partir desta versão, o uTLS requer pelo menos o Go 1.20.

**11**:

Atualização de `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` e `wireguard-go` para as versões mais recentes, de `quic-go` para `0.40.1` e de `gvisor` para `20231204.0`

#### 1.8.0-rc.11

* Correções e melhorias

#### 1.7.8

* Correções e melhorias

#### 1.8.0-rc.10

* Correções e melhorias

#### 1.7.7

* Correção da validação de `path` no transporte V2Ray **1**
* Correções e melhorias

**1**:

Consulte [Transporte V2Ray](/configuration/shared/v2ray-transport/).

#### 1.8.0-rc.7

* Correções e melhorias

#### 1.8.0-rc.3

* Correção da validação de `path` no transporte V2Ray **1**
* Correções e melhorias

**1**:

Consulte [Transporte V2Ray](/configuration/shared/v2ray-transport/).

#### 1.7.6

* Correções e melhorias

#### 1.8.0-rc.1

* Correções e melhorias

#### 1.8.0-beta.9

* Detecção simples de loopback
* Correções e melhorias

#### 1.7.5

* Correções e melhorias

#### 1.8.0-alpha.17

* Suporte a GSO no TUN e na interface de sistema do WireGuard **1**
* Atualização de uTLS para 1.5.4 **2**
* Atualização das dependências **3**
* Correções e melhorias

**1**:

Consulte a entrada [TUN](/configuration/inbound/tun/) e a saída [WireGuard](/configuration/outbound/wireguard/).

**2**:

Foram adicionadas novas [assinaturas](/configuration/shared/tls#utls). Além disso, a partir desta versão, o uTLS requer pelo menos o Go 1.20.

**3**:

Atualização de `cloudflare-tls`, `gomobile`, `smux`, `tfo-go` e `wireguard-go` para as versões mais recentes e de `gvisor` para `20231204.0`

Algo pode parar de funcionar. Boa sorte!

#### 1.7.4

* Correções e melhorias

_Devido à demora, não vamos mais aguardar a aprovação da App Store da Apple para lançar esta versão. As atualizações para as plataformas Apple vão atrasar._

#### 1.8.0-alpha.16

* Correções e melhorias

#### 1.8.0-alpha.15

* Algumas mudanças caóticas **1**
* Correções e melhorias

**1**:

A otimização do uso de memória das conexões ociosas pode afetar os seguintes protocolos.

| Protocolo | TCP              | UDP              |
|------------------------------------------------------|------------------|------------------|
| Servidor proxy HTTP | ✓ | /                |
| SOCKS5                                               | ✗ | ✓ |
| Shadowsocks none/AEAD/AEAD2022                       | ✓ | ✓ |
| Trojan                                               | /                | ✓ |
| TUIC/Hysteria/Hysteria2                              | ✗ | ✓ |
| Multiplexação | ✗ | ✓ |
| TLS simples (Trojan/VLESS sem subprotocolos adicionais) | ✓ | /                |
| Outros protocolos | ✗ | ✗ |

Ao mesmo tempo, tudo o que já existe pode parar de funcionar. Relate os problemas que encontrar nesta versão.

#### 1.8.0-alpha.13

* Correções e melhorias

#### 1.8.0-alpha.10

* Nova opção `idle_timeout` para a saída URLTest **1**
* Correções e melhorias

**1**:

Quando o URLTest fica ocioso por um certo tempo, o teste de latência agendado é pausado.

#### 1.7.2

* Correções e melhorias

#### 1.8.0-alpha.8

* Inclusão de contexto na mensagem de erro de decodificação de JSON **1**
* Rejeição de consultas internas de fake-ip **2**
* Correções e melhorias

**1**:

Os erros de análise de JSON agora incluem o caminho da chave atual. Só funciona em compilações com Go 1.21 ou posterior.

**2**:

Todas as consultas DNS internas agora ignoram as regras de DNS com `server` do tipo `fakeip`, e o servidor DNS padrão não pode mais ser `fakeip`.

Essa mudança visa impedir o uso incorreto e, em geral, não exige nenhuma ação.

#### 1.8.0-alpha.7

* Correções e melhorias

#### 1.7.1

* Correções e melhorias

#### 1.8.0-alpha.6

* Correção da lógica de correspondência dos conjuntos de regras **1**
* Correções e melhorias

**1**:

Agora, as regras do item `rule_set` podem ser consideradas logicamente mescladas à regra que usa os conjuntos de regras, em vez de seguir estritamente a lógica AND.

#### 1.8.0-alpha.5

* Inicialização paralela dos conjuntos de regras
* Regras independentes `source_ip_is_private` e `ip_is_private` **1**

**1**:

O país `private` nunca existiu no GeoIP. Na verdade, era implementado no próprio V2Ray. Como o GeoIP ficou obsoleto, tornamos essa regra independente. Consulte [Migração](/migration/#migrar-o-geoip-para-conjuntos-de-regras-migrate-geoip-to-rule-sets).

#### 1.8.0-alpha.1

* Migração do arquivo de cache da Clash API para opções independentes **1**
* Introdução dos [conjuntos de regras](/configuration/rule-set/) **2**
* Novos comandos `sing-box geoip`, `sing-box geosite` e `sing-box rule-set` **3**
* Suporte a regras lógicas aninhadas **4**

**1**:

Consulte [Arquivo de cache](/configuration/experimental/cache-file/) e [Migração](/migration/#migrar-o-arquivo-de-cache-da-clash-api-para-opções-independentes-migrate-cache-file-from-clash-api-to-independent-options).

**2**:

Os conjuntos de regras são coleções independentes de regras que podem ser compiladas em formato binário para melhorar o desempenho. Em comparação com os recursos legados GeoIP e Geosite, eles podem incluir mais tipos de regras, carregar mais rápido, usar menos memória e ser atualizados automaticamente.

Consulte [Roteamento#rule_set](/configuration/route/#rule_set), [Regra de roteamento](/configuration/route/rule/), [Regra de DNS](/configuration/dns/rule/), [Conjunto de regras](/configuration/rule-set/), [Formato de origem](/configuration/rule-set/source-format/) e [Regra headless](/configuration/rule-set/headless-rule/).

Para migrar os recursos GEO, consulte [Migrar o GeoIP para conjuntos de regras](/migration/#migrar-o-geoip-para-conjuntos-de-regras-migrate-geoip-to-rule-sets) e [Migrar o Geosite para conjuntos de regras](/migration/#migrar-o-geosite-para-conjuntos-de-regras-migrate-geosite-to-rule-sets).

**3**:

Os novos comandos permitem gerenciar os recursos GeoIP, Geosite e conjuntos de regras e ajudam a migrar os recursos GEO para conjuntos de regras.

**4**:

As regras lógicas nas regras de roteamento, nas regras de DNS e na nova regra headless agora permitem aninhar outras regras lógicas.

### 1.7.0

* Correções e melhorias

Principais alterações desde a versão 1.6

* [Suporte à exclusão de rotas](/configuration/inbound/tun/) na entrada TUN
* Nova [opção de escuta de entrada](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Suporte ao [transporte HTTPUpgrade do V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **2**
* Migração dos servidores de multiplexação e UoT para a entrada **3**
* Suporte a TCP Brutal na multiplexação **4**
* Novas regras de roteamento e de DNS `wifi_ssid` e `wifi_bssid` **5**
* Atualização de quic-go para v0.40.0
* Atualização de gVisor para 20231113.0

**1**:

Com essa opção ativada, nas solicitações de proxy UDP destinados a um domínio, a resposta inclui o endereço original do pacote em vez do domínio mapeado.

Essa opção garante a compatibilidade com clientes que não aceitam a recepção de pacotes UDP com endereços de domínio, como o Surge.

**2**:

Introduzido no V2Ray 5.10.0.

O novo transporte HTTPUpgrade tem desempenho melhor que o WebSocket e é mais adequado ao uso abusivo de CDNs.

**3**:

A partir da versão 1.7.0, a multiplexação não fica mais ativada por padrão e precisa ser ativada explicitamente nas opções de entrada.

**4**

Algoritmo de controle de congestionamento Brutal do Hysteria em TCP. É necessário instalar um módulo do kernel no servidor Linux. Consulte [TCP Brutal](/configuration/shared/tcp-brutal/) para mais detalhes.

**5**:

Disponível apenas nos clientes gráficos para Android e plataformas Apple.

#### 1.7.0-rc.3

* Correções e melhorias

#### 1.6.7

* macOS: novo botão para desinstalar a extensão do sistema no cliente gráfico independente
* Correção da ausência do contexto de usuário UDP nas entradas TUIC e Hysteria2
* Correções e melhorias

#### 1.7.0-rc.2

* Correção da ausência do contexto de usuário UDP nas entradas TUIC e Hysteria2
* macOS: novo botão para desinstalar a extensão do sistema no cliente gráfico independente

#### 1.6.6

* Correções e melhorias

#### 1.7.0-rc.1

* Correções e melhorias

#### 1.7.0-beta.5

* Atualização de gVisor para 20231113.0
* Correções e melhorias

#### 1.7.0-beta.4

* Novas regras de roteamento e de DNS `wifi_ssid` e `wifi_bssid` **1**
* Correções e melhorias

**1**:

Disponível apenas nos clientes gráficos para Android e plataformas Apple.

#### 1.7.0-beta.3

* Correção da redefinição indevida de TTL zero
* Correções e melhorias

#### 1.6.5

* Correção de travamento quando a autenticação da entrada TUIC falhava
* Correções e melhorias

#### 1.7.0-beta.2

* Correção de travamento quando a autenticação da entrada TUIC falhava
* Atualização de quic-go para v0.40.0
* Correções e melhorias

#### 1.6.4

* Correções e melhorias

#### 1.7.0-beta.1

* Correções e melhorias

#### 1.6.3

* iOS/Android: correção da atualização automática de perfis
* Correções e melhorias

#### 1.7.0-alpha.11

* iOS/Android: correção da atualização automática de perfis
* Correções e melhorias

#### 1.7.0-alpha.10

* Correção do funcionamento de tcp-brutal com TLS
* Correção de casos em que o cliente Android não fechava
* Correções e melhorias

#### 1.6.2

* Correções e melhorias

#### 1.6.1

* Nosso [cliente para Android](/clients/android/) já está disponível na Google Play Store. ▶️
* Correções e melhorias

#### 1.7.0-alpha.6

* Correções e melhorias

#### 1.7.0-alpha.4

* Migração dos servidores de multiplexação e UoT para a entrada **1**
* Suporte a TCP Brutal na multiplexação **2**

**1**:

A partir da versão 1.7.0, a multiplexação não fica mais ativada por padrão e precisa ser ativada explicitamente nas opções de entrada.

**2**

Algoritmo de controle de congestionamento Brutal do Hysteria em TCP. É necessário instalar um módulo do kernel no servidor Linux. Consulte [TCP Brutal](/configuration/shared/tcp-brutal/) para mais detalhes.

#### 1.7.0-alpha.3

* Suporte ao [transporte HTTPUpgrade do V2Ray](/configuration/shared/v2ray-transport/#httpupgrade) **1**
* Correções e melhorias

**1**:

Introduzido no V2Ray 5.10.0.

O novo transporte HTTPUpgrade tem desempenho melhor que o WebSocket e é mais adequado ao uso abusivo de CDNs.

### 1.6.0

* Correções e melhorias

Principais alterações desde a versão 1.5

* Nosso [cliente para Apple tvOS](/clients/apple/) já está disponível na App Store. 🍎
* Atualização do controle de congestionamento BBR do TUIC e do Hysteria2 **1**
* Atualização do controle de congestionamento Brutal do Hysteria2
* Nova opção `brutal_debug` para o Hysteria2
* Atualização do protocolo Hysteria legado **2**
* Novo comando para gerar um par de chaves TLS para certificados autoassinados
* Remoção dos [recursos obsoletos](/deprecated/) conforme acordado

**1**:

Nenhuma das implementações existentes do controle de congestionamento BBR em Go passou por revisão ou testes unitários. Esta atualização busca corrigir os problemas de envios múltiplos da implementação antiga e pode introduzir novos problemas.

**2**

Após conversas com o autor original, atualizamos os parâmetros de controle de congestionamento Brutal e do protocolo QUIC do protocolo antigo (Hysteria 1) para que correspondam aos do Hysteria 2.

#### 1.7.0-alpha.2

* Correção de erros introduzidos na versão 1.7.0-alpha.1

#### 1.7.0-alpha.1

* [Suporte à exclusão de rotas](/configuration/inbound/tun/) na entrada TUN
* Nova [opção de escuta de entrada](/configuration/shared/listen/) `udp_disable_domain_unmapping` **1**
* Correções e melhorias

**1**:

Com essa opção ativada, nas solicitações de proxy UDP destinados a um domínio, a resposta inclui o endereço original do pacote em vez do domínio mapeado.

Essa opção garante a compatibilidade com clientes que não aceitam a recepção de pacotes UDP com endereços de domínio, como o Surge.

#### 1.5.5

* Correção de `auto_route` para IPv6 no Linux **1**
* Novas compilações legadas para versões antigas do Windows e do macOS **2**
* Correções e melhorias

**1**:

Com `auto_route` ativado e `strict_route` desativado, agora é possível acessar o dispositivo a partir de endereços IPv6 externos.

**2**:

Compilação com Go 1.20, a última versão que funciona no Windows 7, 8, Server 2008 e Server 2012 e no macOS 10.13 High Sierra e 10.14 Mojave.

#### 1.6.0-rc.4

* Correções e melhorias

#### 1.6.0-rc.1

* Novas compilações legadas para versões antigas do Windows e do macOS **1**
* Correções e melhorias

**1**:

Compilação com Go 1.20, a última versão que funciona no Windows 7, 8, Server 2008 e Server 2012 e no macOS 10.13 High Sierra e 10.14 Mojave.

#### 1.6.0-beta.4

* Correção de `auto_route` para IPv6 no Linux **1**
* Correções e melhorias

**1**:

Com `auto_route` ativado e `strict_route` desativado, agora é possível acessar o dispositivo a partir de endereços IPv6 externos.

#### 1.5.4

* Correção de travamento do cache do Clash em dispositivos arm32
* Correções e melhorias

#### 1.6.0-beta.3

* Atualização do protocolo Hysteria legado **1**
* Correções e melhorias

**1**

Após conversas com o autor original, atualizamos os parâmetros de controle de congestionamento Brutal e do protocolo QUIC do protocolo antigo (Hysteria 1) para que correspondam aos do Hysteria 2.

#### 1.6.0-beta.2

* Novo comando para gerar um par de chaves TLS para certificados autoassinados
* Atualização do controle de congestionamento Brutal do Hysteria2
* Correção de travamento do cache do Clash em dispositivos arm32
* Atualização de golang.org/x/net para v0.17.0
* Correções e melhorias

#### 1.6.0-beta.3

* Atualização do protocolo Hysteria legado **1**
* Correções e melhorias

**1**

Após conversas com o autor original, atualizamos os parâmetros de controle de congestionamento Brutal e do protocolo QUIC do protocolo antigo (Hysteria 1) para que correspondam aos do Hysteria 2.

#### 1.6.0-beta.2

* Novo comando para gerar um par de chaves TLS para certificados autoassinados
* Atualização do controle de congestionamento Brutal do Hysteria2
* Correção de travamento do cache do Clash em dispositivos arm32
* Atualização de golang.org/x/net para v0.17.0
* Correções e melhorias

#### 1.5.3

* Correção da compatibilidade com o Android 14
* Correções e melhorias

#### 1.6.0-beta.1

* Correções e melhorias

#### 1.6.0-alpha.5

* Correção da compatibilidade com o Android 14
* Atualização do controle de congestionamento BBR do TUIC e do Hysteria2 **1**
* Correções e melhorias

**1**:

Nenhuma das implementações existentes do controle de congestionamento BBR em Go passou por revisão ou testes unitários. Esta atualização busca corrigir um vazamento de memória na nova implementação introduzida na versão 1.6.0-alpha.1 e pode introduzir novos problemas.

#### 1.6.0-alpha.4

* Nova opção `brutal_debug` para o Hysteria2
* Correções e melhorias

#### 1.5.2

* Nosso [cliente para Apple tvOS](/clients/apple/) já está disponível na App Store. 🍎
* Correções e melhorias

#### 1.6.0-alpha.3

* Correções e melhorias

#### 1.6.0-alpha.2

* Correções e melhorias

#### 1.5.1

* Correções e melhorias

#### 1.6.0-alpha.1

* Atualização do controle de congestionamento BBR do TUIC e do Hysteria2 **1**
* Atualização de quic-go para v0.39.0
* Atualização de gVisor para 20230814.0
* Remoção dos [recursos obsoletos](/deprecated/) conforme acordado
* Correções e melhorias

**1**:

Nenhuma das implementações existentes do controle de congestionamento BBR em Go passou por revisão ou testes unitários. Esta atualização busca corrigir os problemas de envios múltiplos da implementação antiga e pode introduzir novos problemas.

### 1.5.0

* Correções e melhorias

Principais alterações desde a versão 1.4

* Suporte ao [servidor ECH](/configuration/shared/tls/) de TLS
* Melhorias na configuração do cliente ECH de TLS
* Novo gerador de pares de chaves ECH para TLS **1**
* Suporte a ECH de TLS para protocolos baseados em QUIC **2**
* Suporte ao KDE na opção `set_system_proxy` da entrada HTTP
* Suporte ao protocolo Hysteria2 **3**
* Nova opção `interrupt_exist_connections` para as saídas `Selector` e `URLTest` **4**
* Suporte ao desafio DNS-01 no emissor de certificados TLS ACME **5**
* Novo comando `merge` **6**
* Identificação dos [recursos obsoletos](/deprecated/)

**1**:

Comando: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Há suporte para todas as entradas e saídas, incluindo `Naiveproxy`, `Hysteria[/2]`, `TUIC` e `V2ray QUIC transport`.

**3**:

Consulte [Entrada Hysteria2](/configuration/inbound/hysteria2/) e [Saída Hysteria2](/configuration/outbound/hysteria2/).

Para ver a descrição do protocolo, consulte [https://v2.hysteria.network](https://v2.hysteria.network).

**4**:

Interrompe as conexões existentes quando a saída selecionada muda.

Essa configuração só afeta as conexões de entrada. As conexões internas são sempre interrompidas.

**5**:

Há suporte apenas para `Alibaba Cloud DNS` e `Cloudflare`. Consulte [Campos ACME](/configuration/shared/tls#campos-de-acme-acme-fields) e [Campos do desafio DNS-01](/configuration/shared/dns01_challenge/).

**6**:

Esse comando também lê os recursos indicados por caminhos no arquivo de configuração e os substitui por configuração incorporada, como certificados TLS ou chaves privadas SSH.

#### 1.5.0-rc.6

* Correções e melhorias

#### 1.4.6

* Correções e melhorias

#### 1.5.0-rc.5

* Correção de uma vulnerabilidade de autenticação incorreta na entrada SOCKS5
* Correções e melhorias

**Aviso de segurança**

Esta atualização corrige uma vulnerabilidade de autenticação incorreta na entrada SOCKS do sing-box. A vulnerabilidade permite que um invasor crie solicitações especiais para contornar a autenticação de usuários. Recomendamos que todos os usuários que expõem servidores SOCKS com autenticação de usuários em ambientes inseguros atualizem o sing-box imediatamente.

#### 1.4.5

* Correção de uma vulnerabilidade de autenticação incorreta na entrada SOCKS5
* Correções e melhorias

**Aviso de segurança**

Esta atualização corrige uma vulnerabilidade de autenticação incorreta na entrada SOCKS do sing-box. A vulnerabilidade permite que um invasor crie solicitações especiais para contornar a autenticação de usuários. Recomendamos que todos os usuários que expõem servidores SOCKS com autenticação de usuários em ambientes inseguros atualizem o sing-box imediatamente.

#### 1.5.0-rc.3

* Correções e melhorias

#### 1.5.0-beta.12

* Novo comando `merge` **1**
* Correções e melhorias

**1**:

Esse comando também lê os recursos indicados por caminhos no arquivo de configuração e os substitui por configuração incorporada, como certificados TLS ou chaves privadas SSH.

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

* Suporte ao desafio DNS-01 no emissor de certificados TLS ACME **1**
* Correções e melhorias

**1**:

Há suporte apenas para `Alibaba Cloud DNS` e `Cloudflare`. Consulte [Campos ACME](/configuration/shared/tls#campos-de-acme-acme-fields) e [Campos do desafio DNS-01](/configuration/shared/dns01_challenge/).

#### 1.5.0-beta.10

* Nova opção `interrupt_exist_connections` para as saídas `Selector` e `URLTest` **1**
* Correções e melhorias

**1**:

Interrompe as conexões existentes quando a saída selecionada muda.

Essa configuração só afeta as conexões de entrada. As conexões internas são sempre interrompidas.

#### 1.4.3

* Correções e melhorias

#### 1.5.0-beta.8

* Correções e melhorias

#### 1.4.2

* Correções e melhorias

#### 1.5.0-beta.6

* Correção de problemas de compatibilidade com o servidor e o cliente oficiais do Hysteria2
* Correções e melhorias
* Identificação dos [recursos obsoletos](/deprecated/)

#### 1.5.0-beta.3

* Correções e melhorias
* Atualização da documentação do Hysteria2 **1**

**1**:

Inclusão de notas sobre problemas de compatibilidade com o servidor e o cliente oficiais do Hysteria2 ao usar `fastOpen=false` ou MTU de UDP >= 1200.

#### 1.5.0-beta.2

* Suporte ao protocolo Hysteria2 **1**
* Correções e melhorias

**1**:

Consulte [Entrada Hysteria2](/configuration/inbound/hysteria2/) e [Saída Hysteria2](/configuration/outbound/hysteria2/).

Para ver a descrição do protocolo, consulte [https://v2.hysteria.network](https://v2.hysteria.network).

#### 1.5.0-beta.1

* Suporte ao [servidor ECH](/configuration/shared/tls/) de TLS
* Melhorias na configuração do cliente ECH de TLS
* Novo gerador de pares de chaves ECH para TLS **1**
* Suporte a ECH de TLS para protocolos baseados em QUIC **2**
* Suporte ao KDE na opção `set_system_proxy` da entrada HTTP

**1**:

Comando: `sing-box generate ech-keypair <plain_server_name> [--pq-signature-schemes-enabled]`

**2**:

Há suporte para todas as entradas e saídas, incluindo `Naiveproxy`, `Hysteria`, `TUIC` e `V2ray QUIC transport`.

#### 1.4.1

* Correções e melhorias

### 1.4.0

* Correções de erros e atualização das dependências

Principais alterações desde a versão 1.3

* Suporte ao TUIC **1**
* Nova opção `udp_over_stream` para o cliente TUIC **2**
* Suporte a MultiPath TCP **3**
* Novas opções `include_interface` e `exclude_interface` para a entrada TUN
* Pausa das tarefas recorrentes quando não há rede ou o dispositivo está ocioso
* Melhorias nos clientes para Android e plataformas Apple

*1*:

Consulte [Entrada TUIC](/configuration/inbound/tuic/) e [Saída TUIC](/configuration/outbound/tuic/).

**2**:

Esta é uma adaptação do [protocolo UDP sobre TCP](/configuration/shared/udp-over-tcp/) para o TUIC. Ela oferece um modo de retransmissão UDP baseado em fluxos QUIC que o TUIC não oferece. Como é um protocolo adicional, você precisa usar o sing-box ou outro programa compatível com o protocolo como servidor.

Esse modo não traz benefícios no uso normal de um proxy UDP e só deve ser usado para retransmitir tráfego UDP contínuo (essencialmente fluxos QUIC).

*3*:

Requer que o sing-box seja compilado com Go 1.21.

#### 1.4.0-rc.3

* Correções e melhorias

#### 1.4.0-rc.2

* Correções e melhorias

#### 1.4.0-rc.1

* Correção do UDP no TUIC

#### 1.4.0-beta.6

* Nova opção `udp_over_stream` para o cliente TUIC **1**
* Novas opções `include_interface` e `exclude_interface` para a entrada TUN
* Correções e melhorias

**1**:

Esta é uma adaptação do [protocolo UDP sobre TCP](/configuration/shared/udp-over-tcp/) para o TUIC. Ela oferece um modo de retransmissão UDP baseado em fluxos QUIC que o TUIC não oferece. Como é um protocolo adicional, você precisa usar o sing-box ou outro programa compatível com o protocolo como servidor.

Esse modo não traz benefícios no uso normal de um proxy UDP e só deve ser usado para retransmitir tráfego UDP contínuo (essencialmente fluxos QUIC).

#### 1.4.0-beta.5

* Correções e melhorias

#### 1.4.0-beta.4

* Clientes gráficos: persistência do estado de expansão dos grupos
* Correções e melhorias

#### 1.4.0-beta.3

* Correções e melhorias

#### 1.4.0-beta.2

* Suporte a MultiPath TCP **1**
* Fim do suporte a QUIC no Go 1.18 e 1.19 devido a alterações no projeto de origem
* Correções e melhorias

*1*:

Requer que o sing-box seja compilado com Go 1.21.

#### 1.4.0-beta.1

* Suporte ao TUIC **1**
* Pausa das tarefas recorrentes quando não há rede ou o dispositivo está ocioso
* Correções e melhorias

*1*:

Consulte [Entrada TUIC](/configuration/inbound/tuic/) e [Saída TUIC](/configuration/outbound/tuic/).

#### 1.3.6

* Correções e melhorias

#### 1.3.5

* Correções e melhorias
* Apresentação dos nossos aplicativos cliente para [Apple tvOS](/clients/apple/) **1**
* Suporte a proxy por aplicativo e a gatilhos de instalação e atualização de aplicativos no cliente Android
* Suporte ao compartilhamento de perfis nos clientes para Android, iOS e macOS

**1**:

Como o aplicativo requer o tvOS 17, por enquanto não é possível enviá-lo à App Store. O download só está disponível pelo TestFlight.

#### 1.3.4

* Correções e melhorias
* Já estamos na [App Store](https://apps.apple.com/us/app/sing-box/id6451272673), sempre de graça! Como a revisão é mais rigorosa e demorada, as versões da loja levarão mais tempo para sair.
* Criamos uma versão independente do cliente para macOS (a extensão do aplicativo original depende da distribuição pela App Store). Você pode baixá-la como SFM-version-universal.zip nos artefatos da versão.

#### 1.3.3

* Correções e melhorias

#### 1.3.1-rc.1

* Correções de erros e atualização das dependências

#### 1.3.1-beta.3

* Apresentação dos nossos novos aplicativos cliente para [iOS](/clients/apple/) e [macOS](/clients/apple/) **1**
* Correções e melhorias

**1**:

O link e o aplicativo antigos do TestFlight não são mais válidos.

#### 1.3.1-beta.2

* Correções de erros e atualização das dependências

#### 1.3.1-beta.1

* Correções e melhorias

### 1.3.0

* Correções de erros e atualização das dependências

Principais alterações desde a versão 1.2

* Suporte a [FakeIP](/configuration/dns/fakeip/) **1**
* Melhorias na multiplexação **2**
* Suporte ao [mapeamento reverso de DNS](/configuration/dns#reverse_mapping)
* Nova ação `rewrite_ttl` para regras de DNS
* Nova opção `store_fakeip` da Clash API
* Suporte a vários pares na saída [WireGuard](/configuration/outbound/wireguard#peers)
* Detecção de loopback
* Compatibilidade da Clash API com a API do Clash.Meta
* Download do Yacd-meta por padrão quando o diretório `external_ui` especificado para o Clash está vazio
* Opções de caminho e cabeçalhos para a saída HTTP
* Nova verificação do URLTest após alterações na rede
* Correção da pilha TUN `system` no iOS
* Correção do monitor de rede no Android e iOS
* Atualização dos protocolos VLESS e XUDP
* Compatibilidade de splice com sistemas de estatísticas de tráfego como a Clash API
* Redução significativa do uso de memória das conexões ociosas
* Melhorias no armazenamento em cache de DNS
* Nova [opção](/configuration/dns#independent_cache) `independent_cache` para DNS
* Reimplementação do cliente Shadowsocks
* Suporte à multiplexação na saída VLESS
* Inclusão automática de regras no firewall do Windows para permitir o funcionamento da pilha TUN do sistema
* Correção do suporte a TLS 1.2 no cliente ShadowTLS
* Nova [opção](/configuration/experimental/cache-file/#cache_id) `cache_id` para o arquivo de cache do Clash
* Correção do transporte DNS `local` no Android

*1*:

Consulte as [perguntas frequentes](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) para saber mais.

*2*:

Novo protocolo de multiplexação `h2mux` e nova opção de multiplexação `padding`. Consulte [Multiplexação](/configuration/shared/multiplex/).

#### 1.3-rc2

* Correção do transporte DNS `local` no Android
* Correções de erros e atualização das dependências

#### 1.3-rc1

* Correções de erros e atualização das dependências

#### 1.3-beta14

* Correções e melhorias

#### 1.3-beta13

* Correção da resolução de domínios fakeip  **1**
* Descontinuação gradual do roteamento L3
* Correções de erros e atualização das dependências

**1**:

Se o endereço de destino da conexão vier do fakeip, as regras de DNS com servidor do tipo fakeip serão ignoradas.

#### 1.3-beta12

* Inclusão automática de regras no firewall do Windows para permitir o funcionamento da pilha TUN do sistema
* Correção do suporte a TLS 1.2 no cliente ShadowTLS
* Nova [opção](/configuration/experimental/cache-file/#cache_id) `cache_id` para o arquivo de cache do Clash
* Correções e melhorias

#### 1.3-beta11

* Correções de erros e atualização das dependências

#### 1.3-beta10

* Melhorias na cópia direta **1**
* Melhorias no armazenamento em cache de DNS
* Nova [opção](/configuration/dns#independent_cache) `independent_cache` para DNS
* Reimplementação do cliente Shadowsocks **2**
* Suporte à multiplexação na saída VLESS
* Configuração de keep-alive TCP nas conexões TCP do WireGuard com gVisor
* Correções e melhorias

**1**:

* Compatibilidade de splice com sistemas de estatísticas de tráfego como a Clash API
* Redução significativa do uso de memória das conexões ociosas

**2**:

Melhor desempenho e menor uso de memória.

#### 1.3-beta9

* Melhorias na multiplexação **1**
* Correções e melhorias

*1*:

Novo protocolo de multiplexação `h2mux` e nova opção de multiplexação `padding`. Consulte [Multiplexação](/configuration/shared/multiplex/).

#### 1.2.6

* Correções de erros e atualização das dependências

#### 1.3-beta8

* Correção da pilha TUN `system` no iOS
* Correção do monitor de rede no Android e iOS
* Atualização dos protocolos VLESS e XUDP **1**
* Correções e melhorias

*1*:

Esta atualização quebra a compatibilidade com o XUDP no VLESS se o fluxo vision estiver ativado.

#### 1.3-beta7

* Novas opções `path` e `headers` para a saída HTTP
* Suporte a vários usuários na entrada Shadowsocks com AEAD legado
* Correções e melhorias

#### 1.2.4

* Correções e melhorias

#### 1.3-beta6

* Correção da reconexão do WireGuard
* Nova verificação do URLTest após alterações na rede
* Correções de erros e atualização das dependências

#### 1.3-beta5

* Compatibilidade da Clash API com a API do Clash.Meta
* Download do Yacd-meta por padrão quando o diretório `external_ui` especificado para o Clash está vazio
* Opções de caminho e cabeçalhos para a saída HTTP
* Correções e melhorias

#### 1.3-beta4

* Correções de erros

#### 1.3-beta2

* Download do clash-dashboard quando o diretório `external_ui` especificado para o Clash está vazio
* Correções de erros e atualização das dependências

#### 1.3-beta1

* Suporte ao [mapeamento reverso de DNS](/configuration/dns#reverse_mapping)
* Suporte ao [roteamento L3](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/configuration/route/ip-rule.md) **1**
* Nova ação `rewrite_ttl` para regras de DNS
* Suporte a [FakeIP](/configuration/dns/fakeip/) **2**
* Nova opção `store_fakeip` da Clash API
* Suporte a vários pares na saída [WireGuard](/configuration/outbound/wireguard#peers)
* Detecção de loopback

*1*:

No momento, é possível usá-lo para [encaminhar conexões diretamente para o WireGuard](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/examples/wireguard-direct.md) ou bloquear conexões na camada IP.

*2*:

Consulte as [perguntas frequentes](https://github.com/SagerNet/sing-box/blob/v1.3.0/docs/faq/fakeip.md) para saber mais.

#### 1.2.3

* Apresentação do nosso [novo cliente para Android](/clients/android/)
* Melhorias no NAT de destino de UDP para domínios
* Atualização do protocolo Reality
* Correção do cálculo do TTL das respostas DNS
* Correção da compatibilidade do transporte HTTP do V2Ray
* Correções de erros e atualização das dependências

#### 1.2.2

* Aceitação da saída `any` em regras de DNS **1**
* Correções de erros e atualização das dependências

*1*:

Agora você pode usar a regra de saída `any` para identificar consultas de endereços de servidores, em vez de informar todos os domínios dos servidores na regra `domain`.

#### 1.2.1

* Correção da ausência do host padrão nas solicitações do transporte HTTP do V2Ray
* Limpeza do cache DNS do macOS ao iniciar ou encerrar o TUN
* Correção da compatibilidade da interceptação de DNS do TUN com o systemd-resolved

### 1.2.0

* Correções de erros e atualização das dependências

Principais alterações desde a versão 1.1

* Apresentação do nosso [novo cliente para iOS](/clients/apple/)
* Introdução da [versão 2 do protocolo UDP sobre TCP](/configuration/shared/udp-over-tcp/)
* Novas [opções de plataforma](/configuration/inbound/tun#platform) para a entrada TUN
* Suporte à [versão 3 do protocolo ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Suporte ao [servidor VLESS](/configuration/inbound/vless/) e a [vision](/configuration/outbound/vless#flow)
* Suporte a [TLS Reality](/configuration/shared/tls/)
* Novo [serviço NTP](/configuration/ntp/)
* Suporte ao [servidor DNS DHCP](/configuration/dns/server/)
* Suporte à [validação da chave do host](/configuration/outbound/ssh/) no SSH
* Novo item [query_type](/configuration/dns/rule/) para regras de DNS
* Suporte a fallback no transporte V2Ray
* Suporte a servidores TLS personalizados nos transportes V2Ray baseados em HTTP
* Suporte a verificações de integridade nos transportes V2Ray baseados em HTTP
* Suporte a várias configurações

#### 1.2-rc1

* Correções de erros e atualização das dependências

#### 1.2-beta10

* Suporte a várias configurações **1**
* Correções de erros e atualização das dependências

*1*:

Agora você pode passar o parâmetro `--config` ou `-c` várias vezes ou usar o novo parâmetro `--config-directory` ou `-C` para carregar todos os arquivos de configuração de um diretório.

Os arquivos de configuração carregados são ordenados por nome. Para controlar a ordem de mesclagem, adicione um prefixo numérico ao nome do arquivo.

#### 1.1.7

* Melhorias na estabilidade do servidor VMess
* Correção da identificação incorreta da interface padrão por `auto_detect_interface` no Windows
* Correções de erros e atualização das dependências

#### 1.2-beta9

* Introdução da [versão 2 do protocolo UDP sobre TCP](/configuration/shared/udp-over-tcp/)
* Suporte a verificações de integridade nos transportes V2Ray baseados em HTTP
* Remoção do limite de tamanho de short_id na configuração TLS do Reality
* Correções de erros e atualização das dependências

#### 1.2-beta8

* Atualização das bibliotecas Reality e uTLS
* Correção da identificação incorreta da interface padrão por `auto_detect_interface` no Windows

#### 1.2-beta7

* Correção da incompatibilidade entre o subprotocolo vision do VLESS e o cliente Xray-core
* Melhorias na estabilidade do servidor VMess

#### 1.2-beta6

* Apresentação do nosso [novo cliente para iOS](/clients/apple/)
* Novas [opções de plataforma](/configuration/inbound/tun#platform) para a entrada TUN
* Suporte a servidores TLS personalizados nos transportes V2Ray baseados em HTTP
* Novos comandos generate
* Ativação de XUDP por padrão no VLESS
* Atualização do servidor Reality
* Atualização do protocolo vision
* Correção do [fluxo de usuário no servidor VLESS](/configuration/inbound/vless#usersflow)
* Correções de erros
* Atualização das dependências

#### 1.2-beta5

* Suporte ao [servidor VLESS](/configuration/inbound/vless/) e a [vision](/configuration/outbound/vless#flow)
* Suporte a [TLS Reality](/configuration/shared/tls/)
* Correção da correspondência de endereços privados

#### 1.1.6

* Melhorias nas solicitações VMess
* Correção do redirecionamento IPv6 no Linux
* Correção da correspondência de endereços privados no GeoIP
* Correção da análise de mensagens UDP do Hysteria
* Correção da resposta ao comando CONNECT do SOCKS
* Desativação da proteção do cabeçalho VMess quando o transporte está ativado
* Atualização do número de versão e do salt inicial do QUIC v2

#### 1.2-beta4

* Novo [serviço NTP](/configuration/ntp/)
* Suporte a vários nomes de servidor e vários usuários no ShadowTLS
* Suporte ao modo estrito no ShadowTLS v3
* Suporte a uTLS no ShadowTLS v3

#### 1.2-beta3

* Atualização do número de versão e do salt inicial do QUIC v2
* Correção da implementação do ShadowTLS v3

#### 1.2-beta2

* Suporte à [versão 3 do protocolo ShadowTLS](https://github.com/ihciah/shadow-tls/blob/master/docs/protocol-v3-en.md)
* Suporte a fallback no transporte V2Ray
* Correção da análise de mensagens UDP do Hysteria
* Correção da resposta ao comando CONNECT do SOCKS
* Desativação da proteção do cabeçalho VMess quando o transporte está ativado

#### 1.2-beta1

* Suporte ao [servidor DNS DHCP](/configuration/dns/server/)
* Suporte à [validação da chave do host](/configuration/outbound/ssh/) no SSH
* Novo item [query_type](/configuration/dns/rule/) para regras de DNS
* Nova API de [estatísticas de usuários](/configuration/experimental/v2ray-api/#statsusers) do V2Ray
* Nova API de consultas DNS do Clash
* Melhorias nas solicitações VMess
* Correção do redirecionamento IPv6 no Linux
* Correção da correspondência de endereços privados no GeoIP

#### 1.1.5

* Suporte a Go 1.20
* Correção do valor padrão de DF na entrada
* Correção do roteamento por auth_user na entrada Naive
* Correção do cabeçalho gRPC lite
* Comparação de domínios sem distinção entre maiúsculas e minúsculas nas regras de roteamento

#### 1.1.4

* Correção do registro de DNS
* Correção da gravação em uma conexão h2 já encerrada
* Correção da criação de transporte DNS UDP a partir de um endereço IPv6 literal

#### 1.1.2

* Correção da autenticação do proxy HTTP
* Correção da identificação do usuário na conexão de pacotes sobre fluxo
* Correção do TTL das respostas DNS
* Correção da substituição de conexões de pacotes
* Preservação da lista de exceções do proxy do sistema
* Melhorias no registro de DNS

#### 1.1.1

* Correção da configuração do ACME
* Correção da conexão de pacotes do VMess
* Supressão do erro do quic-go ao definir DF

#### 1.1

* Correção do fechamento do cache do Clash

Principais alterações desde a versão 1.0

* Suporte ao uso com o VpnService do Android
* Suporte a TUN na saída WireGuard
* Nova pilha TUN do sistema
* Novo filtro de comentários na configuração
* Nova opção para tornar facultativo o cabeçalho do protocolo PROXY
* Suporte ao modo Clash e à persistência
* Suporte a ECH e uTLS nas opções de TLS de saída
* Integração de simple-obfs e v2ray-plugin
* Nova saída ShadowsocksR
* Nova saída VLESS e suporte a XUDP
* Eliminação da espera pela resposta ao handshake TCP do Hysteria
* Suporte a Mux do V2Ray em todas as entradas
* Suporte a XUDP no VMess
* Melhorias na gravação de dados WebSocket
* Melhorias na gravação de respostas do TProxy
* Correção do vazamento de DNS causado pelo comportamento padrão da resolução de DNS do Windows em sistemas com várias interfaces de rede
* Nova opção de escuta sniff_timeout
* Suporte a rotas personalizadas no TUN
* Nova opção para personalizar os bytes reservados do WireGuard
* Separação de bind_address em opções para IPv4 e IPv6
* Suporte a ShadowTLS v1 e v2

#### 1.1-rc1

* Correção da configuração TLS do servidor h2
* Correção de travamento ao informar um método inválido na entrada Shadowsocks com vários usuários
* Correção da escuta UDP
* Correção da verificação de pacotes inválidos no macOS

#### 1.1-beta18

* Reforço da proteção do servidor ShadowTLS contra sondagens ativas **1**

**1**:

A opção `fallback_after` foi removida.

#### 1.1-beta17

* Correção do servidor ShadowTLS **1**

*1*:

Nova opção [fallback_after](https://github.com/SagerNet/sing-box/blob/ffd54eef6c71a4e847d53fb38d3622d689ea026d/docs/configuration/inbound/shadowtls.md#fallback_after).

#### 1.0.7

* Suporte ao novo prazo limite de x/h2
* Correção da cópia por pipe
* Correção da descriptografia de pacotes XPlus
* Correção da correspondência de nomes de processo no macOS Ventura
* Correção do keep-alive do smux
* Correção do buffer de solicitações do VMess
* Correção do transporte h2c
* Correção do GeoIP do Tor
* Correção da conexão UDP do cliente Mux
* Correção da estratégia padrão de transporte DNS

#### 1.1-beta16

* Melhorias no servidor ShadowTLS
* Correção da estratégia padrão de transporte DNS
* Atualização de uTLS para v1.2.0

#### 1.1-beta15

* Suporte ao novo prazo limite de x/h2
* Correção da conexão UDP do cliente Mux
* Correção do buffer de DNS
* Correção das novas tentativas de consulta DNS por QUIC
* Correção da criação da configuração TLS
* Correção do ALPN no WebSocket
* Correção do GeoIP do Tor

#### 1.1-beta14

* Suporte a vários usuários na entrada Hysteria **1**
* Suporte a clientes TLS personalizados no gRPC padrão
* Correção do keep-alive do smux
* Correção do buffer de solicitações do VMess
* Correção do comportamento padrão do servidor DNS local
* Correção do transporte h2c

*1*:

Os campos `auth` e `auth_str` foram substituídos pelo campo `users`.

#### 1.1-beta13

* Nova opção para personalizar o número de workers na saída WireGuard
* Separação de bind_address em opções para IPv4 e IPv6
* Transferência do gerenciamento da WFP para o roteamento estrito
* Correção de um panic ao fechar a saída WireGuard
* Correção da correspondência de nomes de processo no macOS Ventura
* Correção da migração de conexões QUIC por @HyNetwork
* Correção do tratamento do SNI do cliente QUIC por @HyNetwork

#### 1.1-beta12

* Correção da configuração do uTLS
* Atualização de quic-go para v0.30.0
* Atualização de cloudflare-tls para go1.18.7

#### 1.1-beta11

* Nova opção para personalizar os bytes reservados do WireGuard
* Correção do ShadowTLS v2
* Correção do transporte DNS h3
* Correção da cópia por pipe
* Correção da descriptografia de pacotes XPlus
* Correção da API do V2Ray
* Supressão do erro de ausência de rede
* Melhorias no transporte DNS local

#### 1.1-beta10

* Nova opção de escuta [sniff_timeout](/configuration/shared/listen#sniff_timeout)
* Suporte a [rotas personalizadas](/configuration/inbound/tun#inet4_route_address) no TUN **1**
* Correção do monitor de interfaces
* Correção do espaço reservado para cabeçalhos WebSocket
* Correção do handshake uTLS
* Correção da saída SSH
* Correção da detecção de ClientHello QUIC fragmentado
* Correção de DF no Hysteria
* Correção de estouro no Naive
* Verificação do destino antes da conexão UDP
* Atualização de uTLS para v1.1.5
* Atualização de tfo-go para v2.0.2
* Atualização de fsnotify para v1.6.0
* Atualização de grpc para v1.50.1

*1*:

A opção `strict_route` foi removida no Windows.

#### 1.0.6

* Correção da saída SSH
* Correção da detecção de ClientHello QUIC fragmentado
* Correção de estouro no Naive
* Verificação do destino antes da conexão UDP

#### 1.1-beta9

* Correção do roteamento no Windows **1**
* Nova [API de estatísticas do V2Ray](/configuration/experimental/v2ray-api/)
* Suporte a ShadowTLS v2 **2**
* Correções e melhorias

**1**:

* Correção do vazamento de DNS causado pelo [comportamento padrão da resolução de DNS com várias interfaces de rede](https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2008-R2-and-2008/dd197552%28v%3Dws.10%29) do Windows
* Limpeza do cache DNS do Windows ao iniciar ou encerrar

**2**:

Consulte [Entrada ShadowTLS](/configuration/inbound/shadowtls#version) e [Saída ShadowTLS](/configuration/outbound/shadowtls#version).

#### 1.1-beta8

* Correção de vazamentos no encerramento
* Melhorias na gravação de dados WebSocket
* Melhorias na gravação de respostas do TProxy
* Melhorias no processamento de 4in6
* Correção dos plugins do Shadowsocks
* Correção da ausência do endereço de origem na conexão de transporte
* Correção da conexão de saída SOCKS5 com FQDN
* Correção da leitura do endereço de origem no grpc-go

#### 1.0.5

* Correção da ausência do endereço de origem na conexão de transporte
* Correção da conexão de saída SOCKS5 com FQDN
* Correção da leitura do endereço de origem no grpc-go

#### 1.1-beta7

* Suporte a Mux do V2Ray e XUDP na entrada VMess
* Suporte a XUDP na saída VMess
* Desativação de DF por padrão na saída direct
* Correção de erros em 1.1-beta6

#### 1.1-beta6

* Nova [saída URLTest](/configuration/outbound/urltest/)
* Correção de erros em 1.1-beta5

#### 1.1-beta5

* Exibição das tags no comando version
* Redirecionamento da saudação do Clash para a interface externa
* Transferência da implementação do ShadowsocksR para o Clash
* gVisor opcional **1**
* Refatoração para usar miekg/dns
* Refatoração do controle de vinculação
* Correção da compilação com go1.18
* Correção de store-selected do Clash
* Correção do fechamento de conexões gRPC
* Correção da lógica de correspondência das regras de porta
* Correção do tipo de proxy na Clash API

*1*:

A tag de build `no_gvisor` foi substituída por `with_gvisor`.

A pilha TUN padrão passou a ser system.

#### 1.0.4

* Correção do fechamento de conexões gRPC
* Correção da lógica de correspondência das regras de porta
* Correção do tipo de proxy na Clash API

#### 1.1-beta4

* Integração dos [plugins do Shadowsocks](/configuration/outbound/shadowsocks#plugin) simple-obfs e v2ray-plugin
* Nova [saída ShadowsocksR](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/configuration/outbound/shadowsocksr.md)
* Suporte a [saída VLESS e XUDP](/configuration/outbound/vless/)
* Eliminação da espera pela resposta ao handshake TCP do Hysteria
* Correção do cliente SOCKS4
* Correção da entrada Hysteria
* Correção da gravação concorrente

#### 1.0.3

* Correção do cliente SOCKS4
* Correção da entrada Hysteria
* Correção da gravação concorrente

#### 1.1-beta3

* Correção do uso de um cliente TLS personalizado no cliente HTTP/2
* Correção de erros em 1.1-beta2

#### 1.1-beta2

* Suporte ao modo Clash e à persistência **1**
* Suporte a ECH e uTLS nas opções de TLS de saída **2**
* Correção da solicitação SOCKS4
* Correção do tratamento de resultados DNS vazios

*1*:

Agora é possível alternar entre modos pela Clash API e usar `store-selected`. Consulte [Experimental](/configuration/experimental/).

*2*:

ECH (Encrypted Client Hello) é uma extensão TLS que permite ao cliente criptografar a primeira parte da mensagem ClientHello. Consulte [TLS#ECH](/configuration/shared/tls/#campos-de-ech-ech-fields).

O uTLS é um fork de “crypto/tls” que oferece resistência à identificação pela assinatura do ClientHello. Consulte [TLS#uTLS](/configuration/shared/tls#utls).

#### 1.0.2

* Correção da solicitação SOCKS4
* Correção do tratamento de resultados DNS vazios

#### 1.1-beta1

* Suporte ao uso com o VpnService do Android **1**
* Suporte a TUN na saída WireGuard **2**
* Nova pilha TUN do sistema **3**
* Novo filtro de comentários na configuração **4**
* Nova opção para tornar facultativo o cabeçalho do protocolo PROXY
* Suporte ao fechamento parcial de conexões no smux
* Ativação de DF por padrão no UDP **5**
* Definição da MTU padrão do TUN como 9000
* Atualização de gVisor para 20220905.0

*1*:

Nas versões anteriores, a VPN do Android não funcionava com o TUN ativado.

Agora é possível usar TUN sobre VPN e VPN sobre TUN. Consulte [Entrada TUN](/configuration/inbound/tun#auto_route).

*2*:

Nas versões anteriores, a saída WireGuard dependia da interface virtual do gVisor, que tinha desempenho inferior.

Com o suporte automático à interface do sistema, a saída atinge o mesmo desempenho do wireguard-go.

*3*:

Não depende do gVisor e tem melhor desempenho em alguns casos.

É menos compatível e pode não estar disponível em alguns ambientes.

*4*:

Agora há suporte para arquivos de configuração JSON com comentários.

*5*:

A fragmentação UDP agora é bloqueada por padrão.

O shadowsocks-libev, o shadowsocks-rust e o quic-go também desativam a segmentação por padrão.

Consulte [Campos de discagem](/configuration/shared/dial#udp_fragment) e [Campos de escuta](/configuration/shared/listen#udp_fragment).

#### 1.0.1

* Correção da correspondência de endereços 4in6 em ip_cidr
* Correção do formato do nível de registro na Clash API
* Correção de tipo de proxy desconhecido na Clash API

#### 1.0

* Correção da reconexão do WireGuard
* Correção da entrada Naive
* Correção da mensagem de erro de formatação JSON
* Correção do tratamento do sinal de encerramento do VMess
* Correção de erro de fluxo no Hysteria
* Correção do fechamento do socket de escuta em caso de falha do proxyproto

#### 1.0-rc1

* Correção da gravação da data e hora nos registros
* Correção da gravação de zero
* Correção das conexões paralelas na saída direct
* Correção da gravação de dados UDP no Trojan
* Correção do roteamento de DNS
* Suporte a atributos no Geosite
* Atualização da documentação dos [campos de discagem](/configuration/shared/dial/)

#### 1.0-beta3

* Suporte a [entradas encadeadas](/configuration/shared/listen#detour)
* Novo item de regra process_path
* Suporte a redirecionamento no macOS
* Novas seções de [entrada](/configuration/inbound/shadowtls/), [saída](/configuration/outbound/shadowtls/) e [exemplos](https://github.com/SagerNet/sing-box/blob/v1.1.0/docs/examples/shadowtls.md) do ShadowTLS
* Correção da busca por pacotes Android para usuários que não são proprietários do dispositivo
* Correção da condição de tipo de socksaddr
* Correção do estado da sessão smux
* Reorganização da documentação de entradas e saídas
* Pequenas correções

#### 1.0-beta2

* Nova opção strict_route para a [entrada TUN](/configuration/inbound/tun#strict_route)
* Suporte a packetaddr na [saída VMess](/configuration/outbound/vmess/#packet_encoding)
* Nova implementação alternativa de gRPC com melhor desempenho
* Nova [imagem Docker](https://github.com/SagerNet/sing-box/pkgs/container/sing-box)
* Correção da substituição do destino na detecção de protocolos

#### 1.0-beta1

* Versão inicial

##### 2022/08/26

* Correção do roteamento IPv6 no Linux
* Correção da leitura de mensagens DNS

##### 2022/08/25

* Uso de zero em vez de auto no VMess com TLS ativado
* Suporte a fallback do Trojan para ALPN
* Melhorias na regra ip_cidr
* Correção da formatação de bind_address
* Correção do proxy HTTP com respostas compactadas
* Correção do roteamento de conexões

##### 2022/08/24

* Correção do preenchimento no Naive
* Correção do caminho de busca no Unix
* Correção do fechamento de conexões não duplex
* Suporte a EAB no ACME
* Correção do fechamento prematuro no Windows e da captura de qualquer erro
* Tradução inicial da documentação para chinês simplificado (zh-CN)

##### 2022/08/23

* Suporte ao [transporte V2Ray](/configuration/shared/v2ray-transport/) no VMess e no Trojan
* Aceitação de solicitações HTTP sem criptografia na entrada Naive (agora compatível com nginx)
* Suporte ao protocolo PROXY
* Liberação de memória após a inicialização
* Análise de X-Forward-For nas solicitações HTTP
* Tratamento do sinal SIGHUP

##### 2022/08/22

* Nova opção de estratégia para cada [servidor DNS](/configuration/dns/server/)
* Inclusão do endereço de vinculação nas opções de saída

##### 2022/08/21

* Nova [saída Tor](/configuration/outbound/tor/)
* Nova [saída SSH](/configuration/outbound/ssh/)

##### 2022/08/20

* Tentativa de extrair o IP do campo FQDN de socksaddr
* Correção da leitura de pacotes no Android 12
* Correção do roteamento em alguns dispositivos Android
* Melhorias na busca de processos no Linux
* Correção da gravação da solicitação de autenticação por nome de usuário e senha no SOCKS5
* As conexões com destino privado deixam de ser vinculadas à interface.
* Novo [fallback de conexão do Trojan](/configuration/inbound/trojan#fallback)

##### 2022/08/19

* Novas [entrada](/configuration/inbound/hysteria/) e [saída](/configuration/outbound/hysteria/) Hysteria
* Novo [emissor de certificados TLS ACME](/configuration/shared/tls/)
* Leitura da configuração pela entrada padrão (-c stdin)
* Atualização de gVisor para 20220815.0

##### 2022/08/18

* Correção da busca de processos com a pilha lwIP
* Correção de travamento no servidor Shadowsocks
* Correção de travamento do TUN no Darwin
* Correção da gravação de registros em arquivo

##### 2022/08/17

* Melhorias nos transportes DNS assíncronos

##### 2022/08/16

* Novo item ip_version para regras de roteamento e de DNS
* Nova saída [WireGuard](/configuration/outbound/wireguard/)

##### 2022/08/15

* Suporte a regras de UID, usuário Android e pacote no roteamento do [TUN](/configuration/inbound/tun/).

##### 2022/08/13

* Correção da gravação concorrente de DNS

##### 2022/08/12

* Melhorias de desempenho
* Nova opção UoT para a saída [SOCKS](/configuration/outbound/socks/)

##### 2022/08/11

* Nova opção UoT para a saída [Shadowsocks](/configuration/outbound/shadowsocks/) e suporte a UoT em todas as entradas

##### 2022/08/10

* Nova entrada [Naive](/configuration/inbound/naive/) com todos os recursos
* Correção da opção de servidor DNS padrão por iKirby [#9]

##### 2022/08/09

Não há registro de alterações anterior.

[#9]: https://github.com/SagerNet/sing-box/pull/9
