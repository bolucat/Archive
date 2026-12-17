!define INSTALLATION_LAYOUT_REGISTRY_KEY "Software\SagerNet\sing-box"
!define TAILDROP_VERB_REGISTRY_KEY "Software\Classes\*\shell\Taildrop"

Var installationValidationDialog
Var installationValidationMessage
Var installationValidationStatusLabel
Var installationValidationProgressBar
Var installationValidationProcessHandle
Var installationValidationProcessIDPath
Var installationValidationOutputPath
Var installationValidationResultPath
Var installationValidationResult
Var installationValidated
Var installationValidationOutput
Var resetWorkingDirectory
Var workingDirectory
Var installationActionDialog
Var updateExistingInstallationRadio
Var reinstallExistingInstallationRadio
Var reinstallExistingInstallation
Var standardInstallationRadio
Var customInstallationRadio
Var customInstallation
Var applicationDataDirectory
Var previousApplicationDataDirectory
Var defaultApplicationDataDirectory
Var fixedApplicationDataDirectory
Var userApplicationDataDirectory
Var userIndependentApplicationData
Var userIndependentApplicationDataCheckbox
Var applicationDataDirectoryInput
Var applicationDataDirectoryBrowseButton
Var daemonDataDirectory
Var previousDaemonDataDirectory
Var defaultDaemonDataDirectory
Var daemonDataDirectoryInput
Var daemonDataDirectoryBrowseButton
Var dataDirectoriesDialog
Var installerHeightExtension
Var defaultInstallationDirectory
Var installationDirectoryInput
Var installationDirectoryBrowseButton
Var migrateExistingData
Var migrateExistingDataCheckbox
Var migrateLegacyApplicationData
Var dataTransitionStatePath
Var hasExistingInstallation
Var hasInstallationLayout
Var legacyInstallation
Var installationID
Var previousInstallationID
Var dataMigrationPrepared

Var previousInstallDir
Var isUpdated
Var forceRun

!define MUI_CUSTOMFUNCTION_ABORT cancelInstallationValidation

!macro resizeWindowHeight WINDOW HEIGHT_EXTENSION
  System::Call 'user32::GetWindowRect(p${WINDOW}, @r1)'
  System::Call '*$1(i.r2, i.r3, i.r4, i.r5)'
  IntOp $4 $4 - $2
  IntOp $5 $5 - $3
  IntOp $5 $5 + ${HEIGHT_EXTENSION}
  System::Call 'user32::SetWindowPos(p${WINDOW}, p0, i0, i0, ir4, ir5, i0x16)'
!macroend

!macro moveWindowDown WINDOW HEIGHT_EXTENSION
  System::Call 'user32::GetWindowRect(p${WINDOW}, @r1)'
  System::Call 'user32::MapWindowPoints(p0, p$HWNDPARENT, pr1, i2)'
  System::Call '*$1(i.r2, i.r3, i, i)'
  IntOp $3 $3 + ${HEIGHT_EXTENSION}
  System::Call 'user32::SetWindowPos(p${WINDOW}, p0, ir2, ir3, i0, i0, i0x15)'
!macroend

Function cancelInstallationValidation
  ${if} $installationValidationProcessHandle != ""
    StrCpy $0 $installationValidationProcessHandle
    System::Call 'kernel32::TerminateProcess(p r0, i 1223)'
    System::Call 'kernel32::CloseHandle(p r0)'
    StrCpy $installationValidationProcessHandle ""
  ${elseif} ${FileExists} "$installationValidationProcessIDPath"
    ClearErrors
    FileOpen $0 "$installationValidationProcessIDPath" r
    ${ifNot} ${Errors}
      FileRead $0 $1
      FileClose $0
      System::Call 'kernel32::OpenProcess(i 0x00000001, i 0, i r1) p.r0'
      ${if} $0 != 0
        System::Call 'kernel32::TerminateProcess(p r0, i 1223)'
        System::Call 'kernel32::CloseHandle(p r0)'
      ${endif}
    ${endif}
  ${endif}
  Delete "$installationValidationOutputPath"
  Delete "$installationValidationResultPath"
  Delete "$installationValidationProcessIDPath"
FunctionEnd

!macro confirmNativeArchitecture
  StrCpy $0 "x86"
  !ifdef APP_32
    StrCpy $0 "x86"
  !endif
  !ifdef APP_64
    StrCpy $0 "x64"
  !endif
  !ifdef APP_ARM64
    StrCpy $0 "ARM64"
  !endif
  StrCpy $1 "$(unknownNativeArchitecture)"
  ${if} ${IsNativeIA32}
    StrCpy $1 "x86"
  ${elseif} ${IsNativeAMD64}
    StrCpy $1 "x64"
  ${elseif} ${IsNativeARM64}
    StrCpy $1 "ARM64"
  ${endif}
  ${if} $0 != $1
    MessageBox MB_YESNO|MB_ICONEXCLAMATION|MB_DEFBUTTON2 "$(architectureMismatchPrompt)" /SD IDYES IDYES architectureMismatchAccepted IDNO architectureMismatchDeclined
    architectureMismatchDeclined:
      Abort
    architectureMismatchAccepted:
  ${endif}
