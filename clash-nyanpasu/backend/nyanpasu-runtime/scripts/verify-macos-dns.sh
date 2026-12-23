#!/bin/sh
# Checks the system DNS takeover of a running app or service on macOS.
#
#   scripts/verify-macos-dns.sh active     # TUN on, core running
#   scripts/verify-macos-dns.sh restored   # core stopped, or TUN off
#
# `active` expects the default fake-ip-range (198.18.0.0/15) and a domain that
# fake-ip-filter does not exclude; pass another one as the second argument.
set -eu

key=State:/Network/Service/nyanpasu-dns/DNS
domain=${2:-example.com}
first=$(scutil --dns | awk '/^resolver #2|scoped queries/ { exit } /nameserver\[0\]/ { print $3 }')
stored=$(printf 'show %s\n' "$key" | scutil)

fail() {
    echo "FAIL: $1" >&2
    exit 1
}

echo "resolver #1: ${first:-none}"
case ${1:-} in
active)
    server=$(printf '%s\n' "$stored" | awk '/ServerAddresses/ { getline; print $3; exit }')
    [ -n "$server" ] || fail "$key does not exist"
    [ "$first" = "$server" ] || fail "resolver #1 is not $server"
    # dig reads /etc/resolv.conf; dscacheutil asks mDNSResponder, as apps do.
    dig_answer=$(dig +short +time=3 +tries=1 "$domain" A | tail -n 1)
    app_answer=$(dscacheutil -q host -a name "$domain" | awk '/^ip_address:/ { print $2; exit }')
    for answer in "$dig_answer" "$app_answer"; do
        case $answer in
        198.18.* | 198.19.*) ;;
        *) fail "$domain resolves to '${answer}', not a fake IP" ;;
        esac
    done
    echo "OK: $domain -> $dig_answer (dig), $app_answer (system)"
    ;;
restored)
    case $stored in
    *"No such key"*) ;;
    *) fail "$key still exists" ;;
    esac
    [ "$first" != 127.0.0.1 ] || fail "resolver #1 is still the core"
    echo "OK: the override is gone"
    ;;
*)
    echo "usage: $0 active|restored [domain]" >&2
    exit 2
    ;;
esac
