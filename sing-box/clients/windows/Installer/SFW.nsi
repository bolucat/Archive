Unicode true
ManifestDPIAware true
ManifestSupportedOS Win10
RequestExecutionLevel admin
SetCompressor /SOLID lzma
SetCompressorDictSize 32
SetDateSave off
SetFont "Segoe UI" 9

!include MUI2.nsh
!include LogicLib.nsh
!include x64.nsh
!include WinVer.nsh

!define PRODUCT "sing-box"
!define PRODUCT_ID "b04debae-1e49-5a92-ae01-360bcd3e85c5"
!define PREVIOUS_ID "b6d2f0ca-087a-57c9-83bc-d950658cb858"
!define UNINSTALL_ROOT "Software\Microsoft\Windows\CurrentVersion\Uninstall"
!define UNINSTALL_KEY "${UNINSTALL_ROOT}\${PRODUCT_ID}"
!define UNINSTALL_EXE "Uninstall sing-box.exe"
!define PROTOCOL "Software\Classes\sing-box"
!define PROFILE "Software\Classes\sing-box profile"
!define COMMAND '"$INSTDIR\SFW.exe" "%1"'
!define OLD_COMMAND '"$previousInstallDir\sing-box.exe" "%1"'
!define SOURCE "..\build\SFW-win-${ARCH}"
!define MUI_ICON "..\SFW\Assets\icon.ico"
!define MUI_UNICON "..\SFW\Assets\icon.ico"

!if /FileExists "..\signing.local.json"
  !define SIGN_COMMAND 'powershell.exe -NoProfile -NonInteractive -ExecutionPolicy RemoteSigned -File "..\Sign.ps1"'
  !system '${SIGN_COMMAND} "${SOURCE}\SFW.exe" "${SOURCE}\SFW.Service.exe" "${SOURCE}\Libbox.dll" \
    "${SOURCE}\libcronet.dll" "${SOURCE}\ghostty-windows.dll" "${SOURCE}\e_sqlite3.dll" "..\build\installer\InstallerSupport.exe"' = 0
  !uninstfinalize '${SIGN_COMMAND} "%1"' = 0
  !finalize '${SIGN_COMMAND} "%1"' = 0
!endif

Name "sing-box"
BrandingText " "
OutFile "..\build\SFW-${VERSION}-${ARCH}.exe"
InstallDir "$PROGRAMFILES64\sing-box"
VIProductVersion "${FILE_VERSION}"
VIAddVersionKey /LANG=1033 "ProductName" "sing-box"
VIAddVersionKey /LANG=1033 "ProductVersion" "${VERSION}"
VIAddVersionKey /LANG=1033 "FileVersion" "${VERSION}"
VIAddVersionKey /LANG=1033 "FileDescription" "sing-box for Windows Setup"
VIAddVersionKey /LANG=1033 "CompanyName" "SagerNet"
VIAddVersionKey /LANG=1033 "LegalCopyright" "Copyright © nekohasekai"

!define APP_FILENAME "sing-box"
!if "${ARCH}" == "x64"
  !define APP_64
!else if "${ARCH}" == "arm64"
  !define APP_ARM64
!else
  !error "Unsupported architecture"
!endif

!include FileFunc.nsh
!include nsDialogs.nsh
!include WinMessages.nsh
!include StrFunc.nsh
${StrStr}
!include InstallOptions.nsh
!include Service.nsh

Var Staging
Var Previous
Var Switched
Var HasPrevious

