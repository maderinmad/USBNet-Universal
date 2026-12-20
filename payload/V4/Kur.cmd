@echo off
setlocal
cd /d "%~dp0" || exit /b 1
echo USBNet 4 - APK kurulumu, masaustu ve oturum acilis kisayollari
echo Tek bir USB telefonu bagla. Gerekirse telefon ekranindaki izinleri onayla.
start "" /wait "%~dp0USBNet4.exe" install
if errorlevel 1 exit /b 1
set "USB4=%~dp0USBNet4.exe"
powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; $w=New-Object -ComObject WScript.Shell; foreach($name in @('DesktopDirectory','Startup')){ $folder=[Environment]::GetFolderPath($name); $link=$w.CreateShortcut((Join-Path $folder 'USBNet 4.lnk')); $link.TargetPath=$env:USB4; $link.WorkingDirectory=Split-Path -Parent $env:USB4; $link.Description='USBNet 4'; $link.Save() }"
if errorlevel 1 echo Kisayollar olusturulamadi. Baslat.cmd kullanilabilir.
start "" "%~dp0USBNet4.exe"
echo USBNet 4 baslatildi. Ilk VPN iznini telefonda onayla.