!macroend

!macro customInit
  !insertmacro confirmNativeArchitecture
  StrCpy $resetWorkingDirectory 0
  StrCpy $reinstallExistingInstallation 0
  StrCpy $customInstallation 0
  StrCpy $migrateExistingData ${BST_CHECKED}
  StrCpy $migrateLegacyApplicationData 0
  StrCpy $applicationDataDirectory ""
  StrCpy $previousApplicationDataDirectory ""
  StrCpy $fixedApplicationDataDirectory ""
  StrCpy $userIndependentApplicationData ${BST_UNCHECKED}
  StrCpy $hasExistingInstallation 0
  StrCpy $hasInstallationLayout 0
  StrCpy $legacyInstallation 0
  StrCpy $installationID ""
  StrCpy $previousInstallationID ""
  StrCpy $dataMigrationPrepared 0
  SetShellVarContext all
  StrCpy $daemonDataDirectory "$APPDATA\sing-box-daemon"
  StrCpy $0 0
  ReadRegDWORD $0 HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "LayoutVersion"
  ${if} $0 == 2
    ReadRegStr $applicationDataDirectory HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "ApplicationDataDirectory"
    ReadRegStr $daemonDataDirectory HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "DaemonDataDirectory"
    ReadRegStr $installationID HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "InstallationID"
    StrCpy $hasInstallationLayout 1
    ReadRegStr $0 HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "ServiceUserSid"
    ${if} $0 == ""
      StrCpy $legacyInstallation 1
    ${endif}
  ${endif}
  ${if} $previousInstallDir != ""
    StrCpy $hasExistingInstallation 1
  ${endif}
  ${if} $hasExistingInstallation == 1
  ${andif} $hasInstallationLayout == 0
    StrCpy $legacyInstallation 1
    StrCpy $migrateLegacyApplicationData 1
  ${endif}
  ${if} $installationID == ""
    System::Call 'ole32::CoCreateGuid(g .s)'
    Pop $installationID
  ${endif}
  ${if} $daemonDataDirectory == ""
    StrCpy $daemonDataDirectory "$APPDATA\sing-box-daemon"
  ${endif}
  StrCpy $previousApplicationDataDirectory $applicationDataDirectory
  StrCpy $previousDaemonDataDirectory $daemonDataDirectory
  StrCpy $previousInstallationID $installationID
  ${if} $hasExistingInstallation == 0
    ${if} $hasInstallationLayout == 0
      StrCpy $applicationDataDirectory "$APPDATA\sing-box"
    ${endif}
    ${GetParameters} $R0
    ClearErrors
    ${GetOptions} $R0 "/APPLICATIONDATADIRECTORY=" $R1
    ${ifNot} ${Errors}
      StrCpy $applicationDataDirectory $R1
    ${else}
      ClearErrors
      ${GetOptions} $R0 "/APPLICATIONDATAROOT=" $R1
      ${ifNot} ${Errors}
        StrCpy $applicationDataDirectory $R1
      ${endif}
    ${endif}
    ClearErrors
    ${GetOptions} $R0 "/DAEMONDATADIRECTORY=" $R1
    ${ifNot} ${Errors}
      StrCpy $daemonDataDirectory $R1
    ${endif}
  ${endif}
  ${if} $applicationDataDirectory == ""
    StrCpy $fixedApplicationDataDirectory "$APPDATA\sing-box"
    StrCpy $userIndependentApplicationData ${BST_CHECKED}
  ${else}
    StrCpy $fixedApplicationDataDirectory $applicationDataDirectory
    StrCpy $userIndependentApplicationData ${BST_UNCHECKED}
  ${endif}
  SetShellVarContext current
  ReadRegStr $0 HKU "$ServiceUserSid\Software\Microsoft\Windows\CurrentVersion\Explorer\Shell Folders" "AppData"
  ${if} $0 == ""
    StrCpy $0 "$APPDATA"
  ${endif}
  StrCpy $userApplicationDataDirectory "$0\sing-box"
  SetShellVarContext all
  StrCpy $defaultInstallationDirectory $INSTDIR
  StrCpy $defaultApplicationDataDirectory $applicationDataDirectory
  StrCpy $defaultDaemonDataDirectory $daemonDataDirectory
  StrCpy $workingDirectory $daemonDataDirectory
  StrCpy $dataTransitionStatePath "$APPDATA\sing-box-installer\data-transition.json"
  InitPluginsDir
  File /oname=$PLUGINSDIR\installer-preflight.ps1 "installer-preflight.ps1"
  File /oname=$PLUGINSDIR\installer-data.ps1 "installer-data.ps1"
  ${if} ${FileExists} "$dataTransitionStatePath"
    nsExec::ExecToLog '"$SYSDIR\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -ExecutionPolicy Bypass -File "$PLUGINSDIR\installer-data.ps1" -Operation Recover -StatePath "$dataTransitionStatePath"'
    Pop $0
    ${if} $0 != 0
      StrCpy $1 $0
      Abort "$(dataMigrationCleanupFailed)"
    ${endif}
  ${endif}
