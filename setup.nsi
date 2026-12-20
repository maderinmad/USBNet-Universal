Unicode true
RequestExecutionLevel user
!include "MUI2.nsh"
!include "x64.nsh"
!include "LogicLib.nsh"
Name "USBNet 4.2"
OutFile "USBNet-4.2-Kurulum.exe"
BrandingText "USBNet 4.2  |  USB internet paylaşımı"
SetCompressor /SOLID lzma
CRCCheck force
ShowInstDetails show
VIProductVersion "4.2.0.0"
VIAddVersionKey "ProductName" "USBNet"
VIAddVersionKey "FileDescription" "USBNet 4.2 Kurulum"
VIAddVersionKey "FileVersion" "4.2.0.0"
VIAddVersionKey "LegalCopyright" "Gnirehtet contributors / USBNet"
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TITLE "USBNet 4.2 kurulumu"
!define MUI_WELCOMEPAGE_TEXT "Bilgisayarının internetini USB kablosuyla Android telefonuna aktar.$\r$\n$\r$\n1. Tek bir telefon bağla, ekran kilidini aç ve USB hata ayıklamayı etkinleştir.$\r$\n$\r$\n2. Yalnızca güvendiğin bilgisayarda USB iznini onayla. Başka bir VPN açıksa durdur.$\r$\n$\r$\n3. Telefonda uygulama yükleme ve VPN izinlerini onayla.$\r$\n$\r$\nKurulum geçerli kullanıcıya yapılır. Masaüstü kısayolu ve oturum açılışında başlatma seçeneği sunulur."
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_TITLE "USBNet 4.2 kuruldu"
!define MUI_FINISHPAGE_TEXT "Telefonda VPN iznini onayla. USBNet 4 uygulamasında otomatik uyumluluk açık kalsın.$\r$\n$\r$\nWindows yardımcısı saat yanındaki simgeden yönetilir. Kabloyu yeniden taktığında bağlantıyı otomatik olarak dener."
!define MUI_FINISHPAGE_SHOWREADME "$INSTDIR\V4\Kilavuz.txt"
!define MUI_FINISHPAGE_SHOWREADME_TEXT "Kullanım kılavuzunu aç"
!define MUI_FINISHPAGE_SHOWREADME_NOTCHECKED
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_LANGUAGE "Turkish"

Function .onInit
  ${IfNot} ${RunningX64}
    MessageBox MB_ICONSTOP "Bu kurulum 64 bit Windows gerektirir."
    Abort
  ${EndIf}
  SetRegView 64
  ReadRegDWORD $0 HKLM "SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" "Release"
  ${If} $0 < 461808
    MessageBox MB_ICONSTOP ".NET Framework 4.7.2 veya daha yeni bir sürüm gerekli."
    Abort
  ${EndIf}
  SetShellVarContext current
  StrCpy $INSTDIR "$PROFILE\USBNet"
FunctionEnd

Section "USBNet 4.2, ADB ve telefon uygulaması" Core
  SectionIn RO
  InitPluginsDir
  SetOutPath "$PLUGINSDIR"
  File "payload\V4\USBNet4.exe"
  File "payload\V4\USBNet.apk"
  !macro CheckExisting file
  ${If} ${FileExists} "$INSTDIR\V4\${file}"
    nsExec::ExecToStack '"$SYSDIR\fc.exe" /b "$INSTDIR\V4\${file}" "$PLUGINSDIR\${file}"'
    Pop $0
    Pop $1
    ${If} $0 != "0"
      MessageBox MB_ICONSTOP "V4 klasöründe farklı bir sürüm var. Mevcut kurulumun korunması için işlem durduruldu."
      Abort
    ${EndIf}
  ${EndIf}
  !macroend
  !insertmacro CheckExisting USBNet4.exe
  !insertmacro CheckExisting USBNet.apk
  ${If} ${FileExists} "$INSTDIR\V4\telefon.txt"
    MessageBox MB_YESNO|MB_DEFBUTTON2 "USBNet 4.2 zaten kurulu. Yeniden eşleştirme sırasında bağlantı geçici olarak kesilir. Devam edilsin mi?" IDYES +2
    Abort
    ExecWait '"$INSTDIR\V4\USBNet4.exe" stop' $0
    Sleep 1200
  ${EndIf}
  SetOverwrite off
  SetOutPath "$INSTDIR\platform-tools"
  File "payload\platform-tools\*"
  SetOutPath "$INSTDIR\V4"
  File "payload\V4\*.cmd"
  File "payload\V4\LICENSE"
  File "payload\V4\Kilavuz.txt"
  ${IfNot} ${FileExists} "$INSTDIR\V4\USBNet4.exe"
    CopyFiles /SILENT "$PLUGINSDIR\USBNet4.exe" "$INSTDIR\V4"
  ${EndIf}
  ${IfNot} ${FileExists} "$INSTDIR\V4\USBNet.apk"
    CopyFiles /SILENT "$PLUGINSDIR\USBNet.apk" "$INSTDIR\V4"
  ${EndIf}
  SetOverwrite on
  DetailPrint "Telefon bağlantısı denetleniyor. USB iznini telefonda onayla."
  nsExec::ExecToStack /TIMEOUT=15000 '"$INSTDIR\platform-tools\adb.exe" start-server'
  Pop $0
  Pop $1
  retryUsb:
  nsExec::ExecToStack /TIMEOUT=10000 '"$INSTDIR\platform-tools\adb.exe" -d get-state'
  Pop $0
  Pop $1
  StrCpy $2 $1 6
  ${If} $0 != "0"
  ${OrIf} $2 != "device"
    MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "ADB telefona erişemedi. Tek telefon bağla, kilidi aç, USB hata ayıklama iznini onayla ve gerekirse Dosya aktarımı seç. USB sürücüsünü kontrol et." IDRETRY retryUsb
    Abort
  ${EndIf}
  DetailPrint "USBNet 4 telefona yükleniyor. Telefon ekranındaki isteği onayla."
  ClearErrors
  ExecWait '"$INSTDIR\V4\USBNet4.exe" install' $0
  IfErrors badPair
  StrCmp $0 0 paired
  badPair:
    MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "Telefon eşleştirilemedi. Kabloyu, güvenlik izinlerini ve telefon seçimini kontrol et." IDRETRY retryUsb
    Abort
  paired:
SectionEnd
Section "Masaüstüne USBNet 4 kısayolu ekle" Desktop
  CreateShortcut "$DESKTOP\USBNet 4.lnk" "$INSTDIR\V4\USBNet4.exe"
SectionEnd
Section "Windows oturumu açıldığında başlat" Startup
  CreateShortcut "$SMSTARTUP\USBNet 4.lnk" "$INSTDIR\V4\USBNet4.exe"
SectionEnd
Section "-Start"
  SetOutPath "$INSTDIR\V4"
  Exec '"$INSTDIR\V4\USBNet4.exe"'
SectionEnd
!insertmacro MUI_FUNCTION_DESCRIPTION_BEGIN
!insertmacro MUI_DESCRIPTION_TEXT ${Core} "İmzalı Android uygulaması, Windows yardımcısı, ADB ve Gnirehtet. Telefonun seri numarası eşleştirme için bilgisayarında saklanır."
!insertmacro MUI_DESCRIPTION_TEXT ${Desktop} "Bağlantıyı masaüstünden yeniden başlat."
!insertmacro MUI_DESCRIPTION_TEXT ${Startup} "Bilgisayar açıldığında yardımcı program USB bağlantısını bekler."
!insertmacro MUI_FUNCTION_DESCRIPTION_END
