# USBNet Universal

Windows bilgisayarının internetini USB kablosuyla Android telefona aktar. Root, Wi-Fi adaptörü ve Bluetooth gerekmez.

| Sürüm | Kullanım | Windows x64 | Ayrıntılar |
|---|---|---|---|
| **4.2 · Kararlı** | Tek telefon, otomatik USB bağlantısı | [4.2 indir](https://github.com/maderinmad/USBNet-Universal/releases/download/v4.2.0/USBNet-4.2-Kurulum.exe) | [Sürüm notları ve SHA-256](https://github.com/maderinmad/USBNet-Universal/releases/tag/v4.2.0) |
| **5.0 Universal · Beta 1** | Çoklu telefon kaydı ve Windows paneli | [5.0 Beta indir](https://github.com/maderinmad/USBNet-Universal/releases/download/v5.0.0-beta.1/USBNet-5.0-Universal.exe) | [Sürüm notları ve SHA-256](https://github.com/maderinmad/USBNet-Universal/releases/tag/v5.0.0-beta.1) |

## 4.2 ile ilk bağlantı

Windows kurucusunu çalıştır. Tek bir telefon bağla, ekran kilidini aç ve güvendiğin bilgisayara USB hata ayıklama izni ver. Telefonda uygulama yükleme ve VPN izinlerini onayla. Android uygulaması **USBNet 4**, Windows yardımcısı **4.2** olarak görünür.

[4.2 kullanım kılavuzu](https://github.com/maderinmad/USBNet-Universal/blob/v4.2.0/payload/V4/Kilavuz.txt) · [4.2 kaynak kodu](https://github.com/maderinmad/USBNet-Universal/tree/v4.2.0)

## 5.0 Universal Beta 1

Ana daldaki kod ve aşağıdaki panel talimatları 5.0 sürümüne aittir. [Türkçe / English guide](Guide.txt)

> **Ön sürüm** · 5.0 için bağlantı ve cihaz değiştirme testleri benzetimle yapıldı. Fiziksel Android cihaz ve Windows masaüstü testleri henüz tamamlanmadı. Kurucu ve Windows yardımcısının yayıncı imzası yoktur.

### İlk bağlantı

1. Windows 10 veya 11 x64 üzerinde kurucuyu çalıştır. .NET Framework 4.7.2 veya üzeri gereklidir.
2. Android 10 veya üzeri telefonda USB hata ayıklamayı aç. Veri aktarabilen kabloyla bağla. Yalnızca güvendiğin bilgisayarı yetkilendir.
3. Panelden telefonunu seç ve **Eşleştir** düğmesine bas. Telefonda uygulama yükleme ve VPN izinlerini onayla.
4. USBNet 4.2 açıksa geçiş kutusunu işaretle veya eski yardımcıdan çık. Telefon uygulamasında **Otomatik uyumluluk** açık kalsın.
5. Bağlantıyı telefonundaki tarayıcıdan dene. Birden fazla kayıtlı telefon varsa **Bağlan** ile cihaz değiştir. Aynı anda tek telefon aktiftir.

### Özellikler

- Türkçe ve İngilizce Windows paneli, Android uygulaması ve kurucu
- Marka, model, Android sürümü ve USB hata durumlarını algılama
- Kayıtlı telefonlar için otomatik yeniden bağlantı
- Telefon üzerinde canlı indirme ve yükleme grafiği
- Android sürümüne göre VPN uyumluluk kontrolleri
- 4.2 ile ayrı kurulum klasörleri ve paket adları

## Gizlilik ve sınırlar

USB hata ayıklama, yetkilendirilen bilgisayara telefon üzerinde geniş erişim verir. Telefon kimlikleri ve tercihler Windows hesabında yerel olarak saklanır. Destek kaydı açarken cihaz kimliğini, hesap bilgilerini ve günlüklerdeki özel bilgileri çıkar.

USBNet IPv4 trafiğini VPN üzerinden bilgisayara aktarır. Varsayılan DNS 8.8.8.8’dir. VPN kapanınca mobil veri devreye girebilir. Android profilinde aynı anda tek VPN kullanılabilir. Bazı üreticilerin USB sürücülerini ayrıca kurmak gerekebilir. Uygulama uyumluluğu cihazdan cihaza değişebilir.

## Geliştirme

[Derleme ve test adımları](BUILD.md) · [Kaynak bildirimleri](NOTICE) · [Lisans](LICENSE)

Android istemcisi [Genymobile Gnirehtet 2.5.1](https://github.com/Genymobile/gnirehtet/tree/v2.5.1) tabanlıdır. Aktarım sunucusu ve ADB dosyaları kurucuya paketleme sırasında eklenir.

## English

USBNet shares a Windows PC’s internet connection with an Android phone over a USB data cable. No root required. Install the Windows package, authorize USB debugging on a trusted PC, choose **Pair**, then approve the app and VPN prompts. Version 4.2 is the stable single-phone release. The 5.0 preview has been tested with simulated devices. See the [English instructions](Guide.txt) for limitations, privacy details and troubleshooting.