!macroend

!macro customWelcomePage
  Page custom showInstallationActionPage leaveInstallationActionPage

  Function showInstallationActionPage
    ${if} $isUpdated == 1
      Abort
    ${endif}
    Call restoreInstallerNavigation
    GetDlgItem $0 $HWNDPARENT 3
    ShowWindow $0 ${SW_HIDE}
    nsDialogs::Create 1018
    Pop $installationActionDialog
    ${if} $installationActionDialog == error
      Abort
    ${endif}

    ${if} $hasExistingInstallation == 1
      !insertmacro MUI_HEADER_TEXT "$(existingInstallationPageTitle)" "$(existingInstallationPageSubtitle)"
      ${NSD_CreateRadioButton} 0u 0u 100% 14u "$(updateExistingInstallation)"
      Pop $updateExistingInstallationRadio
      ${NSD_CreateRadioButton} 0u 14u 100% 14u "$(reinstallExistingInstallation)"
      Pop $reinstallExistingInstallationRadio
      ${if} $reinstallExistingInstallation == 1
        ${NSD_SetState} $reinstallExistingInstallationRadio ${BST_CHECKED}
      ${else}
        ${NSD_SetState} $updateExistingInstallationRadio ${BST_CHECKED}
      ${endif}
    ${else}
      !insertmacro MUI_HEADER_TEXT "$(installationMethodPageTitle)" "$(existingInstallationPageSubtitle)"
      ${NSD_CreateRadioButton} 0u 0u 100% 14u "$(standardInstallation)"
      Pop $standardInstallationRadio
      ${NSD_CreateRadioButton} 0u 14u 100% 14u "$(customInstallation)"
      Pop $customInstallationRadio
      ${if} $customInstallation == 1
        ${NSD_SetState} $customInstallationRadio ${BST_CHECKED}
      ${else}
        ${NSD_SetState} $standardInstallationRadio ${BST_CHECKED}
      ${endif}
    ${endif}
    nsDialogs::Show
  FunctionEnd

  Function leaveInstallationActionPage
    ${if} $hasExistingInstallation == 1
      ${NSD_GetState} $reinstallExistingInstallationRadio $0
      ${if} $0 == ${BST_CHECKED}
        StrCpy $reinstallExistingInstallation 1
      ${else}
        StrCpy $reinstallExistingInstallation 0
        StrCpy $INSTDIR $defaultInstallationDirectory
        StrCpy $migrateExistingData ${BST_CHECKED}
        StrCpy $applicationDataDirectory $previousApplicationDataDirectory
        StrCpy $daemonDataDirectory $previousDaemonDataDirectory
        ${if} $applicationDataDirectory == ""
          StrCpy $userIndependentApplicationData ${BST_CHECKED}
        ${else}
          StrCpy $fixedApplicationDataDirectory $applicationDataDirectory
          StrCpy $userIndependentApplicationData ${BST_UNCHECKED}
        ${endif}
      ${endif}
    ${else}
      ${NSD_GetState} $customInstallationRadio $0
      ${if} $0 == ${BST_CHECKED}
        StrCpy $customInstallation 1
      ${else}
        StrCpy $customInstallation 0
        StrCpy $INSTDIR $defaultInstallationDirectory
        StrCpy $applicationDataDirectory $defaultApplicationDataDirectory
        StrCpy $daemonDataDirectory $defaultDaemonDataDirectory
        ${if} $applicationDataDirectory == ""
          StrCpy $userIndependentApplicationData ${BST_CHECKED}
        ${else}
          StrCpy $fixedApplicationDataDirectory $applicationDataDirectory
          StrCpy $userIndependentApplicationData ${BST_UNCHECKED}
        ${endif}
        StrCpy $workingDirectory $daemonDataDirectory
      ${endif}
    ${endif}
  FunctionEnd

  Function skipAcceptedLicensePage
    ${if} $isUpdated == 1
    ${orif} $hasExistingInstallation == 1
      Abort
    ${endif}
  FunctionEnd

!macroend

!macro executeInstallationPreflight OPTIONS
  Delete "$PLUGINSDIR\installation-preflight-output.txt"
  nsExec::Exec '"$SYSDIR\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -ExecutionPolicy Bypass -File "$PLUGINSDIR\installer-preflight.ps1" -InstallationDirectory "$INSTDIR" -ApplicationDataDirectory "$applicationDataDirectory" -DaemonWorkingDirectory "$daemonDataDirectory" -InstallationID "$installationID" -UserSid "$ServiceUserSid" -ResultOutputPath "$PLUGINSDIR\installation-preflight-output.txt" ${OPTIONS}'
  Pop $1
  StrCpy $0 ""
  ClearErrors
  FileOpen $4 "$PLUGINSDIR\installation-preflight-output.txt" r
  ${ifNot} ${Errors}
    FileReadUTF16LE $4 $0
    FileClose $4
  ${endif}
  Delete "$PLUGINSDIR\installation-preflight-output.txt"
!macroend