ShowInstDetails show
ShowUninstDetails show
!define MUI_HEADERIMAGE
!define MUI_HEADERIMAGE_BITMAP "installerHeader.bmp"
!define MUI_WELCOMEFINISHPAGE_BITMAP "installerSidebar.bmp"
!define MUI_ABORTWARNING
!insertmacro customWelcomePage
!define MUI_PAGE_CUSTOMFUNCTION_PRE skipAcceptedLicensePage
!insertmacro MUI_PAGE_LICENSE "..\LICENSE"
!insertmacro customPageAfterChangeDir
!insertmacro MUI_PAGE_INSTFILES
Var finishRunCheckbox
!define MUI_FINISHPAGE_SHOWREADME
!define MUI_FINISHPAGE_SHOWREADME_TEXT "$(createDesktopShortcut)"
!define MUI_FINISHPAGE_SHOWREADME_FUNCTION CreateDesktopShortcut
!define MUI_PAGE_CUSTOMFUNCTION_SHOW ShowFinishOptions
!define MUI_PAGE_CUSTOMFUNCTION_LEAVE LeaveFinishOptions
!insertmacro MUI_PAGE_FINISH
!insertmacro customUnWelcomePage
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_UNPAGE_FINISH
!insertmacro MUI_LANGUAGE "English"
!insertmacro MUI_LANGUAGE "SimpChinese"
!insertmacro MUI_LANGUAGE "TradChinese"
!insertmacro MUI_LANGUAGE "Russian"
!insertmacro MUI_LANGUAGE "Farsi"
!include /CHARSET=UTF8 Strings.nsh

!macro Initialize
  SetRegView 64
  SetShellVarContext all
  System::Call 'kernel32::CreateMutexW(p 0, i 0, w "Global\SagerNet.SFW.Setup") p .r0 ?e'
  Pop $1
  ${If} $1 == 183
    MessageBox MB_ICONSTOP "Another sing-box setup is running." /SD IDOK
    Abort
  ${EndIf}
  InitPluginsDir
  File /oname=$PLUGINSDIR\InstallerSupport.exe "..\build\installer\InstallerSupport.exe"
!macroend

Function ReadInstallLocation
  ReadRegStr $previousInstallDir HKLM "Software\${PRODUCT_ID}" "InstallLocation"
  ${If} $previousInstallDir == ""
    ReadRegStr $previousInstallDir HKLM "Software\${PREVIOUS_ID}" "InstallLocation"
  ${EndIf}
FunctionEnd

Function .onInit
  ${IfNot} ${AtLeastWin10}
  ${OrIfNot} ${AtLeastBuild} 19041
    MessageBox MB_ICONSTOP "Windows 10 version 2004 or later is required." /SD IDOK
    Abort
  ${EndIf}
  !insertmacro Initialize
  File /oname=$PLUGINSDIR\check-legacy-data.ps1 "check-legacy-data.ps1"
  Call SFWResolveServiceUser
  Call ReadInstallLocation
  ${If} $previousInstallDir == ""
    SetRegView 32
    Call ReadInstallLocation
    SetRegView 64
  ${EndIf}
  ${If} $previousInstallDir == ""
    StrCpy $previousInstallDir "$INSTDIR"
  ${EndIf}
  ${If} ${FileExists} "$previousInstallDir\${UNINSTALL_EXE}"
    ${If} ${FileExists} "$previousInstallDir\sing-box.exe"
    ${OrIf} ${FileExists} "$previousInstallDir\SFW.exe"
      StrCpy $INSTDIR "$previousInstallDir"
    ${Else}
      StrCpy $previousInstallDir ""
    ${EndIf}
  ${Else}
    StrCpy $previousInstallDir ""
  ${EndIf}
  ${GetParameters} $R0
  ClearErrors
  ${GetOptions} $R0 "--updated" $R1
  ${IfNot} ${Errors}
    StrCpy $isUpdated 1
  ${EndIf}
  ClearErrors
  ${GetOptions} $R0 "--force-run" $R1
  ${IfNot} ${Errors}
    StrCpy $forceRun 1
  ${EndIf}
  !insertmacro customInit
FunctionEnd

Function un.onInit
  !insertmacro Initialize
  ReadRegStr $ServiceUserSid HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "ServiceUserSid"
  !insertmacro customUnInit
FunctionEnd

Function Launch
  Exec '"$WINDIR\explorer.exe" "$INSTDIR\SFW.exe"'
FunctionEnd

