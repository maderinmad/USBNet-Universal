# USBNet Universal

[Türkçe — Kurulum ve kullanım kılavuzu](README.md) · **English**

USBNet shares a Windows PC’s internet connection with an Android phone over a USB cable. For example, if your PC uses Ethernet, you can get online on your phone with Wi-Fi and mobile data turned off. You don’t need root, Bluetooth or a Wi-Fi adapter on the PC.

**[Download 4.2 Stable][exe4]** · [Try 5.0 Beta 1][exe5] · [Troubleshooting](#en-help)

## USBNet 5.0 Beta 1 screenshots

Select your phone in the **Windows panel** and monitor connection status and transfer speeds in the **Android app**.

<p align="center">
  <a href="docs/screenshots/windows-en.png"><img src="docs/screenshots/windows-en.png" width="67%" alt="Windows panel showing the connected OPPO phone, Android version and USB connection checks"></a>
  <a href="docs/screenshots/android-en.png"><img src="docs/screenshots/android-en.png" width="29.1%" alt="Android app showing VPN status, download and upload speeds, and the automatic compatibility setting"></a>
</p>

*Captured in a test environment with simulated device and traffic data. Select an image to view it at full size.*

## Which version should I choose?

| | [4.2 Stable][rel4] | [5.0 Universal Beta 1][rel5] |
|---|---|---|
| Best for | One phone | Saving several phones and switching between them |
| First pairing | During Windows setup | In the Windows panel after setup |
| Everyday controls | Turkish tray menu and automatic connection | English or Turkish panel, device selection and connection checks |
| Test coverage | Connection and reconnection confirmed on an OPPO Reno 3 running Android 12 / ColorOS 12.1 | Switching and reconnection tested with simulated devices. Physical device testing is pending |
| Setup | [Download for Windows x64][exe4] · [Instructions](#en-42) | [Download for Windows x64][exe5] · [Instructions](#en-50) |

Start with **4.2** if you use one phone. Both versions share the connection with one phone at a time. Download only the `.exe` for your chosen version. It includes the Android app, ADB and Gnirehtet.

[Preparation](#en-prepare) · [Verify the connection](#en-check) · [Daily use](#en-use) · [Switch versions](#en-switch) · [Uninstall](#en-remove)

<a id="en-prepare"></a>
## 1. Prepare your PC and phone

- **PC** — Windows 10 or 11 x64, .NET Framework 4.7.2 or later and a working internet connection.
- **Phone** — Android 10 or later with access to USB debugging. You may need the manufacturer’s USB driver.
- **Cable** — A USB cable that supports data transfer. Charge-only cables won’t work.

> [!IMPORTANT]
> USB debugging lets an authorized computer run commands and install apps on your phone. Only approve computers you trust. The Windows installers and helpers have no publisher signature.

<details>
<summary>Verify the installer’s SHA-256 checksum</summary>

Before running the installer, open PowerShell in your download folder. Run the line for your version.

```powershell
Get-FileHash .\USBNet-4.2-Kurulum.exe -Algorithm SHA256
Get-FileHash .\USBNet-5.0-Universal.exe -Algorithm SHA256
```

Compare the `Hash` column with the [4.2 checksum][sha4] or [5.0 Beta checksum][sha5]. Ignore differences in capitalization. Do not run the file if the values differ.

</details>

1. Open a web page on your PC to confirm it has internet access. Disconnect any other VPN on your phone.
2. On your phone, open **Settings → About phone → Build number**. Skip this step if Developer options are already available. Tap **Build number** seven times and enter your screen lock code if prompted. Some manufacturers put this field under **Version** or **Software information**. [See Android’s device examples][dev].
3. Find **Developer options** in Settings and turn on **USB debugging**.
4. Unlock the phone and connect it to your PC. If needed, choose **File transfer (MTP)** in the USB notification. The **Allow USB debugging?** prompt may appear during installation. Approve your trusted PC.

<a id="en-42"></a>
## 2A. Install USBNet 4.2 Stable

1. Disconnect other Android devices. Leave only the phone you want to pair connected.
2. Run [USBNet-4.2-Kurulum.exe][exe4]. The installer is in Turkish. Choose whether to add a desktop shortcut (**Masaüstü**) and start at sign-in (**Oturum açıldığında başlat**). Keep the sign-in option enabled for automatic connection.
3. Keep the phone unlocked while the installer looks for it. Approve the USB debugging and app installation prompts on the phone. If the installer cannot find it, check the permissions and choose **Retry** (**Yeniden Dene**).
4. When the Windows helper starts, approve the VPN request on the phone. If you see no request, open **USBNet 4** and tap **USB bağlantısını başlat** (Start USB connection).
5. [Verify the connection](#en-check). You can skip the 5.0 setup.

**Why does the phone say USBNet 4?** The 4.2 update changed the Windows helper. The Android app kept the name USBNet 4.

<a id="en-50"></a>
## 2B. Install USBNet 5.0 Universal Beta 1

1. Run [USBNet-5.0-Universal.exe][exe5]. Choose your language, desktop shortcut and startup preferences.
2. Open **USBNet 5 Universal** after setup. If 4.2 is still running, follow [Switch versions](#en-switch).
3. In **Phones**, check the model and the last five characters of the device ID. Choose **Refresh** if the phone is missing.
4. Select **Pair** and confirm installation on the selected phone. Approve app installation and VPN access on the phone. Notification permission is optional on Android 13 and later.
5. Wait for **USB tunnel connected**. If Android blocks automatic startup, open **USBNet 5** on the phone and tap **Start USB connection**. [Check internet access](#en-check).

<a id="en-check"></a>
## 3. Verify the connection

1. On the phone, leave **Automatic compatibility** (**Otomatik uyumluluk**) on and **Google apps only** (**Google uygulamalarına özel**) off. Stop the connection before changing which apps use USB.
2. To isolate the USB connection, temporarily turn off Wi-Fi and mobile data on your phone. Keep the PC online.
3. Wait a few seconds and tap **Test connection** (**Bağlantıyı test et**). Open a fresh web page in the phone’s browser. Try updating one app in Google Play or streaming a song you haven’t downloaded in YouTube Music.

| Result | What it tells you |
|---|---|
| **USB tunnel connected** or **Telefon tünele bağlandı** | The phone reached the relay on the PC. Check internet access separately. |
| **VPN / CONNECTED** | Android’s legacy network check sees a connection. |
| **Unmetered? No** or **Sınırsız ağ mı? Hayır** | Android classifies the connection as metered. If your apps work, you can leave the settings alone. |
| **HTTP 200** or **HTTP 302** | The server replied. A 302 is a redirect. Neither response guarantees downloads or playback. |

<a id="en-use"></a>
## Daily use

Once you’re signed in to Windows and the helper is running, plug in your paired phone. Allow a few seconds for reconnection after reattaching the cable. You can close PowerShell and keep the installer for future setups.

| Action | 4.2 Stable | 5.0 Beta 1 |
|---|---|---|
| Reconnect | Double-click the tray icon or open the **USBNet 4** shortcut | Select the phone and choose **Connect** or **Reconnect** |
| Stop sharing | Right-click the tray icon and choose **Bağlantıyı kes ve çık** (Disconnect and exit) | **Pause** stops automatic switching. **Disconnect and exit** also closes the panel |
| Start again | Desktop shortcut or `%USERPROFILE%\USBNet\V4\Baslat.cmd` | **USBNet 5 Universal** in the Start menu |
| View speeds and session totals | Open **USBNet 4** on the phone | Open **USBNet 5** on the phone |

**Switch phones in 5.0** — Plug in a second phone, select it and choose **Pair**. Use **Connect** to switch between saved phones. If several saved phones are connected and none is active, choose one. **Forget** removes only the local pairing record. Closing the panel with **X** leaves the helper running in the system tray.

<a id="en-switch"></a>
## Switch between 4.2 and 5.0

The versions use separate installation folders. Android allows one active VPN per profile. [Android VPN documentation][vpn]

- **Move to 5.0** — In the panel, select **Stop the 4.2 helper when a saved phone connects and use 5.0**. This preserves the 4.2 startup shortcut.
- **Disable 4.2 at sign-in** — Press `Win + R` and run `%USERPROFILE%\USBNet\V4\OtomatikKapat.cmd`. This stops 4.2 and removes its startup shortcut. The desktop shortcut stays in place.
- **Go back to 4.2** — Clear the 4.2 checkbox in the 5.0 panel, choose **Disconnect and exit**, then open the **USBNet 4** shortcut. Approve the VPN prompt again if asked.

<a id="en-help"></a>
## Troubleshooting

| Symptom | First steps |
|---|---|
| The phone only charges | Try another data cable and USB port. Unlock the phone and choose File transfer (MTP). |
| USB permission required / `unauthorized` | Approve USB debugging on the phone. Reconnect the cable if the prompt is missing. |
| ADB shows `offline` | Unlock the phone, reconnect the cable and select **Refresh** in 5.0. |
| Missing USB driver / Code 28 | Check which device is affected in Windows Device Manager. If it’s the phone, install the [manufacturer’s USB driver][oem] if needed. |
| The tunnel connects but there is no internet | Check the PC’s internet connection first. Disconnect any other VPN and confirm the phone granted VPN access to the intended USBNet version. |
| Chrome works but Play downloads stall or Music says offline | Check the network status with **Automatic compatibility** enabled. Reopen the affected app after the connection is ready. Check Play Store download preferences. |
| Reconnecting the cable does nothing | Check that the helper is running in the system tray. For 4.2, connect only the paired phone. In 5.0, select the phone and choose **Connect**. |

<details>
<summary>Watch the connection log in PowerShell</summary>

Run only the command for your version. The log appears after the helper writes its first entry.

**4.2 Stable**

```powershell
Get-Content "$env:USERPROFILE\USBNet\V4\Durum42.txt" -Encoding UTF8 -Tail 30 -Wait
```

**5.0 Beta 1** · You can also choose **Open folder** in the panel.

```powershell
Get-Content "$env:LOCALAPPDATA\USBNet5\USBNet5.log" -Encoding UTF8 -Tail 30 -Wait
```

Press `Ctrl + C` to stop watching the log. When [reporting an issue][issues], include the USBNet version, phone model, Android version and steps to reproduce it. Redact serial numbers and personal details. Keep `telefon.txt` and `phones.tsv` private.

</details>

<a id="en-remove"></a>
## Privacy and removal

USBNet routes IPv4 traffic through your PC over USB. The default DNS server is `8.8.8.8`. The test button sends HTTPS requests to Google servers. Device IDs and preferences stay in your Windows profile. Mobile data may take over if the VPN disconnects.

- **4.2** — Run `OtomatikKapat.cmd` first. Remove **USBNet 4** in Android settings, then remove the Windows desktop shortcut and `%USERPROFILE%\USBNet\V4` folder. Keep the shared `platform-tools` folder if other tools use it.
- **5.0** — Uninstall **USBNet 5.0 Universal** from **Windows Settings → Apps**. Separately remove **USBNet 5** from the phone.
- Turn off USB debugging when you no longer need it. You can also revoke previous USB debugging authorizations in Developer options. This affects other authorized computers too.

## Source and license

The main branch contains the 5.0 Beta source. The Android client is based on [Genymobile Gnirehtet 2.5.1][upstream].

[4.2 source][src4] · [Build and test 5.0](BUILD.md) · [Third-party notices](NOTICE) · [Apache 2.0](LICENSE)

[exe4]: https://github.com/maderinmad/USBNet-Universal/releases/download/v4.2.0/USBNet-4.2-Kurulum.exe
[exe5]: https://github.com/maderinmad/USBNet-Universal/releases/download/v5.0.0-beta.1/USBNet-5.0-Universal.exe
[rel4]: https://github.com/maderinmad/USBNet-Universal/releases/tag/v4.2.0
[rel5]: https://github.com/maderinmad/USBNet-Universal/releases/tag/v5.0.0-beta.1
[sha4]: https://github.com/maderinmad/USBNet-Universal/releases/download/v4.2.0/SHA256SUMS.txt
[sha5]: https://github.com/maderinmad/USBNet-Universal/releases/download/v5.0.0-beta.1/SHA256SUMS.txt
[src4]: https://github.com/maderinmad/USBNet-Universal/tree/v4.2.0
[issues]: https://github.com/maderinmad/USBNet-Universal/issues
[dev]: https://developer.android.com/studio/debug/dev-options
[oem]: https://developer.android.com/studio/run/oem-usb
[vpn]: https://developer.android.com/develop/connectivity/vpn
[upstream]: https://github.com/Genymobile/gnirehtet/tree/v2.5.1