!macro executeInstallationPreflightAsync
  ClearErrors
  ExecShell "open" "$SYSDIR\WindowsPowerShell\v1.0\powershell.exe" '-NoProfile -NonInteractive -WindowStyle Hidden -ExecutionPolicy Bypass -File "$PLUGINSDIR\installer-preflight.ps1" -InstallationDirectory "$INSTDIR" -ApplicationDataDirectory "$applicationDataDirectory" -DaemonWorkingDirectory "$daemonDataDirectory" -InstallationID "$installationID" -UserSid "$ServiceUserSid" -ResultOutputPath "$installationValidationOutputPath" -ResultCodePath "$installationValidationResultPath" -ProcessIDPath "$installationValidationProcessIDPath"' SW_HIDE
  ${if} ${Errors}
    StrCpy $0 "error"
  ${else}
    StrCpy $0 "ok"
  ${endif}
!macroend

!macro executeDataTransition OPERATION
  StrCpy $3 ""
  ${if} $migrateLegacyApplicationData == 1
    StrCpy $3 "-MigrateLegacyApplicationData"
  ${endif}
  nsExec::ExecToStack '"$SYSDIR\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -ExecutionPolicy Bypass -File "$PLUGINSDIR\installer-data.ps1" -Operation ${OPERATION} -StatePath "$dataTransitionStatePath" -PreviousApplicationDataDirectory "$previousApplicationDataDirectory" -ApplicationDataDirectory "$applicationDataDirectory" -PreviousDaemonDataDirectory "$previousDaemonDataDirectory" -DaemonDataDirectory "$daemonDataDirectory" -PreviousInstallationID "$previousInstallationID" -InstallationID "$installationID" -UserSid "$ServiceUserSid" $3'
  Pop $1
  Pop $0
!macroend

