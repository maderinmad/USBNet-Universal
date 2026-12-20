@echo off
setlocal
set "USB4=%~dp0USBNet4.exe"
powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; $f=Join-Path ([Environment]::GetFolderPath('Startup')) 'USBNet 4.lnk'; if(Test-Path -LiteralPath $f){ $w=New-Object -ComObject WScript.Shell; if($w.CreateShortcut($f).TargetPath -eq $env:USB4){Remove-Item -LiteralPath $f} }"
if errorlevel 1 exit /b 1
call "%~dp0Durdur.cmd"
