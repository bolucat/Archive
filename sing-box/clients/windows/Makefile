SHELL := bash
.SHELLFLAGS := -o pipefail -c

SING_BOX ?= $(if $(wildcard ../../experimental/libbox/ffi.json),../..,../sing-box)
ARCH ?= x64
VERSION ?= $(shell sed -n 's/.*<Version>\(.*\)<\/Version>.*/\1/p' Directory.Build.props)
SOURCE := build/SFW-win-$(ARCH)

.PHONY: libbox drivers build setup release

libbox: drivers
	$(MAKE) -C "$(SING_BOX)" lib_windows OUT="$(CURDIR)/build" VERSION="$(VERSION)"
	@set -e; for arch in amd64 arm64; do \
		case $$arch in amd64) rid=win-x64;; arm64) rid=win-arm64;; esac; \
		dir=$$(go -C "$(SING_BOX)" list -tags with_purego -f '{{.Dir}}' github.com/sagernet/cronet-go/lib/windows_$$arch); \
		cp -f "$$dir/libcronet.dll" build/native/$$rid/; \
		cp -f "$$dir/LICENSE" build/native/$$rid/licenses/cronet.txt; \
	done

drivers:
	@set -e; \
	usbip=$$(go -C "$(SING_BOX)" list -f '{{.Module.Dir}}' github.com/sagernet/sing-usbip/driverassets); \
	for arch in amd64 arm64; do \
		case $$arch in amd64) rid=win-x64;; arm64) rid=win-arm64;; esac; \
		dst="build/native/$$rid"; \
		mkdir -p "$$dst/licenses"; \
		for driver in vboxusb usbipvhci; do \
			src="$$usbip/internal/$$driver/assets/$$arch"; \
			cp -f "$$src/"*.sys "$$src/"*.inf "$$src/"*.cat "$$dst/"; \
		done; \
		cp -f "$$usbip/internal/vboxusb/assets/$$arch/"*.license "$$dst/licenses/"; \
		cp -f "$$usbip/internal/usbipvhci/assets/LICENSE.txt" "$$dst/licenses/usbip-win2.txt"; \
	done
	cp -f "$(SING_BOX)/common/windivert/assets/WinDivert64.sys" build/native/win-x64/
	cp -f "$(SING_BOX)/common/windivert/assets/LICENSE.txt" build/native/win-x64/licenses/WinDivert.txt

build: libbox
	powershell.exe -NoProfile -File ./Build.ps1 -Architecture $(ARCH) -Version "$(VERSION)"

release: build
	$(MAKE) setup ARCH=$(ARCH) VERSION="$(VERSION)"

build/installer/InstallerSupport.exe: Installer/Support/InstallerSupport.csproj $(wildcard Installer/Support/*.cs)
	dotnet build $< -c Release -o build/installer

setup: $(SOURCE)/SFW.exe $(SOURCE)/SFW.Service.exe build/installer/InstallerSupport.exe
	dotnet run --file Installer/PrepareInstaller.cs -- $(SOURCE) build/uninstall-$(ARCH).nsh
	makensis -V2 -INPUTCHARSET UTF8 -DARCH=$(ARCH) -DVERSION=$(VERSION) -DFILE_VERSION=$(firstword $(subst -, ,$(VERSION))).0 \
		-DSIZE_KB=$$(du -sk $(SOURCE) | cut -f1) Installer/SFW.nsi
