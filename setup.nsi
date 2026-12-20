Unicode true
RequestExecutionLevel user
!include "MUI2.nsh"
!include "x64.nsh"
!include "LogicLib.nsh"
Name "USBNet 5.0 Universal"
OutFile "USBNet-5.0-Universal.exe"
BrandingText "USBNet   /   5.0 Universal"
SetCompressor /SOLID lzma
CRCCheck force
VIProductVersion "5.0.0.0"
VIAddVersionKey "ProductName" "USBNet 5 Universal"
VIAddVersionKey "FileDescription" "USBNet 5.0 Universal Setup"
VIAddVersionKey "FileVersion" "5.0.0.0"
VIAddVersionKey "LegalCopyright" "Gnirehtet contributors / USBNet"
!define MUI_ICON "mark.ico"
!define MUI_UNICON "mark.ico"
!define MUI_ABORTWARNING
!define MUI_LANGDLL_ALLLANGUAGES
!define MUI_WELCOMEPAGE_TITLE "$(hello)"
!define MUI_WELCOMEPAGE_TEXT "$(welcome)"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_TITLE "$(ready)"
!define MUI_FINISHPAGE_TEXT "$(finish)"
!define MUI_FINISHPAGE_RUN "$INSTDIR\USBNet5.exe"
!define MUI_FINISHPAGE_RUN_TEXT "$(launch)"
!define MUI_FINISHPAGE_SHOWREADME "$INSTDIR\Guide.txt"
!define MUI_FINISHPAGE_SHOWREADME_TEXT "$(guide)"
!define MUI_FINISHPAGE_SHOWREADME_NOTCHECKED
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Turkish"
!insertmacro MUI_LANGUAGE "English"
!insertmacro MUI_RESERVEFILE_LANGDLL

LangString hello 1055 "USBNet 5.0 Universal kurulumu"
LangString hello 1033 "USBNet 5.0 Universal setup"
LangString welcome 1055 "Bilgisayarının internetini USB üzerinden Android telefonuna aktar.$\r$\n$\r$\nKurulum, Windows panelini ve gerekli bağlantı araçlarını ayrı bir klasöre yükler. USBNet 4.2 dosyaları korunur.$\r$\n$\r$\nTelefonu kurulumdan sonra panelden seçip eşleştir. USB hata ayıklamaya yalnızca güvendiğin bilgisayarlarda izin ver.$\r$\n$\r$\nWindows x64 ve Android 10 veya üstü gerekir."
LangString welcome 1033 "Share your computer’s internet connection with an Android phone over USB.$\r$\n$\r$\nSetup installs the Windows panel and connection tools in a separate folder. USBNet 4.2 files are preserved.$\r$\n$\r$\nSelect and pair your phone in the panel after setup. Only allow USB debugging on trusted computers.$\r$\n$\r$\nRequires x64 Windows and Android 10 or later."
LangString ready 1055 "Windows paneli hazır"
LangString ready 1033 "Your Windows panel is ready"
LangString finish 1055 "Telefonda USB hata ayıklamayı aç. Veri kablosunu tak ve telefonda USB iznini onayla.$\r$\n$\r$\nPanelden telefonu seçip Eşleştir’e bas. Telefonda kurulum ve VPN izinlerini onayla.$\r$\n$\r$\n4.2 açıksa geçiş için paneldeki 4.2 kutusunu işaretle. Aynı anda tek telefon bağlantıyı kullanır."
LangString finish 1033 "Enable USB debugging, connect a data cable and approve USB access.$\r$\n$\r$\nSelect the phone in the panel and click Pair. Approve app installation and the VPN prompt on your phone.$\r$\n$\r$\nIf 4.2 is running, use the 4.2 checkbox in the panel to switch. Only one phone connects at a time."
LangString launch 1055 "USBNet 5 panelini aç"
LangString launch 1033 "Open USBNet 5"
LangString guide 1055 "Kullanım kılavuzunu aç"
LangString guide 1033 "Open user guide"
LangString main 1055 "Windows paneli, Android uygulaması ve USB araçları"
LangString main 1033 "Windows panel, Android app and USB tools"
LangString desktop 1055 "Masaüstü kısayolu"
LangString desktop 1033 "Desktop shortcut"
LangString startup 1055 "Oturum açıldığında USB bağlantılarını izle"
LangString startup 1033 "Monitor USB devices at sign-in"
LangString req 1055 "64 bit Windows ve .NET Framework 4.7.2 veya üstü gerekiyor."
LangString req 1033 "Requires x64 Windows and .NET Framework 4.7.2 or newer."
LangString waitmsg 1055 "USBNet 5 hâlâ çalışıyor. Panelden çıkıp yeniden dene."
LangString waitmsg 1033 "USBNet 5 is still running. Exit from the panel and try again."
LangString corehint 1055 "Telefon bilgileri yerel olarak kaydedilir. Telefon sürücüsü ayrıca gerekebilir."
LangString corehint 1033 "Phone details are stored locally. You may need a separate phone driver."
LangString delphone 1055 "Telefon uygulamasını kaldırmak için Android ayarlarında USBNet 5’i seç."
LangString delphone 1033 "To remove the phone app, uninstall USBNet 5 in Android settings."
!define key "Software\Microsoft\Windows\CurrentVersion\Uninstall\USBNet5Universal"
Function .onInit
  !insertmacro MUI_LANGDLL_DISPLAY
  SetShellVarContext current
  ${IfNot} ${RunningX64}
    MessageBox MB_ICONSTOP "$(req)"
    Abort
  ${EndIf}
  SetRegView 64
  ReadRegDWORD $0 HKLM "SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" "Release"
  ${If} $0 < 461808
    MessageBox MB_ICONSTOP "$(req)"
    Abort
  ${EndIf}
  StrCpy $INSTDIR "$LOCALAPPDATA\USBNet5"
