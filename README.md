# USBNet Universal

**Türkçe** · [English — Installation and user guide](README.en.md)

USBNet, Windows bilgisayarının internetini USB kablosuyla Android telefona aktarır. Örneğin bilgisayarın Ethernet’e bağlıysa telefonda Wi-Fi veya mobil veri kullanmadan internete girebilirsin. Root, Bluetooth ve bilgisayarda Wi-Fi adaptörü gerekmez.

**[4.2 Kararlı sürümü indir][exe4]** · [5.0 Beta 1’i dene][exe5] · [Sorun giderme](#tr-help)

## USBNet 5.0 Beta 1 ekran görüntüleri

**Windows paneli** üzerinden telefonu seçebilir, **Android uygulamasında** bağlantı durumunu ve anlık aktarım hızlarını izleyebilirsin.

<p align="center">
  <a href="docs/screenshots/windows-tr.png"><img src="docs/screenshots/windows-tr.png" width="67%" alt="Windows panelinde bağlı OPPO telefonu, Android sürümü ve USB bağlantı denetimi"></a>
  <a href="docs/screenshots/android-tr.png"><img src="docs/screenshots/android-tr.png" width="29.1%" alt="Android uygulamasında VPN durumu, indirme ve yükleme hızları ve otomatik uyumluluk ayarı"></a>
</p>

*Görüntüler test ortamında örnek cihaz ve trafik verileriyle alındı. Tam boy görmek için görsele tıkla.*

## Hangi sürümü seçmeliyim?

| | [4.2 Kararlı][rel4] | [5.0 Universal Beta 1][rel5] |
|---|---|---|
| Kime uygun? | Tek telefon kullananlara | Birden fazla telefon kaydedip aralarında geçiş yapanlara |
| İlk eşleştirme | Windows kurucusunda | Kurulumdan sonra Windows panelinde |
| Günlük kullanım | Saat yanındaki simge ve otomatik bağlantı | Türkçe veya İngilizce panel, cihaz seçimi ve bağlantı denetimi |
| Test durumu | OPPO Reno 3, Android 12 / ColorOS 12.1 üzerinde bağlantı ve yeniden bağlantı doğrulandı | Cihaz değiştirme ve yeniden bağlantı benzetimle sınandı. Fiziksel cihaz testleri henüz tamamlanmadı |
| Kurulum | [Windows x64 indir][exe4] · [Adımlara git](#tr-42) | [Windows x64 indir][exe5] · [Adımlara git](#tr-50) |

İlk kez kullanıyorsan **4.2** ile başla. İki sürüm de aynı anda bir telefona internet aktarır. Yalnızca seçtiğin sürümün `.exe` dosyasını indirmen yeterli. Android uygulaması, ADB ve Gnirehtet kurucuya dahildir.

[Hazırlık](#tr-prepare) · [Bağlantıyı doğrulama](#tr-check) · [Günlük kullanım](#tr-use) · [Sürüm değiştirme](#tr-switch) · [Kaldırma](#tr-remove)

<a id="tr-prepare"></a>
## 1. Bilgisayarı ve telefonu hazırla

- **Bilgisayar** — İnternet bağlantısı, Windows 10 veya 11 x64 ve .NET Framework 4.7.2 veya üzeri.
- **Telefon** — Android 10 veya üzeri ve USB hata ayıklamayı açma yetkisi. Üreticinin USB sürücüsü ayrıca gerekebilir.
- **Kablo** — Veri aktarımını destekleyen bir USB kablosu. Yalnızca şarj eden kablolarla bağlantı kurulamaz.

> [!IMPORTANT]
> USB hata ayıklama, yetkilendirdiğin bilgisayara telefonda komut çalıştırma ve uygulama yükleme izni verir. Yalnızca güvendiğin bilgisayarı onayla. Windows kurucularında ve yardımcı uygulamalarda yayıncı imzası yoktur.

<details>
<summary>İndirilen dosyanın SHA-256 değerini kontrol et</summary>

Kurucuyu çalıştırmadan önce indirdiğin klasörde PowerShell aç. Seçtiğin sürüme ait satırı çalıştır.

```powershell
Get-FileHash .\USBNet-4.2-Kurulum.exe -Algorithm SHA256
Get-FileHash .\USBNet-5.0-Universal.exe -Algorithm SHA256
```

`Hash` sütununu [4.2 doğrulama dosyası][sha4] veya [5.0 Beta doğrulama dosyası][sha5] ile karşılaştır. Büyük ve küçük harf farkı önemli değildir. Değerler uyuşmuyorsa dosyayı çalıştırma.

</details>

1. Bilgisayarda bir web sayfası açıp internet bağlantısını kontrol et. Telefonda başka bir VPN açıksa durdur.
2. Telefonda **Ayarlar → Telefon hakkında → Derleme numarası** bölümüne git. Geliştirici seçenekleri zaten açıksa bu adımı atla. Derleme numarasına yedi kez dokun ve istenirse ekran kilidini doğrula. Bazı modellerde bu alan **Sürüm** veya **Yazılım bilgileri** altındadır. [Android’in model örneklerine bak][dev].
3. Ayarlarda **Geliştirici seçenekleri** bölümünü bul ve **USB hata ayıklama** seçeneğini aç.
4. Telefonun kilidini açıp kabloyu bağla. Gerekirse USB bildiriminden **Dosya aktarımı (MTP)** seç. **USB hata ayıklamaya izin verilsin mi?** sorusu kurulum sırasında da çıkabilir. Kendi bilgisayarını onayla.

<a id="tr-42"></a>
## 2A. USBNet 4.2 Kararlı kurulumu

1. Diğer Android cihazlarını bilgisayardan ayır. Yalnızca eşleştirmek istediğin telefon bağlı kalsın.
2. [USBNet-4.2-Kurulum.exe][exe4] dosyasını çalıştır. Masaüstü kısayolu ve oturum açılışında başlatma seçeneklerini belirle. Kablo takılınca otomatik bağlantı için başlangıç seçeneğini açık bırak.
3. Kurucu telefonu ararken ekran kilidini açık tut. Telefonda USB yetkilendirme ve uygulama yükleme isteklerini onayla. Kurucu telefonu bulamazsa izinleri kontrol edip **Yeniden Dene** seçeneğini kullan.
4. Windows yardımcısı başladığında telefonda VPN bağlantı isteğini onayla. İstek gelmezse telefonda **USBNet 4 → USB bağlantısını başlat** seçeneğine dokun.
5. [Bağlantıyı doğrula](#tr-check). 5.0 kurulumunu atlayabilirsin.

**Telefonda neden USBNet 4 yazıyor?** 4.2 güncellemesi Windows yardımcısını değiştirdi. Android istemcisinin adı USBNet 4 olarak kaldı.

<a id="tr-50"></a>
## 2B. USBNet 5.0 Universal Beta 1 kurulumu

1. [USBNet-5.0-Universal.exe][exe5] dosyasını çalıştır. Kurulum dilini, masaüstü kısayolunu ve otomatik başlatma tercihini seç.
2. Kurulum bitince **USBNet 5 Universal** panelini aç. 4.2 çalışıyorsa [sürüm değiştirme](#tr-switch) adımlarını uygula.
3. **Telefonlar** listesinden modelini ve cihaz kimliğinin son beş karakterini kontrol et. Telefon görünmüyorsa **Yenile** düğmesine bas.
4. **Eşleştir** düğmesine basıp seçilen telefona yüklemeyi onayla. Telefon ekranındaki uygulama yükleme ve VPN izinlerini kabul et. Android 13 ve sonrasında bildirim izni isteğe bağlıdır.
5. Panelde **USB tüneli bağlı** mesajını bekle. Otomatik başlatma engellenirse telefonda **USBNet 5 → USB bağlantısını başlat** seçeneğini kullan. [İnternet erişimini kontrol et](#tr-check).

<a id="tr-check"></a>
## 3. Bağlantıyı doğrula

1. Telefonda **Otomatik uyumluluk** açık, **Google uygulamalarına özel** kapalı olsun. Kapsamı değiştirmek için önce bağlantıyı durdur.
2. USB üzerinden interneti tek başına sınamak için telefonda Wi-Fi ve mobil veriyi geçici olarak kapat. Bilgisayardaki internet bağlantısı açık kalsın.
3. Birkaç saniye sonra telefonda **Bağlantıyı test et** düğmesine dokun. Ardından tarayıcıda yeni bir sayfa aç. Google Play’de tek bir uygulamayı güncelle veya YouTube Music’te daha önce indirmediğin bir şarkıyı oynat.

| Gördüğün sonuç | Ne anlama gelir? |
|---|---|
| **USB tüneli bağlı** veya **Telefon tünele bağlandı** | Telefon, bilgisayardaki aktarım programına ulaştı. İnternet erişimini ayrıca kontrol et. |
| **VPN / CONNECTED** | Eski Android ağ sorgusu etkin bağlantıyı görüyor. |
| **Sınırsız ağ mı? Hayır** | Android bağlantıyı kotalı sınıflandırıyor. Uygulamalar çalışıyorsa ayar değiştirmen gerekmez. |
| **HTTP 200** veya **HTTP 302** | Sunucu yanıt verdi. 302 yönlendirmedir. Bu test indirme veya oynatmanın tamamlanacağını garanti etmez. |

<a id="tr-use"></a>
## Günlük kullanım

Windows oturumu açıkken yardımcı program çalışıyorsa eşleşen telefonu takman yeterli. Kabloyu çıkarıp taktığında yeniden bağlantı için birkaç saniye bekle. Normal kullanımda kurucuyu tekrar çalıştırmana veya PowerShell’i açık tutmana gerek yok.

| İşlem | 4.2 Kararlı | 5.0 Beta 1 |
|---|---|---|
| Yeniden bağlan | Saat yanındaki simgeye çift tıkla veya **USBNet 4** kısayolunu aç | Telefonu seçip **Bağlan** veya **Tekrar bağlan** düğmesine bas |
| Bağlantıyı durdur | Saat yanındaki simgeye sağ tıkla ve **Bağlantıyı kes ve çık** seçeneğini kullan | **Duraklat** otomatik geçişi durdurur. **Bağlantıyı kes ve çık** paneli de kapatır |
| Programı tekrar aç | Masaüstü kısayolu veya `%USERPROFILE%\USBNet\V4\Baslat.cmd` | Başlat menüsünden **USBNet 5 Universal** |
| Hız ve veri miktarı | Telefonda **USBNet 4** | Telefonda **USBNet 5** |

**5.0’da telefon değiştirme** — İkinci telefonu bağla, listeden seç ve **Eşleştir** düğmesine bas. Kayıtlı telefonlar arasında **Bağlan** ile geçiş yap. Birden fazla kayıtlı telefon bağlıysa ve aktif seçim yoksa birini seç. **Unut** yalnızca bilgisayardaki eşleştirme kaydını kaldırır. Paneli **X** ile kapatınca program saat yanında çalışmaya devam eder.

<a id="tr-switch"></a>
## 4.2 ile 5.0 arasında geçiş

İki sürüm ayrı klasörlere kurulur. Aynı Android profilinde tek VPN etkin olabilir. [Android VPN belgeleri][vpn]

- **4.2’den 5.0’a geçmek için** 5.0 panelindeki **Kayıtlı telefon bağlandığında 4.2 yardımcısını kapat ve 5.0’ı kullan** kutusunu işaretle. Bu seçenek 4.2’nin başlangıç kısayolunu korur.
- **4.2’nin otomatik başlamasını kalıcı olarak kapatmak için** `Win + R` tuşlarına basıp `%USERPROFILE%\USBNet\V4\OtomatikKapat.cmd` çalıştır. Bu komut 4.2’yi durdurur ve başlangıç kısayolunu kaldırır. Masaüstü kısayolu kalır.
- **4.2’ye dönmek için** 5.0’daki geçiş kutusunu temizle, **Bağlantıyı kes ve çık** seçeneğine bas ve **USBNet 4** kısayolunu aç. İstenirse VPN iznini tekrar onayla.

<a id="tr-help"></a>
## Sorun giderme

| Belirti | İlk kontrol |
|---|---|
| Telefon yalnızca şarj oluyor | Başka bir veri kablosu ve USB portu dene. Ekran kilidini açıp MTP seç. |
| USB izni gerekiyor / `unauthorized` | Telefon ekranındaki USB hata ayıklama isteğini onayla. İstek görünmüyorsa kabloyu çıkarıp tekrar tak. |
| ADB çevrimdışı / `offline` | Telefonun kilidini aç, kabloyu yeniden tak ve 5.0 kullanıyorsan **Yenile** düğmesine bas. |
| USB sürücüsü eksik / Kod 28 | Windows Aygıt Yöneticisi’nde hatanın telefona ait olduğunu doğrula. Gerekirse [üreticinin USB sürücüsünü][oem] yükle. |
| USB bağlı ama internet yok | Önce bilgisayarda interneti kontrol et. Diğer VPN’i durdur, telefonun VPN iznini ve çalışan USBNet sürümünü kontrol et. |
| Chrome çalışıyor ama Play indirmeyi bekletiyor veya Music çevrimdışı | **Otomatik uyumluluk** açıkken ağ satırına bak. Bağlantı kurulduktan sonra ilgili uygulamayı kapatıp aç. Play Store’un indirme tercihlerini kontrol et. |
| Kabloyu takınca otomatik bağlanmıyor | Windows yardımcısının saat yanında çalıştığını doğrula. 4.2’de yalnız eşleştirilmiş telefonu bağla. 5.0’da doğru telefonu seçip **Bağlan** düğmesine bas. |

<details>
<summary>PowerShell ile bağlantı günlüğünü izle</summary>

Yalnızca kullandığın sürümün komutunu çalıştır. Dosya, yardımcı program ilk kez kayıt yazdığında oluşur.

**4.2 Kararlı**

```powershell
Get-Content "$env:USERPROFILE\USBNet\V4\Durum42.txt" -Encoding UTF8 -Tail 30 -Wait
```

**5.0 Beta 1** · Panelde **Klasörü aç** seçeneği de bulunur.

```powershell
Get-Content "$env:LOCALAPPDATA\USBNet5\USBNet5.log" -Encoding UTF8 -Tail 30 -Wait
```

`Ctrl + C` günlük izlemeyi sonlandırır. [Sorun bildirirken][issues] sürümü, telefon modelini, Android sürümünü ve hatayı tekrarlama adımlarını ekle. Seri numaralarını ve kişisel bilgileri gizle. `telefon.txt` veya `phones.tsv` dosyasını paylaşma.

</details>

<a id="tr-remove"></a>
## Gizlilik ve kaldırma

USBNet, IPv4 trafiğini USB üzerinden bilgisayara iletir. Varsayılan DNS sunucusu `8.8.8.8` adresidir. Test düğmesi Google sunucularına HTTPS istekleri gönderir. Cihaz kimlikleri ve tercihler Windows hesabında tutulur. VPN kapanınca mobil veri devreye girebilir.

- **4.2** — Önce `OtomatikKapat.cmd` çalıştır. Telefon ayarlarından **USBNet 4** uygulamasını, Windows’tan ilgili masaüstü kısayolunu ve `%USERPROFILE%\USBNet\V4` klasörünü kaldır. Başka araçlar kullanıyorsa ortak `platform-tools` klasörünü koru.
- **5.0** — Windows **Ayarlar → Uygulamalar** altında **USBNet 5.0 Universal** uygulamasını kaldır. Telefonda **USBNet 5** uygulamasını ayrıca kaldır.
- USB hata ayıklamaya artık ihtiyacın yoksa kapat. Gerekirse geliştirici seçeneklerinden önceki USB yetkilendirmelerini iptal et. Bu işlem diğer yetkilendirilmiş bilgisayarları da etkiler.

## Kaynak kodu ve lisans

Ana dal 5.0 Beta kodunu içerir. Android istemcisi [Genymobile Gnirehtet 2.5.1][upstream] tabanlıdır.

[4.2 kaynak kodu][src4] · [5.0 derleme ve test](BUILD.md) · [Kaynak bildirimleri](NOTICE) · [Apache 2.0](LICENSE)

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