!macro customPageAfterChangeDir
  Page custom showDataDirectoriesPage leaveDataDirectoriesPage
  Page custom showInstallationDirectoryValidationPage

  Function expandInstallerToFitControl
    Exch $0
    System::Call 'user32::GetWindowRect(p r0, @r1)'
    System::Call '*$1(i.r2, i.r3, i.r4, i.r5)'
    IntOp $6 $5 - $3
    IntOp $6 $6 / 2
    IntOp $5 $5 + $6
    System::Call 'user32::GetWindowRect(p $dataDirectoriesDialog, @r1)'
    System::Call '*$1(i, i, i, i.r6)'
    IntOp $installerHeightExtension $5 - $6
    ${if} $installerHeightExtension <= 0
      Pop $0
      Return
    ${endif}

    !insertmacro resizeWindowHeight $HWNDPARENT $installerHeightExtension
    !insertmacro resizeWindowHeight $dataDirectoriesDialog $installerHeightExtension
    GetDlgItem $0 $HWNDPARENT 1018
    !insertmacro resizeWindowHeight $0 $installerHeightExtension
    GetDlgItem $0 $HWNDPARENT 1044
    !insertmacro resizeWindowHeight $0 $installerHeightExtension

    GetDlgItem $0 $HWNDPARENT 1035
    !insertmacro moveWindowDown $0 $installerHeightExtension
    GetDlgItem $0 $HWNDPARENT 1045
    !insertmacro moveWindowDown $0 $installerHeightExtension
    GetDlgItem $0 $HWNDPARENT 1256
    !insertmacro moveWindowDown $0 $installerHeightExtension
    GetDlgItem $0 $HWNDPARENT 1028
    !insertmacro moveWindowDown $0 $installerHeightExtension
    GetDlgItem $0 $HWNDPARENT 1
    !insertmacro moveWindowDown $0 $installerHeightExtension
    GetDlgItem $0 $HWNDPARENT 2
    !insertmacro moveWindowDown $0 $installerHeightExtension
    GetDlgItem $0 $HWNDPARENT 3
    !insertmacro moveWindowDown $0 $installerHeightExtension
    System::Call 'user32::RedrawWindow(p $HWNDPARENT, p0, p0, i0x185)'
    Pop $0
  FunctionEnd

  Function showDataDirectoriesPage
    ${if} $hasExistingInstallation == 1
    ${andif} $reinstallExistingInstallation == 0
      Abort
    ${elseif} $hasExistingInstallation == 0
    ${andif} $customInstallation == 0
      Abort
    ${endif}
    Call restoreInstallerNavigation
    !insertmacro MUI_HEADER_TEXT "$(dataDirectoriesPageTitle)" "$(dataDirectoriesPageSubtitle)"
    nsDialogs::Create 1018
    Pop $dataDirectoriesDialog
    ${if} $dataDirectoriesDialog == error
      Abort
    ${endif}

    ${NSD_CreateLabel} 0u 0u 100% 12u "$(installationDirectoryLabel)"
    Pop $1
    ${NSD_CreateDirRequest} 0u 16u 76% 13u "$INSTDIR"
    Pop $installationDirectoryInput
    ${NSD_CreateBrowseButton} 78% 15u 22% 15u "$(browseDirectoryButton)"
    Pop $installationDirectoryBrowseButton
    ${NSD_OnClick} $installationDirectoryBrowseButton browseInstallationDirectory

    ${NSD_CreateCheckBox} 0u 38u 100% 12u "$(userIndependentApplicationData)"
    Pop $userIndependentApplicationDataCheckbox
    ${NSD_SetState} $userIndependentApplicationDataCheckbox $userIndependentApplicationData
    ${NSD_OnClick} $userIndependentApplicationDataCheckbox updateApplicationDataDirectoryMode

    StrCpy $0 56
    ${NSD_CreateLabel} 0u $0u 100% 12u "$(applicationDataDirectoryLabel)"
    Pop $1
    IntOp $0 $0 + 16
    ${if} $userIndependentApplicationData == ${BST_CHECKED}
      StrCpy $1 $userApplicationDataDirectory
    ${else}
      StrCpy $1 $fixedApplicationDataDirectory
    ${endif}
    ${NSD_CreateDirRequest} 0u $0u 76% 13u "$1"
    Pop $applicationDataDirectoryInput
    IntOp $0 $0 - 1
    ${NSD_CreateBrowseButton} 78% $0u 22% 15u "$(browseDirectoryButton)"
    Pop $applicationDataDirectoryBrowseButton
    ${NSD_OnClick} $applicationDataDirectoryBrowseButton browseApplicationDataDirectory
    ${if} $userIndependentApplicationData == ${BST_CHECKED}
      EnableWindow $applicationDataDirectoryInput 0
      EnableWindow $applicationDataDirectoryBrowseButton 0
    ${endif}

    IntOp $0 $0 + 27
    ${NSD_CreateLabel} 0u $0u 100% 12u "$(daemonDataDirectoryLabel)"
    Pop $1
    IntOp $0 $0 + 16
    ${NSD_CreateDirRequest} 0u $0u 76% 13u "$daemonDataDirectory"
    Pop $daemonDataDirectoryInput
    IntOp $0 $0 - 1
    ${NSD_CreateBrowseButton} 78% $0u 22% 15u "$(browseDirectoryButton)"
    Pop $daemonDataDirectoryBrowseButton
    ${NSD_OnClick} $daemonDataDirectoryBrowseButton browseDaemonDataDirectory

    ${if} $hasInstallationLayout == 1
    ${orif} $hasExistingInstallation == 1
      IntOp $0 $0 + 23
      ${NSD_CreateCheckBox} 0u $0u 100% 12u "$(migrateExistingData)"
      Pop $migrateExistingDataCheckbox
      ${NSD_SetState} $migrateExistingDataCheckbox $migrateExistingData
      Push $migrateExistingDataCheckbox
      Call expandInstallerToFitControl
    ${endif}

    nsDialogs::Show
  FunctionEnd

  Function leaveDataDirectoriesPage
    ${NSD_GetText} $installationDirectoryInput $INSTDIR
    ${if} $INSTDIR == ""
      Abort
    ${endif}
    ${NSD_GetState} $userIndependentApplicationDataCheckbox $userIndependentApplicationData
    ${if} $userIndependentApplicationData == ${BST_CHECKED}
      StrCpy $applicationDataDirectory ""
    ${else}
      ${NSD_GetText} $applicationDataDirectoryInput $applicationDataDirectory
      ${if} $applicationDataDirectory == ""
        StrCpy $0 ""
        MessageBox MB_OK|MB_ICONSTOP "$(invalidApplicationDataDirectory)"
        Abort
      ${endif}
      StrCpy $fixedApplicationDataDirectory $applicationDataDirectory
    ${endif}
    ${NSD_GetText} $daemonDataDirectoryInput $daemonDataDirectory
    ${if} $daemonDataDirectory == ""
      StrCpy $0 ""
      MessageBox MB_OK|MB_ICONSTOP "$(invalidDaemonDataDirectory)"
      Abort
    ${endif}
    ${if} $hasInstallationLayout == 1
    ${orif} $hasExistingInstallation == 1
      ${NSD_GetState} $migrateExistingDataCheckbox $migrateExistingData
    ${endif}
    StrCpy $workingDirectory $daemonDataDirectory
  FunctionEnd

  Function browseApplicationDataDirectory
    Pop $0
    ${NSD_GetText} $applicationDataDirectoryInput $0
    nsDialogs::SelectFolderDialog "$(applicationDataDirectoryLabel)" "$0"
    Pop $0
    ${if} $0 != error
      ${NSD_SetText} $applicationDataDirectoryInput $0
    ${endif}
  FunctionEnd

  Function updateApplicationDataDirectoryMode
    Pop $0
    ${NSD_GetState} $userIndependentApplicationDataCheckbox $userIndependentApplicationData
    ${if} $userIndependentApplicationData == ${BST_CHECKED}
      ${NSD_GetText} $applicationDataDirectoryInput $fixedApplicationDataDirectory
      ${NSD_SetText} $applicationDataDirectoryInput $userApplicationDataDirectory
      EnableWindow $applicationDataDirectoryInput 0
      EnableWindow $applicationDataDirectoryBrowseButton 0
    ${else}
      ${NSD_SetText} $applicationDataDirectoryInput $fixedApplicationDataDirectory
      EnableWindow $applicationDataDirectoryInput 1
      EnableWindow $applicationDataDirectoryBrowseButton 1
    ${endif}
  FunctionEnd

  Function browseInstallationDirectory
    Pop $0
    ${NSD_GetText} $installationDirectoryInput $0
    nsDialogs::SelectFolderDialog "$(installationDirectoryLabel)" "$0"
    Pop $0
    ${if} $0 != error
      ${NSD_SetText} $installationDirectoryInput $0
    ${endif}
  FunctionEnd

  Function browseDaemonDataDirectory
    Pop $0
    ${NSD_GetText} $daemonDataDirectoryInput $0
    nsDialogs::SelectFolderDialog "$(daemonDataDirectoryLabel)" "$0"
    Pop $0
    ${if} $0 != error
      ${NSD_SetText} $daemonDataDirectoryInput $0
    ${endif}
  FunctionEnd

  Function showInstallationDirectoryValidationPage
    StrCpy $installationValidated 0
    StrCpy $resetWorkingDirectory 0
    ${StrStr} $0 $INSTDIR "${APP_FILENAME}"
    ${if} $0 == ""
    ${andif} $INSTDIR != $previousInstallDir
      StrCpy $INSTDIR "$INSTDIR\${APP_FILENAME}"
    ${endif}
    StrCpy $installationValidationProcessHandle ""
    StrCpy $installationValidationProcessIDPath "$PLUGINSDIR\installation-validation-process-id.txt"
    StrCpy $installationValidationOutputPath "$PLUGINSDIR\installation-validation-output.txt"
    StrCpy $installationValidationResultPath "$PLUGINSDIR\installation-validation-result.txt"
    StrCpy $installationValidationOutput ""
    Delete "$installationValidationProcessIDPath"
    Delete "$installationValidationOutputPath"
    Delete "$installationValidationResultPath"
    !insertmacro MUI_HEADER_TEXT "$(checkingInstallationLocations)" ""
    nsDialogs::Create 1018
    Pop $installationValidationDialog
    ${if} $installationValidationDialog == error
      Abort
    ${endif}

    ${NSD_CreateLabel} 0u 20u 100% 16u "$(checkingInstallationLocations)"
    Pop $installationValidationStatusLabel
    ${NSD_CreateProgressBar} 0u 46u 100% 12u ""
    Pop $installationValidationProgressBar
    ${NSD_AddStyle} $installationValidationProgressBar 0x8
    SendMessage $installationValidationProgressBar ${PBM_SETMARQUEE} 1 30

    GetDlgItem $0 $HWNDPARENT 1
    ShowWindow $0 ${SW_HIDE}
    GetDlgItem $0 $HWNDPARENT 2
    ShowWindow $0 ${SW_SHOW}
    GetDlgItem $0 $HWNDPARENT 3
    ShowWindow $0 ${SW_HIDE}

    !insertmacro executeInstallationPreflightAsync
    ${if} $0 == "ok"
      ${NSD_CreateTimer} pollInstallationDirectoryValidation 100
    ${else}
      StrCpy $installationValidationResult 30
      Call showInstallationDirectoryValidationResult
    ${endif}
    nsDialogs::Show
  FunctionEnd

  Function pollInstallationDirectoryValidation
    ${if} $installationValidationProcessHandle == ""
    ${andif} ${FileExists} "$installationValidationProcessIDPath"
      ClearErrors
      FileOpen $0 "$installationValidationProcessIDPath" r
      ${ifNot} ${Errors}
        FileRead $0 $1
        FileClose $0
        System::Call 'kernel32::OpenProcess(i 0x00100001, i 0, i r1) p.r0'
        ${if} $0 != 0
          StrCpy $installationValidationProcessHandle $0
        ${endif}
      ${endif}
    ${endif}
    ${if} ${FileExists} "$installationValidationResultPath"
      ${NSD_KillTimer} pollInstallationDirectoryValidation
      ClearErrors
      FileOpen $0 "$installationValidationResultPath" r
      ${ifNot} ${Errors}
        FileRead $0 $installationValidationResult
        FileClose $0
      ${else}
        StrCpy $installationValidationResult 30
      ${endif}
      Goto installationDirectoryValidationFinished
    ${endif}
    ${if} $installationValidationProcessHandle == ""
      Return
    ${endif}
    StrCpy $0 $installationValidationProcessHandle
    System::Call 'kernel32::WaitForSingleObject(p r0, i 0) i.r1'
    ${if} $1 == 258
      Return
    ${endif}
    ${NSD_KillTimer} pollInstallationDirectoryValidation
    StrCpy $installationValidationResult 30

    installationDirectoryValidationFinished:
    ${if} $installationValidationProcessHandle != ""
      StrCpy $0 $installationValidationProcessHandle
      System::Call 'kernel32::CloseHandle(p r0)'
    ${endif}
    StrCpy $installationValidationProcessHandle ""
    ClearErrors
    FileOpen $0 "$installationValidationOutputPath" r
    ${ifNot} ${Errors}
      FileReadUTF16LE $0 $installationValidationOutput
      FileClose $0
    ${endif}
    Delete "$installationValidationProcessIDPath"
    Delete "$installationValidationOutputPath"
    Delete "$installationValidationResultPath"
    Call showInstallationDirectoryValidationResult
  FunctionEnd

  Function showInstallationDirectoryValidationResult
    ShowWindow $installationValidationStatusLabel ${SW_HIDE}
    ShowWindow $installationValidationProgressBar ${SW_HIDE}
    ${if} $installationValidationResult == 0
      Call advanceInstallationDirectoryValidationPage
      Return
    ${elseif} $installationValidationResult == 20
    ${orif} $installationValidationResult == 21
    ${orif} $installationValidationResult == 22
      MessageBox MB_YESNO|MB_ICONEXCLAMATION "$(resetWorkingDirectoryPrompt)" /SD IDYES IDYES acceptWorkingDirectoryReset IDNO declineWorkingDirectoryReset
      acceptWorkingDirectoryReset:
        StrCpy $resetWorkingDirectory 1
        Call advanceInstallationDirectoryValidationPage
        Return
      declineWorkingDirectoryReset:
        Quit
    ${endif}
    StrCpy $0 $installationValidationOutput
    StrCpy $1 $installationValidationResult
    Call setInstallationValidationMessage
    !insertmacro MUI_HEADER_TEXT "$(invalidInstallationPageTitle)" "$(invalidInstallationPageSubtitle)"
    ${NSD_CreateLabel} 0u 0u 100% 84u "$installationValidationMessage"
    Pop $0
    GetDlgItem $0 $HWNDPARENT 3
    ShowWindow $0 ${SW_SHOW}
    SendMessage $installationValidationDialog ${WM_NEXTDLGCTL} $0 1
  FunctionEnd

  Function setInstallationValidationMessage
    ${if} $1 == 23
      StrCpy $installationValidationMessage "$(overlappingDaemonDataDirectory)"
    ${elseif} $1 == 24
      StrCpy $installationValidationMessage "$(overlappingApplicationDataDirectory)"
    ${elseif} $1 == 25
    ${orif} $1 == 26
    ${orif} $1 == 28
      StrCpy $installationValidationMessage "$(invalidApplicationDataDirectory)"
    ${elseif} $1 == 27
      StrCpy $installationValidationMessage "$(invalidDaemonDataDirectory)"
    ${else}
      StrCpy $installationValidationMessage "$(preflightFailed)"
    ${endif}
  FunctionEnd

  Function restoreInstallerNavigation
    GetDlgItem $0 $HWNDPARENT 1
    ShowWindow $0 ${SW_SHOW}
    GetDlgItem $0 $HWNDPARENT 2
    ShowWindow $0 ${SW_SHOW}
    GetDlgItem $0 $HWNDPARENT 3
    ShowWindow $0 ${SW_SHOW}
  FunctionEnd

  Function advanceInstallationDirectoryValidationPage
    StrCpy $installationValidated 1
    Call restoreInstallerNavigation
    SendMessage $HWNDPARENT ${WM_COMMAND} 1 0
  FunctionEnd
