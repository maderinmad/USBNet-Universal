# Build and test

The Windows helper targets .NET Framework 4.7.2. The Android app uses API 29 as its minimum and targets API 33. The packaged APK has its own signing identity. No private signing keys are stored in the repository.

## Windows helper

Run `WindowsDerle.cmd` from a Windows developer environment with the .NET Framework C# compiler and the referenced desktop assemblies. Run `USBNet5.exe check` to test device filtering and selection. Check the process exit code, which is zero for success.

## Android client

On Linux, set `ANDROID_HOME` to a local Android SDK with platform 35 and Build Tools 35.0.0. Install JDK 17 or 21 and OpenSSL. Run `bash build-android.sh`. The output is `USBNet.apk`. The script makes a disposable signing key for each build. A locally built APK cannot update an already installed copy signed with a different key. Use a separate test phone or uninstall only the conflicting USBNet 5 app first.

## Integration test

Run `bash test-sim.sh` on Linux with Mono, mcs, WinForms, System.Drawing and System.Management installed. The test uses simulated ADB and relay processes in a temporary directory. It does not communicate with a real phone.

## Installer

1. Put the Windows and Android outputs in this directory. Keep the APK name `USBNet.apk`. NSIS renames it to `USBNet5.apk` on installation.
2. Under `platform-tools/`, place only adb.exe, AdbWinApi.dll, AdbWinUsbApi.dll, NOTICE.txt and source.properties from [Google Platform Tools for Windows](https://developer.android.com/tools/releases/platform-tools), plus gnirehtet.exe from [Gnirehtet Rust Windows x64 v2.5.1](https://github.com/Genymobile/gnirehtet/releases/tag/v2.5.1). The installer includes every file in this directory.
3. Run `makensis -INPUTCHARSET UTF8 setup.nsi` with NSIS 3 on Linux. On Windows use the NSIS compiler with UTF-8 input. Inspect the installer contents before publishing.

Original build input ZIP SHA-256 values

| Input | SHA-256 |
| --- | --- |
| Google Platform Tools Windows 37.0.3 | `89d108360a3bf2924d3bea837239edaccc22fd6ff5befd3787c4348a9fe4f09d` |
| Gnirehtet Rust Windows x64 2.5.1 | `7f5b1063e7895182aa60def1437e50363c3758144088dcd079037bb7c3c46a1c` |

Google’s latest download can change. Verify the origin and license notices of any replacement version.
