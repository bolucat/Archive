#!/bin/bash

# rpm erases a replaced package after installing its replacement (lib/order.cc), so its scripts disable the service last.
systemctl preset sing-box-daemon.service

if [ -d /run/systemd/system ]; then
    systemctl start sing-box-daemon.service
fi