!macroend

!macro customInstallBeforeInstallationChanges
  SetDetailsPrint both
  ${StrStr} $0 $INSTDIR "${APP_FILENAME}"
  ${if} $0 == ""
  ${andif} $INSTDIR != $previousInstallDir
    StrCpy $INSTDIR "$INSTDIR\${APP_FILENAME}"
  ${endif}
  ${if} $installationValidated != 1
    DetailPrint "$(checkingInstallationLocations)"
    !insertmacro executeInstallationPreflight ""
    ${if} $1 == 20
    ${orif} $1 == 21
    ${orif} $1 == 22
      MessageBox MB_YESNO|MB_ICONEXCLAMATION "$(resetWorkingDirectoryPrompt)" /SD IDYES IDYES acceptInvalidWorkingDirectoryReset
      Abort
      acceptInvalidWorkingDirectoryReset:
      StrCpy $resetWorkingDirectory 1
    ${elseif} $1 != 0
      Call setInstallationValidationMessage
      Abort "$installationValidationMessage"
    ${endif}
  ${endif}
  ${if} $resetWorkingDirectory == 1
    DetailPrint "$(resettingWorkingDirectory)"
    !insertmacro executeInstallationPreflight "-ResetWorkingDirectory"
    ${if} $1 != 0
      Abort "$(resetWorkingDirectoryFailed)"
    ${endif}
  ${endif}
  ${if} $applicationDataDirectory != ""
    DetailPrint "$(preparingApplicationDataDirectory)"
    ClearErrors
    ExecWait '"$PLUGINSDIR\InstallerSupport.exe" prepare "$applicationDataDirectory" "$installationID" "$ServiceUserSid"' $1
    ${if} ${Errors}
    ${orif} $1 != 0
      Abort "$(invalidApplicationDataDirectory)"
    ${endif}
  ${endif}
