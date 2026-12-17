<h1 align="center"><img src="docs/images/capa.png" alt="Joule" width="100%"></h1>

<p align="center"><strong>Kablosuz farenizin, kulaklığınızın, oyun kumandanızın ve klavyenizin pil seviyesi Windows sistem tepsisinde.</strong></p>

<p align="center">
  <a href="https://github.com/DillanCidral/Joule/releases/latest"><img src="https://img.shields.io/github/v/release/DillanCidral/Joule?color=FFC21F&labelColor=1D1B18" alt="Son sürüm"></a>
  <a href="https://github.com/DillanCidral/Joule/releases"><img src="https://img.shields.io/github/downloads/DillanCidral/Joule/total?color=FFC21F&labelColor=1D1B18" alt="İndirme sayısı"></a>
  <img src="https://img.shields.io/badge/Windows-11-FFC21F?labelColor=1D1B18" alt="Windows 11">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-AGPL--3.0-FFC21F?labelColor=1D1B18" alt="AGPL-3.0 lisansı"></a>
</p>

<p align="center"><a href="README.md">English</a> · <a href="README.pt-BR.md">Português</a> · <a href="README.fr.md">Français</a> · <a href="README.ru.md">Русский</a> · <a href="README.zh-TW.md">繁體中文</a> · <a href="README.es-MX.md">Español</a> · <strong>Türkçe</strong></p>

