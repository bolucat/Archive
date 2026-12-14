!ifndef SFW_SERVICE_NSH
!define SFW_SERVICE_NSH
!include LogicLib.nsh

Var ServiceError
Var ServiceUserSid
Var ServiceCommandResult
Var LegacyService
Var LegacyWasRunning
Var NativeService
Var NativeWasRunning
Var ServiceStageId

!macro SFWStageService failure
  System::Call 'ole32::CoCreateGuid(g .s)'
  Pop $ServiceStageId
  ClearErrors
  ExecWait '"$Staging\SFW.Service.exe" stage "$ServiceStageId"' $ServiceCommandResult
  ${If} ${Errors}
    StrCpy $ServiceCommandResult -1
    ClearErrors
  ${EndIf}
  ${If} $ServiceCommandResult != 0
    StrCpy $ServiceError "Could not prepare the sing-box service (error $ServiceCommandResult)."
    Goto ${failure}
  ${EndIf}
!macroend

!macro SFWDiscardStagedService
  ${If} $ServiceStageId != ""
    RMDir /r "$PROGRAMFILES64\SFW.Service.$ServiceStageId"
    StrCpy $ServiceStageId ""
  ${EndIf}
!macroend

Function SFWResolveServiceUser
  System::Store S
  StrCpy $ServiceUserSid ""
  System::Call 'kernel32::GetCurrentProcessId() i.r0'
  System::Call 'kernel32::ProcessIdToSessionId(i r0, *i .r1) i.r0'
  ${If} $0 == 0
    Goto done
  ${EndIf}
  ${If} $1 == 0
    System::Call 'kernel32::WTSGetActiveConsoleSessionId() i.r1'
  ${EndIf}

  System::Call 'wtsapi32::WTSQuerySessionInformationW(p 0, i r1, i 5, *p .r2, *i .r3) i.r0'
  ${If} $0 == 0
    Goto done
  ${EndIf}
  System::Call 'kernel32::lstrcpynW(w .r4, p r2, i ${NSIS_MAX_STRLEN}) p'
  System::Call 'wtsapi32::WTSFreeMemory(p r2)'
  ${If} $4 == ""
    Goto done
  ${EndIf}
  System::Call 'wtsapi32::WTSQuerySessionInformationW(p 0, i r1, i 7, *p .r2, *i .r3) i.r0'
  ${If} $0 == 0
    Goto done
  ${EndIf}
  System::Call 'kernel32::lstrcpynW(w .r5, p r2, i ${NSIS_MAX_STRLEN}) p'
  System::Call 'wtsapi32::WTSFreeMemory(p r2)'
  ${If} $5 != ""
    StrCpy $4 "$5\$4"
  ${EndIf}

  System::Alloc 68
  Pop $1
  System::Call 'advapi32::LookupAccountNameW(p 0, w r4, p r1, *i 68, w .r5, *i ${NSIS_MAX_STRLEN}, *i .r3) i.r0'
  ${If} $0 != 0
  ${AndIf} $3 == 1
    System::Call 'advapi32::ConvertSidToStringSidW(p r1, *p .r2) i.r0'
    ${If} $0 != 0
      System::Call 'kernel32::lstrcpynW(w .r4, p r2, i ${NSIS_MAX_STRLEN}) p'
      System::Call 'kernel32::LocalFree(p r2)'
      StrCpy $ServiceUserSid $4
    ${EndIf}
  ${EndIf}
  System::Free $1
done:
  System::Store L
FunctionEnd

Function SFWStopService
  ReadRegStr $0 HKLM "SYSTEM\CurrentControlSet\Services\$5" "ImagePath"
  ${If} $0 == ""
    Goto done
  ${EndIf}
  StrCpy $ServiceError "The existing sing-box service belongs to another installation."
  System::Call 'shell32::CommandLineToArgvW(w r0, *i .r1) p.r2'
  ${If} $2 P= 0
    Goto done
  ${EndIf}
  System::Call '*$2(p .r3)'
  System::Call 'kernel32::lstrcpynW(w .r4, p r3, i ${NSIS_MAX_STRLEN}) p'
  System::Call 'kernel32::LocalFree(p r2)'
  ${If} $4 != $6
    Goto done
  ${EndIf}

  StrCpy $ServiceError "Could not open the existing sing-box service."
  System::Call 'advapi32::OpenSCManagerW(p 0, p 0, i 1) p.r0'
  ${If} $0 P= 0
    Goto done
  ${EndIf}
  System::Call 'advapi32::OpenServiceW(p r0, w r5, i 0x10034) p.r1'
  System::Call 'advapi32::CloseServiceHandle(p r0)'
  ${If} $1 P= 0
    Goto done
  ${EndIf}
  StrCpy $7 $1
  StrCpy $ServiceError "Could not stop the existing sing-box service."
  System::Alloc 28
  Pop $2
  StrCpy $3 300
  ${Do}
    System::Call 'advapi32::QueryServiceStatus(p r1, p r2) i.r0'
    ${If} $0 == 0
      ${Break}
    ${EndIf}
    System::Call '*$2(i .r0, i .r4)'
    ${If} $4 == 1
      StrCpy $ServiceError ""
      ${Break}
    ${ElseIf} $4 == 4
    ${AndIf} $8 == 0
      System::Call 'advapi32::ControlService(p r1, i 1, p r2) i.r0'
      ${If} $0 == 0
        ${Break}
      ${EndIf}
      StrCpy $8 1
    ${EndIf}
    Sleep 100
    IntOp $3 $3 - 1
  ${LoopWhile} $3 > 0
  System::Free $2
