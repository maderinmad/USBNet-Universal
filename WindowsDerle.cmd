@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /target:winexe /codepage:65001 /optimize+ /win32icon:mark.ico /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Management.dll /out:USBNet5.exe Program.cs Dashboard.cs Engine.cs