!macro CreateApplicationShortcut path
  CreateShortcut "${path}" "$INSTDIR\SFW.exe"
  Push $0
  nsExec::Exec '"$PLUGINSDIR\InstallerSupport.exe" shortcut "${path}" "io.nekohasekai.sfw"'
  Pop $0
  Pop $0
!macroend

Function CreateDesktopShortcut
  !insertmacro CreateApplicationShortcut "$DESKTOP\sing-box.lnk"
  System::Call 'shell32::SHChangeNotify(i 0x08000000, i 0, p 0, p 0)'
FunctionEnd

Function ShowFinishOptions
  ${If} $isUpdated == 1
  ${AndIf} $forceRun == 1
    Call Launch
    Quit
  ${EndIf}
  StrCpy $0 0
  ${If} ${FileExists} "$DESKTOP\sing-box.lnk"
    StrCpy $0 1
  ${EndIf}
  SetShellVarContext current
  ${If} ${FileExists} "$DESKTOP\sing-box.lnk"
    StrCpy $0 1
  ${EndIf}
  SetShellVarContext all
  ${If} $0 == 1
    ${NSD_SetState} $mui.FinishPage.ShowReadme ${BST_UNCHECKED}
    ShowWindow $mui.FinishPage.ShowReadme ${SW_HIDE}
    StrCpy $0 90
  ${Else}
    StrCpy $0 100
  ${EndIf}
  ${IfNot} ${RebootFlag}
    ${NSD_CreateCheckBox} 120u $0u 195u 10u "$(MUI_TEXT_FINISH_RUN)"
    Pop $finishRunCheckbox
    SetCtlColors $finishRunCheckbox "${MUI_TEXTCOLOR}" "${MUI_BGCOLOR}"
    ${NSD_SetState} $finishRunCheckbox ${BST_CHECKED}
  ${EndIf}
FunctionEnd

Function LeaveFinishOptions
  ${IfNot} ${RebootFlag}
    ${NSD_GetState} $finishRunCheckbox $0
    ${If} $0 == ${BST_CHECKED}
      Call Launch
    ${EndIf}
  ${EndIf}
FunctionEnd

!macro CloseApplication directory
  DetailPrint "$(checkingRunningApplication)"
  ${Do}
    ClearErrors
    ExecWait '"$PLUGINSDIR\InstallerSupport.exe" close "${directory}" "$ServiceUserSid"' $0
    IfErrors 0 +2
      StrCpy $0 1
    ${If} $0 == 0
      StrCpy $ServiceError ""
      ${Break}
    ${EndIf}
    ${If} $0 != 2
      MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "Could not close sing-box (error $0)." /SD IDCANCEL IDRETRY retryClose
    ${EndIf}
    !insertmacro SFWDiscardStagedService
    ${If} $Staging != ""
      RMDir /r "$Staging"
    ${EndIf}
    SetErrorLevel 2
    Quit
    retryClose:
  ${Loop}
!macroend

!define RUN_KEY "Software\Microsoft\Windows\CurrentVersion\Run"
!macro MigrateLogin name
  ReadRegStr $0 HKU "$ServiceUserSid\${RUN_KEY}" "${name}"
  ${If} $0 == '"$previousInstallDir\sing-box.exe" --start-at-login'
  ${OrIf} $0 == '"$previousInstallDir\sing-box.exe"'
  ${OrIf} $0 == '"$previousInstallDir\SFW.exe" --start-at-login'
  ${OrIf} $0 == '"$previousInstallDir\SFW.exe"'
    DeleteRegValue HKU "$ServiceUserSid\${RUN_KEY}" "${name}"
    WriteRegStr HKU "$ServiceUserSid\${RUN_KEY}" "SFW" '"$INSTDIR\SFW.exe" --start-at-login'
  ${EndIf}
!macroend

!macro RemovePreviousRegistration id
  ReadRegStr $0 HKLM "Software\${id}" "InstallLocation"
  ${If} $0 == "$previousInstallDir"
    DeleteRegKey HKLM "${UNINSTALL_ROOT}\${id}"
    DeleteRegKey HKLM "Software\${id}"
  ${EndIf}