FunctionEnd
Function un.onInit
  SetRegView 64
  SetShellVarContext current
  ReadRegStr $LANGUAGE HKCU "${key}" "UiLanguage"
FunctionEnd
!macro stop5
  ${If} ${FileExists} "$INSTDIR\USBNet5.exe"
    ExecWait '"$INSTDIR\USBNet5.exe" stop' $0
    ${If} $0 != 0
      MessageBox MB_ICONSTOP "$(waitmsg)"
      Abort
    ${EndIf}
    Sleep 500
  ${EndIf}
!macroend
Section "$(main)" Core
  SectionIn RO
  !insertmacro stop5
  SetOutPath "$INSTDIR\platform-tools"
  SetOverwrite off
  File "platform-tools\*"
  SetOverwrite on
  SetOutPath "$INSTDIR"
  File "USBNet5.exe"
  File /oname=USBNet5.apk "USBNet.apk"
  File "LICENSE"
  File "Guide.txt"
  ${IfNot} ${FileExists} "$INSTDIR\options.txt"
    FileOpen $0 "$INSTDIR\options.txt" w
    ${If} $LANGUAGE == 1055
      FileWrite $0 "TR$\r$\n0"
    ${Else}
      FileWrite $0 "EN$\r$\n0"
    ${EndIf}
    FileClose $0
  ${EndIf}
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  WriteRegStr HKCU "${key}" "UiLanguage" "$LANGUAGE"
  WriteRegStr HKCU "${key}" "DisplayName" "USBNet 5.0 Universal"
  WriteRegStr HKCU "${key}" "DisplayVersion" "5.0"
  WriteRegStr HKCU "${key}" "DisplayIcon" "$INSTDIR\USBNet5.exe"
  WriteRegStr HKCU "${key}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  CreateShortcut "$SMPROGRAMS\USBNet 5 Universal.lnk" "$INSTDIR\USBNet5.exe"
SectionEnd
Section "$(desktop)" Desk
  CreateShortcut "$DESKTOP\USBNet 5 Universal.lnk" "$INSTDIR\USBNet5.exe"
SectionEnd
Section "$(startup)" Boot
  CreateShortcut "$SMSTARTUP\USBNet 5 Universal.lnk" "$INSTDIR\USBNet5.exe" "tray"
SectionEnd
!insertmacro MUI_FUNCTION_DESCRIPTION_BEGIN
 !insertmacro MUI_DESCRIPTION_TEXT ${Core} "$(corehint)"
 !insertmacro MUI_DESCRIPTION_TEXT ${Desk} "$(desktop)"
 !insertmacro MUI_DESCRIPTION_TEXT ${Boot} "$(startup)"
!insertmacro MUI_FUNCTION_DESCRIPTION_END
Section "Uninstall"
  !insertmacro stop5
  Delete "$SMPROGRAMS\USBNet 5 Universal.lnk"
  Delete "$SMSTARTUP\USBNet 5 Universal.lnk"
  Delete "$DESKTOP\USBNet 5 Universal.lnk"
  DeleteRegKey HKCU "${key}"
  Delete "$INSTDIR\USBNet5.exe"
  Delete "$INSTDIR\USBNet5.apk"
  Delete "$INSTDIR\LICENSE"
  Delete "$INSTDIR\Guide.txt"
  Delete "$INSTDIR\phones.tsv"
  Delete "$INSTDIR\options.txt"
  Delete "$INSTDIR\USBNet5.log"
  Delete "$INSTDIR\platform-tools\adb.exe"
  Delete "$INSTDIR\platform-tools\gnirehtet.exe"
  Delete "$INSTDIR\platform-tools\AdbWinApi.dll"
  Delete "$INSTDIR\platform-tools\AdbWinUsbApi.dll"
  Delete "$INSTDIR\platform-tools\NOTICE.txt"
  Delete "$INSTDIR\platform-tools\source.properties"
  RMDir "$INSTDIR\platform-tools"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir "$INSTDIR"
  MessageBox MB_OK "$(delphone)"
SectionEnd