> [!WARNING]
> **Antivirus warnings.** Since November 20, 2026, Windows Defender
> (`Trojan:Win32/Yomal!rfn`) and other antivirus programs flag Joule's
> installer and quarantine it. What they flag is the small launcher that the
> installer tool, [Velopack](https://github.com/velopack/velopack), places next
> to the app; Defender does not flag the Joule app itself. The app rebuilt from
> this code matches the released binary, and Joule is not digitally signed yet,
> which makes alarms like this more likely. Everything points to a false alarm,
> and it has been reported to Microsoft for review. If your antivirus caught
> Joule, you can leave it in quarantine and wait: this notice will change when
> Microsoft replies.
>
> Code signing policy: [CODE-SIGNING.md](CODE-SIGNING.md).

<p align="center">
  <a href="https://github.com/DillanCidral/Joule/releases/latest/download/JouleApp-win-Setup.exe"><img src="https://img.shields.io/badge/Windows_i%C3%A7in_indir-FFC21F?style=for-the-badge" alt="Windows için indir" height="40"></a>
</p>

<p align="center"><img src="docs/images/joule.png" alt="Koyu temada Joule paneli ve kenar widget’ı" width="85%"></p>

Joule, Windows 11’in sistem tepsisinde çalışan küçük bir pil izleme uygulamasıdır.
Kablosuz çevre birimlerinizin kalan pil seviyesini gösterir. Ücretsizdir, açık kaynaklıdır
ve beta aşamasındadır.

## Neler yapabilirsiniz?

- **Paneli açın.** Sistem tepsisi simgesine tıklayarak bağlı cihazları pil seviyesi en düşük olandan başlayarak görün.
- **Kenar widget’ını kullanın.** Pil göstergeleri ekranın kenarında durur. Widget otomatik gizlenebilir ve tam ekran uygulamaların önünden çekilir.
- **Simgenin üzerine gelin.** Düşük pil durumunu simgeden anlayabilir, her cihazın pil seviyesini araç ipucunda görebilirsiniz.
- **Bağlantı bildirimleri alın.** Cihaz açıldığında pil seviyesi widget’ta veya Windows bildiriminde gösterilir. İsterseniz ses de çalar.
- **Düşük pil eşiğini seçin.** Bir cihaz seçtiğiniz eşiğin altına düştüğünde uyarı alın.
- **Dili seçin.** Joule varsayılan olarak Windows’un dilini kullanır. Ayarlar’dan Türkçe, İngilizce, Portekizce, Fransızca, Rusça veya Geleneksel Çince seçebilirsiniz.
- **Tam şarjı görün.** Şarj durumunu bildiren cihazlar %100’e ulaştığında widget ve sistem tepsisindeki göstergeler yeşile döner.
- **Güncelleme özetini okuyun.** Yeniliklere, izlenen cihaz sayısına ve düşük pil uyarısı sayısına bakın. Bu sayaçlar bilgisayarınızda tutulur.

## İndirme ve kurulum

`JouleApp-win-Setup.exe` dosyasını yukarıdaki düğmeden veya
[sürümler sayfasından](https://github.com/DillanCidral/Joule/releases) indirin.

- Kurulum yönetici izni gerektirmez ve yalnızca hesabınız için yapılır. Joule’u Windows’un **Yüklü uygulamalar** sayfasından kaldırabilirsiniz.
- Kurulum dosyası dijital imzalı olmadığı için Windows SmartScreen uyarı gösterebilir.
- Joule, GitHub Releases üzerinden güncellenir ve yeni bir sürüm hazır olduğunda sistem tepsisinde haber verir.

## Desteklenen cihazlar

| Cihaz | Bağlantı | Durum |
|---|---|---|
| Attack Shark R1 | USB alıcısı | ✅ Test edildi |
| Rapoo MT760 Mini | USB alıcısı | ✅ Test edildi |
| ATK 1K DONGLE-PAW | USB alıcısı | ✅ Test edildi |
| ATK Mercury I / M1, `0005` alıcı ve `0007` kulaklık | USB alıcısı | ✅ Test edildi |
| Razer BlackShark V3 | USB alıcısı | ✅ Test edildi |
| Zaopin ZPW MAX (8K) | USB alıcısı | ✅ Test edildi |
| AJAZZ 2.4G 8K alıcısı | USB alıcısı | ✅ Test edildi |
| AULA F75 | Kablo | ✅ Test edildi |
| DualSense | Kablo | ✅ Test edildi |
| DualSense (Bluetooth), DualShock 4 | Kablo veya Bluetooth (Steam ya da benzer bir uygulama açıkken) | 🧪 Henüz test edilmedi |
| Xbox oyun kumandaları | Adaptör ve kablo | ✅ Test edildi |
| 8BitDo Ultimate 2C | Kablo | ✅ Test edildi |
| Windows’un **Ayarlar > Bluetooth** bölümünde pil seviyesini gösterdiği cihazlar | Bluetooth | ✅ Test edildi |
| LIGHTSPEED (PRO X 2 ve diğerleri) ve Unifying (MX Master 2S) ile Logitech fareler, SteelSeries Arctis 1 ve Arctis 7, VXE R1 Pro Max, VGN IO Aurora, AULA AU75, Razer Basilisk V3 Pro 35K, SteelSeries Arctis Nova 7 Gen 2, Lamzu Maya X, Dark Project Novus, HyperX Cloud Alpha 2 Wireless, AULA F75 (alıcı), Pulsar TenZ, SteelSeries Arctis Nova 3P/3X, Logitech G733 | USB alıcısı | ✅ Kullanıcılar doğruladı |
| Logitech, Razer, SteelSeries, HyperX ve Corsair fareleri, klavyeleri ve kulaklıkları | USB alıcısı | 🧪 Henüz test edilmedi |
| Yaklaşık 20 marka daha. ATK, VXE, VGN, Pulsar, Dareu, AJAZZ, Lamzu, WLmouse, G-Wolves, Hitscan, K-Snake, Bytech, Motospeed, Keychron, Incott ve diğer Attack Shark modelleri | USB alıcısı | 🧪 Henüz test edilmedi |

🧪 işaretli destek açık protokol belgelerine dayanır ve gerçek donanım üzerinde
henüz doğrulanmamıştır. **Kullanıcılar doğruladı** ifadesi, bir kullanıcının cihazı
kendi bilgisayarında test ederek bir kayıt paylaştığı anlamına gelir.
[Tam cihaz listesi](docs/supported-devices.md)

## Cihazım listede yok

Önce [mevcut cihaz taleplerine](https://github.com/DillanCidral/Joule/issues?q=is%3Aissue%20is%3Aopen%20label%3Atracking)
bakın. Cihazınız için açık bir talep varsa yeni kayıt açmak yerine 👍 ile
destekleyebilirsiniz. Joule, bildirim sırasında benzer talepleri de gösterir.

Joule’da **Ayarlar > Gelişmiş > Cihaz bildir** bölümünü açın. Cihazı
kullanırken Joule 30 saniye boyunca gelen veriyi dinler ve bulduğu cihazları
gösterir. Seri numarası, Bluetooth adresi, bilgisayar adı ve kullanıcı adı
çıkarılır. Sonuç bir `.txt` dosyası olarak kaydedilir. Dosyayı inceledikten
sonra [GitHub bildirimi](https://github.com/DillanCidral/Joule/issues/new/choose)
veya [e-posta](#iletişim) yoluyla gönderebilirsiniz. Dosya ancak siz
gönderdiğinizde bilgisayarınızdan çıkar.

Cihaz desteği eklemek için [geliştirici kılavuzuna](docs/adding-a-device.md) bakın.

<details>
<summary><strong>Joule pil seviyesini nasıl okur?</strong></summary>

- Uygulama açıldığında, Windows’ta oturum açıldığında, **Yenile** düğmesine tıklandığında ve bir cihaz takıldığında veya açıldığında okuma yapar. Bağlantı olayında yalnızca ilgili cihazı, en sık 10 saniyede bir okur. Panel açıldığında son okuma bir saatten eskiyse yeniden okur. Sürekli sorgulama yapmaz.
- Çoğu cihaz için alıcıdan veya kablodan gelen veriyi dinler. Bluetooth cihazlarında Windows’un kaydettiği değeri okur.
- Logitech, Razer, SteelSeries, HyperX, Corsair ve bazı diğer markalarda pil bilgisini alıcıya sorar. Bunun için önce markaya izin vermeniz gerekir. Her okumada Solaar, OpenRazer ve HeadsetControl gibi açık kaynaklı projelerin kullandığı pil sorgusunu bir kez gönderir. Joule cihazın ayarlarını değiştiren komutlar göndermez. **Yalnızca dinle** seçeneği tüm sorguları kapatır.
- Pil bilgisi alınamadığında **veri yok** gösterilir. %0 boş pili belirtir.
- Joule ağ bağlantısını yalnızca GitHub üzerindeki sürüm güncellemelerini denetlemek için kullanır.

[Ayrıntılı güvenlik ve gizlilik bilgileri](SECURITY.md)

</details>

<details>
<summary><strong>Kaynak koddan derleme</strong></summary>

Windows ve [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) gerekir.

```bash
dotnet build src/BatteryTray -c Debug
```

```bash
dotnet run --project src/BatteryTray -- --demo
```

`--demo` seçeneği donanıma erişmeden örnek cihazları gösterir.
[Katkı kılavuzu](CONTRIBUTING.md) ve [uygulama mimarisi](docs/architecture.md)

</details>

## Teşekkürler

0.2.3 sürümüne [@DiogoLss](https://github.com/DiogoLss), [@BatuhanUyurca](https://github.com/BatuhanUyurca),
[@Ali-Fani](https://github.com/Ali-Fani), [@mochi0820](https://github.com/mochi0820),
[@TukaLeHibou](https://github.com/TukaLeHibou) ve [@wrldwideme](https://github.com/wrldwideme)
kod ve çeviri katkısında bulundu. Saat biçimi Yim’in fikriydi.

0.2.1 sürümüne [@Ali-Fani](https://github.com/Ali-Fani), [@wrldwideme](https://github.com/wrldwideme)
ve [@TukaLeHibou](https://github.com/TukaLeHibou) katkıda bulundu. Tam dolu
cihazların yeşil görünmesi Daniel Palma’nın fikriydi. Cihaz kaydı paylaşan
herkese teşekkürler.

## Joule’u destekleyin

Joule ücretsiz ve açık kaynaklıdır. Projeye katkıda bulunmak isterseniz
[Joule’u destekleyebilirsiniz](https://buy.stripe.com/bJeeVe5yq5Pub7bfz8bZe00).

## İletişim

- E-posta `dillan.apps@gmail.com`
- Instagram [@dillan.apps](https://www.instagram.com/dillan.apps/)
- YouTube [@dillanapps](https://www.youtube.com/@dillanapps)

## Lisans

Joule [AGPL-3.0](LICENSE) lisansıyla yayımlanır. Üçüncü taraf lisansları ve
yararlanılan açık protokol belgeleri [bildirimler dosyasında](THIRD-PARTY-NOTICES.md)
listelenir.

Joule’un Logitech, Razer, SteelSeries, HyperX, Corsair, Sony, Microsoft, Nintendo, 8BitDo
veya burada adı geçen diğer markalarla resmî bir bağlantısı yoktur. Marka
adları ve ticari markalar sahiplerine aittir.