!macroend

!macro RegisterApplication
  WriteRegStr HKLM "Software\Classes\AppUserModelId\io.nekohasekai.sfw" "DisplayName" "sing-box"
  WriteRegStr HKLM "Software\Classes\AppUserModelId\io.nekohasekai.sfw" "IconUri" "$INSTDIR\Assets\icon.ico"
  WriteRegStr HKLM "Software\${PRODUCT_ID}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKLM "Software\${PRODUCT_ID}" "ShortcutName" "${PRODUCT}"
  WriteRegStr HKLM "${UNINSTALL_KEY}" "DisplayName" "sing-box for Windows"
  WriteRegStr HKLM "${UNINSTALL_KEY}" "DisplayVersion" "${VERSION}"
  WriteRegStr HKLM "${UNINSTALL_KEY}" "Publisher" "SagerNet"
  WriteRegStr HKLM "${UNINSTALL_KEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKLM "${UNINSTALL_KEY}" "DisplayIcon" '"$INSTDIR\SFW.exe",0'
  WriteRegStr HKLM "${UNINSTALL_KEY}" "UninstallString" '"$INSTDIR\${UNINSTALL_EXE}"'
  WriteRegStr HKLM "${UNINSTALL_KEY}" "QuietUninstallString" '"$INSTDIR\${UNINSTALL_EXE}" /S'
  WriteRegDWORD HKLM "${UNINSTALL_KEY}" "EstimatedSize" ${SIZE_KB}
  WriteRegDWORD HKLM "${UNINSTALL_KEY}" "NoModify" 1
  WriteRegDWORD HKLM "${UNINSTALL_KEY}" "NoRepair" 1
  ${If} $hasExistingInstallation == 1
    !insertmacro RemovePreviousRegistration "${PREVIOUS_ID}"
    SetRegView 32
    !insertmacro RemovePreviousRegistration "${PRODUCT_ID}"
    !insertmacro RemovePreviousRegistration "${PREVIOUS_ID}"
    SetRegView 64
  ${EndIf}

  WriteRegStr HKLM "${PROFILE}" "" "sing-box profile"
  WriteRegStr HKLM "${PROFILE}\DefaultIcon" "" '"$INSTDIR\SFW.exe",0'
  WriteRegStr HKLM "${PROFILE}\shell\open\command" "" '${COMMAND}'
  ReadRegStr $0 HKLM "Software\Classes\.bpf" ""
  ${If} $0 == ""
    WriteRegStr HKLM "Software\Classes\.bpf" "" "sing-box profile"
  ${EndIf}
  WriteRegStr HKLM "${PROTOCOL}" "" "URL:sing-box"
  WriteRegStr HKLM "${PROTOCOL}" "URL Protocol" ""
  WriteRegStr HKLM "${PROTOCOL}\DefaultIcon" "" '"$INSTDIR\SFW.exe",0'
  WriteRegStr HKLM "${PROTOCOL}\shell\open\command" "" '${COMMAND}'
  ReadRegStr $0 HKU "$ServiceUserSid\${PROTOCOL}\shell\open\command" ""
  ${If} $0 == '${OLD_COMMAND}'
  ${OrIf} $0 == '"$previousInstallDir\SFW.exe" "%1"'
    WriteRegStr HKU "$ServiceUserSid\${PROTOCOL}\shell\open\command" "" '${COMMAND}'
    WriteRegStr HKU "$ServiceUserSid\${PROTOCOL}\DefaultIcon" "" '"$INSTDIR\SFW.exe",0'
  ${EndIf}
  WriteRegStr HKLM "${TAILDROP_VERB_REGISTRY_KEY}" "" "$(taildropVerb)"
  WriteRegStr HKLM "${TAILDROP_VERB_REGISTRY_KEY}" "Icon" '"$INSTDIR\SFW.exe",0'
  WriteRegStr HKLM "${TAILDROP_VERB_REGISTRY_KEY}" "MultiSelectModel" "Player"
  WriteRegStr HKLM "${TAILDROP_VERB_REGISTRY_KEY}\command" "" '"$INSTDIR\SFW.exe" --taildrop-send="%1"'
  !insertmacro MigrateLogin "io.nekohasekai.sfw"
  !insertmacro MigrateLogin "sing-box"
  !insertmacro MigrateLogin "SFW"

  SetOutPath "$INSTDIR"
  !insertmacro CreateApplicationShortcut "$SMPROGRAMS\sing-box.lnk"
  ${If} ${FileExists} "$DESKTOP\sing-box.lnk"
    Call CreateDesktopShortcut
  ${EndIf}
  SetShellVarContext current
  ${If} ${FileExists} "$SMPROGRAMS\sing-box.lnk"
    !insertmacro CreateApplicationShortcut "$SMPROGRAMS\sing-box.lnk"
  ${EndIf}
  ${If} ${FileExists} "$DESKTOP\sing-box.lnk"
    Call CreateDesktopShortcut
  ${EndIf}
  SetShellVarContext all
  System::Call 'shell32::SHChangeNotify(i 0x08000000, i 0, p 0, p 0)'
