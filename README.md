# USBNet 4.2 · Kararlı sürüm

Windows bilgisayarının internetini USB kablosuyla bir Android telefona aktar. Root gerekmez.

**[Windows x64 kurucusunu indir](https://github.com/maderinmad/USBNet-Universal/releases/download/v4.2.0/USBNet-4.2-Kurulum.exe)** · [Kurulum ve kullanım](payload/V4/Kilavuz.txt) · [SHA-256](https://github.com/maderinmad/USBNet-Universal/releases/download/v4.2.0/SHA256SUMS.txt)

Windows 10/11 x64, .NET Framework 4.7.2+, Android 10+ ve veri aktarabilen USB kablosu gerekir. USB hata ayıklamayı yalnızca güvendiğin bilgisayarda onayla. Eşleştirme sırasında tek bir telefon bağla. Telefonda uygulama yükleme ve VPN izinlerini onayla.

Windows yardımcısı 4.2, Android istemcisi USBNet 4 olarak görünür. VPN üzerinden IPv4 trafiği bilgisayara yönlendirilir. Varsayılan DNS 8.8.8.8’dir. Windows kurucusu ve yardımcı programı yayıncı sertifikasıyla imzalanmamıştır.

## Kaynaktan derleme

1. Windows üzerinde .NET Framework C# derleyicisiyle `WindowsDerle.cmd` çalıştır. Windows yardımcısının adı `USBNet4.exe` olur. Mono ile benzetim testleri için Linux üzerinde aynı dosyayı `mcs -r:System.Drawing -r:System.Windows.Forms -out:USBNet4.exe USBNet4.cs` ile derleyip `bash Test.sh` çalıştır.
2. Linux üzerinde JDK 17 veya 21, OpenSSL, Android SDK 35 ve Build Tools 35.0.0 ile `ANDROID_HOME` ayarlayıp `bash build.sh` çalıştır. Geçici imza anahtarı oluşturulur. Farklı anahtarla imzalanmış APK mevcut uygulamanın üzerine kurulamaz.
3. `USBNet4.exe`, `USBNet.apk` ve `LICENSE` dosyalarını `payload/V4` dizinine kopyala.
4. `payload/platform-tools` dizinine [Google Platform Tools](https://developer.android.com/tools/releases/platform-tools) Windows 37.0.3 paketinden adb.exe, AdbWinApi.dll, AdbWinUsbApi.dll, source.properties ve NOTICE.txt dosyalarını, [Gnirehtet 2.5.1](https://github.com/Genymobile/gnirehtet/releases/tag/v2.5.1) Windows x64 paketinden gnirehtet.exe dosyasını koy. Bu dizindeki tüm dosyalar kurucuya eklenir.
5. NSIS 3 ile `makensis -INPUTCHARSET UTF8 setup.nsi` çalıştır.

[Kaynak bildirimleri](NOTICE) · [Lisans](LICENSE)