!macroend

!macro PrepareData
  StrCpy $2 0
  ${if} $reinstallExistingInstallation == 1
    StrCpy $2 1
  ${elseif} $migrateLegacyApplicationData == 1
    StrCpy $2 1
  ${elseif} $hasExistingInstallation == 0
  ${andif} $hasInstallationLayout == 1
    StrCpy $2 1
  ${endif}
  ${if} $2 == 1
  ${andif} $migrateExistingData == ${BST_CHECKED}
    DetailPrint "$(migratingExistingData)"
    !insertmacro executeDataTransition "Prepare"
    ${if} $1 != 0
      StrCpy $2 $1
      !insertmacro executeDataTransition "Rollback"
      StrCpy $1 $2
      StrCpy $ServiceError "$(dataMigrationFailed)"
      Goto rollback
    ${endif}
    StrCpy $dataMigrationPrepared 1
  ${endif}
!macroend

!macro CommitData
  WriteRegDWORD HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "LayoutVersion" 2
  WriteRegStr HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "InstallationID" "$installationID"
  ${if} $applicationDataDirectory == ""
    DeleteRegValue HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "ApplicationDataDirectory"
  ${else}
    WriteRegStr HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "ApplicationDataDirectory" "$applicationDataDirectory"
  ${endif}
  WriteRegStr HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "DaemonDataDirectory" "$daemonDataDirectory"
  WriteRegStr HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "ServiceUserSid" "$ServiceUserSid"
  ${if} $dataMigrationPrepared == 1
    DetailPrint "$(completingDataMigration)"
    !insertmacro executeDataTransition "Commit"
    ${if} $1 != 0
      MessageBox MB_OK|MB_ICONEXCLAMATION "$(dataMigrationCleanupFailed)" /SD IDOK
    ${endif}
  ${endif}