!macroend

!macro CheckLegacyData options
  nsExec::ExecToLog '"$SYSDIR\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -ExecutionPolicy Bypass -File "$PLUGINSDIR\check-legacy-data.ps1" -InstallationDirectory "$previousInstallDir" -ApplicationDataDirectory "$previousApplicationDataDirectory" -UserSid "$ServiceUserSid" ${options}'
  Pop $0
!macroend

Function MigrateLegacySettings
  !insertmacro CheckLegacyData ""
  ${If} $0 == 0
    Return
  ${ElseIf} $0 == 2
    StrCpy $ServiceError "Update sing-box for Desktop first to migrate encrypted settings."
    Return
  ${ElseIf} $0 == 5
    StrCpy $ServiceError "An unfinished settings migration left a backup in settings.db.pre-sfw."
    Return
  ${ElseIf} $0 != 1
  ${OrIfNot} ${FileExists} "$PLUGINSDIR\sfw-migration-started"
    StrCpy $ServiceError "Could not read the existing settings (error $0)."
    Return
  ${EndIf}
  Exec '"$WINDIR\explorer.exe" "$previousInstallDir\sing-box.exe"'
  !insertmacro CheckLegacyData "-Wait"
  !insertmacro CloseApplication "$previousInstallDir"
  !insertmacro CheckLegacyData "-Finalize"
  ${If} $0 == 5
    StrCpy $ServiceError "Could not restore settings.db. The original is saved as settings.db.pre-sfw in the application data directory."
  ${ElseIf} $0 != 0
    StrCpy $ServiceError "Could not migrate settings (error $0)."
  ${EndIf}
FunctionEnd

Function CleanPreviousInstallation
  Push $INSTDIR
  StrCpy $INSTDIR "$Previous"
  ${If} ${FileExists} "$INSTDIR\sing-box.exe"
    RMDir /r /REBOOTOK "$INSTDIR\locales"
    RMDir /r /REBOOTOK "$INSTDIR\resources"
    Delete /REBOOTOK "$INSTDIR\chrome_100_percent.pak"
    Delete /REBOOTOK "$INSTDIR\chrome_200_percent.pak"
    Delete /REBOOTOK "$INSTDIR\d3dcompiler_47.dll"
    Delete /REBOOTOK "$INSTDIR\dxcompiler.dll"
    Delete /REBOOTOK "$INSTDIR\dxil.dll"
    Delete /REBOOTOK "$INSTDIR\ffmpeg.dll"
    Delete /REBOOTOK "$INSTDIR\icudtl.dat"
    Delete /REBOOTOK "$INSTDIR\libEGL.dll"
    Delete /REBOOTOK "$INSTDIR\libGLESv2.dll"
    Delete /REBOOTOK "$INSTDIR\LICENSE.electron.txt"
    Delete /REBOOTOK "$INSTDIR\LICENSES.chromium.html"
    Delete /REBOOTOK "$INSTDIR\resources.pak"
    Delete /REBOOTOK "$INSTDIR\sing-box.exe"
    Delete /REBOOTOK "$INSTDIR\snapshot_blob.bin"
    Delete /REBOOTOK "$INSTDIR\v8_context_snapshot.bin"
    Delete /REBOOTOK "$INSTDIR\vk_swiftshader.dll"
    Delete /REBOOTOK "$INSTDIR\vk_swiftshader_icd.json"
    Delete /REBOOTOK "$INSTDIR\vulkan-1.dll"
  ${Else}
    !include "..\build\uninstall-${ARCH}.nsh"
  ${EndIf}
  Delete /REBOOTOK "$INSTDIR\${UNINSTALL_EXE}"
  Pop $INSTDIR
  RMDir /r "$Previous"
  ${If} ${FileExists} "$Previous\*.*"
    Rename "$Previous" "$previousInstallDir.previous"
  ${EndIf}
