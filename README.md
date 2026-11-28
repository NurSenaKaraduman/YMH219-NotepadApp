# Not Defteri (YMH219-NotepadApp)

Notları bilgisayarda kalıcı olarak saklayan, Windows Forms ile yazılmış bir not defteri uygulaması. Notlar JSON dosyasına serileştirilerek kaydedilir; uygulamayı kapatıp açsam da notlarım korunur.

## Öğrenci

**Nursena Karaduman — 250541046**

Nesne Tabanlı Programlama (YMH219) · Ek Uygulama Ödevi

## Projenin amacı

Bu ödevde dosya işlemlerini (`System.IO`) ve serileştirmeyi (`System.Text.Json`) uygulamalı olarak kullanmayı amaçladım. Notlar bir `Not` sınıfı ve `List<Not>` koleksiyonuyla tutuluyor; uygulama açılırken JSON dosyasından otomatik geri yükleniyor.

## Kullanılan teknolojiler

- C# / .NET 10, Windows Forms
- `System.IO` (File, Path, Directory) ile dosya okuma/yazma
- `System.Text.Json` ile serileştirme / geri yükleme
- Harici NuGet paketi kullanılmadı

## Kurulum ve çalıştırma

1. Windows 10/11 x64, .NET 10 SDK ve Visual Studio (".NET masaüstü geliştirme" iş yükü) gerekir.
2. Depoyu klonla:

   ```powershell
   git clone https://github.com/NurSenaKaraduman/YMH219-NotepadApp.git
   ```

3. `NotepadApp.slnx` dosyasını Visual Studio'da aç ve F5 ile çalıştır.
4. Alternatif: `Calistir.cmd` dosyasına çift tıkla ya da proje klasöründeki terminalde şu komutu çalıştır:

   ```powershell
   dotnet run --project src/NotepadApp/NotepadApp.csproj
   ```

## Uygulamanın temel özellikleri

- **Not ekleme, listeleme, düzenleme, silme.** Her not bir başlık ve içerikten oluşur. Silmeden önce onay sorulur.
- **Kalıcı saklama.** Tüm notlar `%AppData%\YMH219-NotepadApp\notlar.json` dosyasına JSON olarak yazılır ve uygulama açılınca otomatik yüklenir.
- **TXT dışa aktarma.** Seçili not, başlık ve tarihleriyle birlikte düz metin (.txt) olarak kaydedilir.
- **Tarih bilgisi.** Her notun oluşturma ve son düzenleme tarihi tutulur; düzenleyince son düzenleme tarihi güncellenir.
- **Hata yönetimi.** Not dosyası yoksa boş defterle açılır; dosya bozuksa uygulama kapanmaz, bozuk dosya `.bozuk-tarih` adıyla yedeklenir ve kullanıcıya mesaj gösterilir; dosya okunamıyor ya da yazılamıyorsa hata durum çubuğunda görünür.
- **Seçmeli özellikler:** başlık/içeriğe göre arama, otomatik kaydetme, JSON yedeği kaydetme ve yedekten yükleme.

Otomatik kaydetme zamanlayıcıyla değil, olaylarla çalışır: notlar arasında geçerken, yeni not eklerken, not silerken, arama yaparken ve pencereyi kapatırken değişiklikler dosyaya yazılır. Kaydet düğmesi (Ctrl+S) ile de elle kaydedilebilir.

## Sınıf yapısı (`src/NotepadApp/`)

| Dosya | Görevi |
|---|---|
| `Not.cs` | Not sınıfı: Id, başlık, içerik, oluşturma ve düzenleme tarihi; arama eşleşmesi |
| `NotDeposu.cs` | `List<Not>`'u JSON'a yazar/okur, TXT dışa aktarır, dosya hatalarını yönetir |
| `MainForm.cs` | Arayüz, liste/düzenleyici mantığı, menü ve düğme işlemleri |
| `Program.cs` | Uygulamanın giriş noktası |

Örnek JSON çıktısı:

```json
[
  {
    "Id": "0b0c4e0c-6a8c-4d57-9d5c-1b6a7f0e9a11",
    "Baslik": "Alışveriş listesi",
    "Icerik": "Süt, ekmek",
    "OlusturmaTarihi": "2026-11-29T10:15:00",
    "DuzenlemeTarihi": "2026-11-29T10:20:00"
  }
]
```

## Ekran görüntüleri

### 1. Not listesi ve yeni not oluşturma

Not listesi, başlık ve içerik alanları ile yeni not oluşturma ekranı.

![Not listesi ve yeni not oluşturma](docs/screenshots/01-not-listesi.png)

### 2. TXT dışa aktarma

Seçili notun düz metin dosyası olarak kaydedilmesi için açılan dosya kaydetme penceresi.

![TXT dışa aktarma](docs/screenshots/02-txt-disa-aktarma.png)

### 3. Not içeriği ve tarih bilgileri

Listeden seçilen notun başlığı, içeriği, oluşturma ve son düzenleme tarihlerinin gösterilmesi.

![Not içeriği ve tarih bilgileri](docs/screenshots/03-not-icerigi.png)

### 4. Bozuk JSON dosyasının yedeği

Bozuk dosyanın `.bozuk-tarih` adıyla saklandığını ve `notlar.json` dosyasının bulunduğunu gösteren klasör görünümü.

![Bozuk JSON dosyasının yedeği](docs/screenshots/04-bozuk-dosya-yedegi.png)

## Bilinen sınırlamalar ve geliştirme notları

- Tek kullanıcılı ve tek dosyalıdır; aynı anda iki pencere açılırsa son kaydeden kazanır.
- Notlar şifrelenmez, düz JSON olarak saklanır.
- Silinen notlar geri alınamaz.
- Her kayıtta tüm not listesi yeniden yazılır; çok büyük sayıda notta yavaşlayabilir.
- Kategori/etiket ve zengin metin biçimlendirme eklenmedi; ileride eklenebilir.
- Elle test adımlarım [docs/TEST_PLANI.md](docs/TEST_PLANI.md) dosyasında. İşaretli maddeleri uygulamada denedim, işaretsiz olanlar henüz denenmedi.

## Geliştirme süreci ve yapay zeka kullanımı

Bu projenin kodunu ve dosya yapısını yapay zeka asistanı Claude (Anthropic) ile birlikte hazırladım. Kodun nasıl çalıştığını (sınıf yapısı, JSON serileştirme, hata yönetimi) öğrenmek ve gerekirse açıklayabilmek için kullandım. Uygulamayı derleyip çalıştırarak ve test planındaki adımlarla kendim denedim; denerken bulduğum sorunlar commit geçmişinde görülebilir.