@echo off
start "" /wait "%~dp0USBNet4.exe" stop
exit /b %errorlevel%