done:
  ClearErrors
FunctionEnd

!macro SFWStopService name image handle running failure
  System::Store S
  StrCpy $5 "${name}"
  StrCpy $6 "${image}"
  StrCpy $7 0
  StrCpy $8 0
  Call SFWStopService
  StrCpy ${handle} $7
  StrCpy ${running} $8
  System::Store L
  ${If} $ServiceError != ""
    Goto ${failure}
  ${EndIf}
!macroend

!macro SFWPrepareService failure
  StrCpy $ServiceError ""
  StrCpy $LegacyService 0
  StrCpy $NativeService 0
  ${If} $ServiceUserSid == ""
    Call SFWResolveServiceUser
  ${EndIf}
  ${If} $ServiceUserSid == ""
    StrCpy $ServiceError "Sign in to Windows before installing the sing-box service."
    Goto ${failure}
  ${EndIf}
  !insertmacro SFWStopService "sing-box-daemon" "$previousInstallDir\resources\daemon\sing-box-daemon.exe" $LegacyService $LegacyWasRunning ${failure}
  !insertmacro SFWStopService "sing-box-windows" "$PROGRAMFILES64\SFW.Service\SFW.Service.exe" $NativeService $NativeWasRunning ${failure}
!macroend

!macro SFWRunService arguments
  ClearErrors
  ExecWait '"$INSTDIR\SFW.Service.exe" ${arguments}' $ServiceCommandResult
  ${If} ${Errors}
    StrCpy $ServiceCommandResult -1
    ClearErrors
  ${EndIf}
!macroend

!macro SFWInstallService failure
  DetailPrint "Installing the sing-box service..."
  StrCpy $0 ""
  ${If} $migrateExistingData == ${BST_CHECKED}
    ${If} $legacyInstallation == 1
    ${OrIf} $LegacyService P<> 0
      StrCpy $0 ' --migrate "$previousDaemonDataDirectory"'
    ${EndIf}
  ${EndIf}
  !insertmacro SFWRunService 'install --staged "$ServiceStageId" "$daemonDataDirectory"$0'
  ${If} $ServiceCommandResult != 0
    StrCpy $ServiceError "Could not install the sing-box service (error $ServiceCommandResult)."
    Goto ${failure}
  ${EndIf}
  StrCpy $ServiceStageId ""
  ${If} $LegacyService P<> 0
    System::Call 'advapi32::DeleteService(p $LegacyService) i.s'
    Pop $ServiceCommandResult
    ${If} $ServiceCommandResult == 0
      ${If} $NativeService P= 0
        !insertmacro SFWRunService "uninstall"
      ${EndIf}
      StrCpy $ServiceError "Could not remove the previous sing-box service."
      Goto ${failure}
    ${EndIf}
    System::Call 'advapi32::CloseServiceHandle(p $LegacyService)'
    StrCpy $LegacyService 0
    DeleteRegKey HKLM "SYSTEM\CurrentControlSet\Services\EventLog\Application\sing-box-daemon"
    ClearErrors
  ${EndIf}
  ${If} $NativeService P<> 0
    System::Call 'advapi32::CloseServiceHandle(p $NativeService)'
    StrCpy $NativeService 0
  ${EndIf}
!macroend

!macro SFWRestoreService handle running
  ${If} ${handle} P<> 0
    ${If} ${running} == 1
      System::Call 'advapi32::StartServiceW(p ${handle}, i 0, p 0) i.s'
      Pop $ServiceCommandResult
      ${If} $ServiceCommandResult == 0
        StrCpy $ServiceError "$ServiceError$\r$\nCould not restart the previous sing-box service."
      ${EndIf}
    ${EndIf}
    System::Call 'advapi32::CloseServiceHandle(p ${handle})'
    StrCpy ${handle} 0
  ${EndIf}
!macroend

!macro SFWRollbackService
  !insertmacro SFWRestoreService $LegacyService $LegacyWasRunning
  !insertmacro SFWRestoreService $NativeService $NativeWasRunning
!macroend

!macro SFWUninstallService failure
  DetailPrint "Removing the sing-box service..."
  !insertmacro SFWRunService "uninstall"
  ${If} $ServiceCommandResult != 0
    StrCpy $ServiceError "Could not uninstall the sing-box service (error $ServiceCommandResult)."
    Goto ${failure}
  ${EndIf}
!macroend

!endif