!macroend

!macro customUnWelcomePage
  Var keepUninstallData
  Var keepUninstallDataCheckbox

  !define MUI_PAGE_CUSTOMFUNCTION_SHOW un.showKeepDataCheckbox
  !define MUI_PAGE_CUSTOMFUNCTION_LEAVE un.readKeepDataCheckbox
  !insertmacro MUI_UNPAGE_WELCOME

  Function un.showKeepDataCheckbox
    ${NSD_CreateCheckBox} 120u 175u 195u 12u "$(keepData)"
    Pop $keepUninstallDataCheckbox
    ${NSD_SetState} $keepUninstallDataCheckbox $keepUninstallData
    SetCtlColors $keepUninstallDataCheckbox "${MUI_TEXTCOLOR}" "${MUI_BGCOLOR}"
  FunctionEnd

  Function un.readKeepDataCheckbox
    ${NSD_GetState} $keepUninstallDataCheckbox $keepUninstallData
  FunctionEnd
!macroend

!macro customUnInit
  StrCpy $keepUninstallData ${BST_CHECKED}
  StrCpy $applicationDataDirectory ""
  StrCpy $installationID ""
  SetShellVarContext all
  StrCpy $daemonDataDirectory "$APPDATA\sing-box-daemon"
  StrCpy $0 0
  ReadRegDWORD $0 HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "LayoutVersion"
  ${if} $0 == 2
    ReadRegStr $applicationDataDirectory HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "ApplicationDataDirectory"
    ReadRegStr $daemonDataDirectory HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "DaemonDataDirectory"
    ReadRegStr $installationID HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}" "InstallationID"
  ${endif}
  InitPluginsDir
  File /oname=$PLUGINSDIR\installer-preflight.ps1 "installer-preflight.ps1"
  ${GetParameters} $R0
  ClearErrors
  ${GetOptions} $R0 "--delete-app-data" $R1
  ${ifNot} ${Errors}
    StrCpy $keepUninstallData ${BST_UNCHECKED}
  ${endif}
!macroend

!macro RemoveData
    ${if} $keepUninstallData == ${BST_UNCHECKED}
      DetailPrint "$(removingData)"
      nsExec::ExecToLog '"$SYSDIR\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -ExecutionPolicy Bypass -File "$PLUGINSDIR\installer-preflight.ps1" -InstallationDirectory "$INSTDIR" -ApplicationDataDirectory "$applicationDataDirectory" -DaemonWorkingDirectory "$daemonDataDirectory" -InstallationID "$installationID" -UserSid "$ServiceUserSid" -DeleteDataDirectories'
      Pop $1
      ${if} $1 != 0
        StrCpy $ServiceError "$(preflightFailed)"
        Goto unFail
      ${endif}
      ReadRegStr $0 HKU "$ServiceUserSid\Software\Microsoft\Windows\CurrentVersion\Explorer\Shell Folders" "Local AppData"
      ${if} $0 == ""
        SetShellVarContext current
        StrCpy $0 "$LOCALAPPDATA"
        SetShellVarContext all
      ${endif}
      RMDir /r "$0\SagerNet\SFW"
      RMDir "$0\SagerNet"
      DeleteRegKey HKLM "${INSTALLATION_LAYOUT_REGISTRY_KEY}"
    ${endif}
!macroend