FunctionEnd

Section "sing-box"
  !insertmacro customInstallBeforeInstallationChanges
  ${If} $INSTDIR != $previousInstallDir
  ${AndIf} ${FileExists} "$INSTDIR\*.*"
    ClearErrors
    RMDir "$INSTDIR"
    ${If} ${Errors}
      StrCpy $ServiceError "$INSTDIR is not empty."
      Goto failed
    ${EndIf}
  ${EndIf}
  DetailPrint "$(copyingApplicationFiles)"
  ${GetParent} "$INSTDIR" $1
  ClearErrors
  CreateDirectory "$1"
  IfErrors stageFailed
  GetTempFileName $Staging "$1"
  IfErrors stageFailed
  Delete "$Staging"
  SetOutPath "$Staging"
  IfErrors stageFailed
  File /r "${SOURCE}\*"
  WriteUninstaller "$Staging\${UNINSTALL_EXE}"
  IfErrors stageFailed
  SetOutPath "$PLUGINSDIR"
  !insertmacro SFWStageService failed
  ${If} $hasExistingInstallation == 1
    ${GetParent} "$previousInstallDir" $1
    ClearErrors
    GetTempFileName $Previous "$1"
    IfErrors stageFailed
    Delete "$Previous"
    IfErrors stageFailed
    !insertmacro CloseApplication "$previousInstallDir"
  ${EndIf}
  ${If} $migrateExistingData == ${BST_CHECKED}
  ${AndIf} $legacyInstallation == 1
    Call MigrateLegacySettings
    ${If} $ServiceError != ""
      Goto failed
    ${EndIf}
  ${EndIf}
  DetailPrint "$(stoppingService)"
  !insertmacro SFWPrepareService rollback
  !insertmacro PrepareData
  ${If} $hasExistingInstallation == 1
    DetailPrint "$(removingPreviousVersion)"
    ClearErrors
    Rename "$previousInstallDir" "$Previous"
    IfErrors swapFailed
    StrCpy $HasPrevious 1
  ${EndIf}
  ClearErrors
  Rename "$Staging" "$INSTDIR"
  IfErrors swapFailed
  StrCpy $Switched 1
  !insertmacro SFWInstallService rollback
  !insertmacro CommitData
  !insertmacro RegisterApplication
  ${If} $HasPrevious == 1
    Call CleanPreviousInstallation
  ${EndIf}
  ${If} ${Silent}
  ${AndIf} $forceRun == 1
    Call Launch
  ${EndIf}
  Goto done

  swapFailed:
    StrCpy $ServiceError "Could not replace the application files in $INSTDIR."
  rollback:
    SetOutPath "$PLUGINSDIR"
    ${If} $Switched == 1
      ClearErrors
      Rename "$INSTDIR" "$Staging"
      IfErrors restoreFailed
    ${EndIf}
    ${If} $HasPrevious == 1
      ClearErrors
      Rename "$Previous" "$previousInstallDir"
      IfErrors restoreFailed
    ${EndIf}
    Goto restoreData
  restoreFailed:
    StrCpy $ServiceError "$ServiceError$\r$\nCould not restore the previous application from $Previous."
  restoreData:
    ${If} $dataMigrationPrepared == 1
      !insertmacro executeDataTransition "Rollback"
      ${If} $1 != 0
        StrCpy $ServiceError "$ServiceError$\r$\n$(dataMigrationCleanupFailed)"
      ${EndIf}
    ${EndIf}
    !insertmacro SFWRollbackService
    Goto failed
  stageFailed:
    StrCpy $ServiceError "Could not prepare the application files for $INSTDIR."
  failed:
    SetOutPath "$PLUGINSDIR"
    !insertmacro SFWDiscardStagedService
    ${If} $Staging != ""
      RMDir /r "$Staging"
    ${EndIf}
    MessageBox MB_ICONSTOP "$ServiceError" /SD IDOK
    SetErrorLevel 1
    Abort
  done:
SectionEnd

Section "Uninstall"
  !insertmacro CloseApplication "$INSTDIR"
  !insertmacro SFWUninstallService unFail
  !insertmacro RemoveData
  DeleteRegKey HKLM "Software\Classes\AppUserModelId\io.nekohasekai.sfw"
  ReadRegStr $0 HKLM "${TAILDROP_VERB_REGISTRY_KEY}\command" ""
  ${If} $0 == '"$INSTDIR\SFW.exe" --taildrop-send="%1"'
    DeleteRegKey HKLM "${TAILDROP_VERB_REGISTRY_KEY}"
  ${EndIf}
  ReadRegStr $0 HKU "$ServiceUserSid\${RUN_KEY}" "SFW"
  ${If} $0 == '"$INSTDIR\SFW.exe"'
  ${OrIf} $0 == '"$INSTDIR\SFW.exe" --start-at-login'
    DeleteRegValue HKU "$ServiceUserSid\${RUN_KEY}" "SFW"
  ${EndIf}
  DeleteRegKey HKLM "${UNINSTALL_KEY}"
  DeleteRegKey HKLM "Software\${PRODUCT_ID}"
  ReadRegStr $0 HKLM "Software\Classes\.bpf" ""
  ${If} $0 == "sing-box profile"
    DeleteRegValue HKLM "Software\Classes\.bpf" ""
    DeleteRegKey /ifempty HKLM "Software\Classes\.bpf"
  ${EndIf}
  ReadRegStr $0 HKLM "${PROFILE}\shell\open\command" ""
  ${If} $0 == '${COMMAND}'
    DeleteRegKey HKLM "${PROFILE}"
  ${EndIf}
  ReadRegStr $0 HKLM "${PROTOCOL}\shell\open\command" ""
  ${If} $0 == '${COMMAND}'
    DeleteRegKey HKLM "${PROTOCOL}"
  ${EndIf}
  ReadRegStr $0 HKU "$ServiceUserSid\${PROTOCOL}\shell\open\command" ""
  ${If} $0 == '${COMMAND}'
    DeleteRegKey HKU "$ServiceUserSid\${PROTOCOL}"
  ${EndIf}
  Delete "$SMPROGRAMS\sing-box.lnk"
  Delete "$DESKTOP\sing-box.lnk"
  SetShellVarContext current
  Delete "$SMPROGRAMS\sing-box.lnk"
  Delete "$DESKTOP\sing-box.lnk"
  SetShellVarContext all
  SetOutPath "$PROGRAMFILES64"
  !include "..\build\uninstall-${ARCH}.nsh"
  Delete "$INSTDIR\${UNINSTALL_EXE}"
  RMDir "$INSTDIR"
  System::Call 'shell32::SHChangeNotify(i 0x08000000, i 0, p 0, p 0)'
  Goto done
  unFail:
    MessageBox MB_ICONSTOP "$ServiceError" /SD IDOK
    SetErrorLevel 1
    Abort
  done:
SectionEnd
