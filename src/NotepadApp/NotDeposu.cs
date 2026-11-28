using System.Text;
using System.Text.Json;

namespace NotepadApp;

// Notları (List<Not>) JSON dosyasına yazar ve okur. Dosya sorunlarında uygulama kapanmaz;
// arayüzün göstereceği bir mesaj döndürülür.
public sealed class NotDeposu
{
    private static readonly JsonSerializerOptions JsonSecenekleri = new() { WriteIndented = true };

    // Dosya okunamadıysa mevcut dosyanın boş listeyle ezilmesini engeller.
    private bool yazmaEngelli;

    public string DosyaYolu { get; }
    public List<Not> Notlar { get; private set; } = new();
    public bool SonIslemHatali { get; private set; }

    public NotDeposu(string? dosyaYolu = null)
    {
        DosyaYolu = dosyaYolu ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-NotepadApp", "notlar.json");
    }

    // Uygulama açılırken çağrılır. Kullanıcıya gösterilecek mesajı döndürür.
    public string Yukle()
    {
        SonIslemHatali = false;
        yazmaEngelli = false;
        try
        {
            if (!File.Exists(DosyaYolu))
            {
                Notlar = new List<Not>();
                return "Henüz kayıtlı not yok. \"Yeni Not\" ile ilk notunu ekleyebilirsin.";
            }
            Notlar = Oku(DosyaYolu);
            return $"{Notlar.Count} not yüklendi.";
        }
        catch (JsonException)
        {
            // Bozuk dosya: silmeden yedekle, boş defterle devam et.
            SonIslemHatali = true;
            Notlar = new List<Not>();
            string yedek = DosyaYolu + ".bozuk-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            try
            {
                File.Move(DosyaYolu, yedek);
                return "Not dosyası bozuk olduğu için okunamadı. Dosya yedeklendi (" + Path.GetFileName(yedek) + ") ve boş bir defterle başlandı.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                yazmaEngelli = true;
                return "Not dosyası bozuk ve yedeklenemedi; mevcut dosyanın üzerine yazılmayacak.";
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SonIslemHatali = true;
            yazmaEngelli = true;
            Notlar = new List<Not>();
            return "Not dosyası okunamadı: " + ex.Message;
        }
    }

    public void Kaydet()
    {
        if (yazmaEngelli)
            throw new IOException("Not dosyası okunamadığı için mevcut dosyanın üzerine yazılmadı.");
        Yaz(DosyaYolu, Notlar);
    }

    // Seçilen JSON dosyasındaki notları ekler; aynı Id'li notlar atlanır. Eklenen sayısını döndürür.
    public int IceAktar(string yol)
    {
        var okunan = Oku(yol);
        var mevcut = Notlar.Select(n => n.Id).ToHashSet();
        int eklenen = 0;
        foreach (var not in okunan)
        {
            if (mevcut.Contains(not.Id)) continue;
            if (string.IsNullOrWhiteSpace(not.Baslik)) not.Baslik = "Başlıksız not";
            Notlar.Add(not);
            mevcut.Add(not.Id);
            eklenen++;
        }
        return eklenen;
    }

    // JSON'a serileştirir. Önce geçici dosyaya yazılır; yazma yarıda kalsa bile eski dosya bozulmaz.
    public static void Yaz(string yol, List<Not> notlar)
    {
        string? klasor = Path.GetDirectoryName(yol);
        if (!string.IsNullOrEmpty(klasor)) Directory.CreateDirectory(klasor);
        string gecici = yol + ".tmp";
        File.WriteAllText(gecici, JsonSerializer.Serialize(notlar, JsonSecenekleri), new UTF8Encoding(false));
        File.Move(gecici, yol, overwrite: true);
    }

    // JSON'u okuyup Not listesine dönüştürür (deserialize). Bozuksa JsonException, yoksa IOException fırlatır.
    public static List<Not> Oku(string yol)
    {
        string json = File.ReadAllText(yol, Encoding.UTF8);
        var liste = JsonSerializer.Deserialize<List<Not>>(json) ?? new List<Not>();
        liste.RemoveAll(n => n is null);
        foreach (var not in liste)
        {
            not.Baslik ??= "";
            not.Icerik ??= "";
            if (not.Id == Guid.Empty) not.Id = Guid.NewGuid();
        }
        return liste;
    }

    // Tek bir notu düz metin (.txt) olarak dışa aktarır.
    public static void TxtOlarakKaydet(Not not, string yol)
    {
        var sb = new StringBuilder();
        sb.AppendLine(not.Baslik);
        sb.AppendLine(new string('-', Math.Max(3, not.Baslik.Length)));
        sb.AppendLine("Oluşturma    : " + not.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"));
        sb.AppendLine("Son düzenleme: " + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm"));
        sb.AppendLine();
        sb.Append(not.Icerik);
        File.WriteAllText(yol, sb.ToString(), new UTF8Encoding(true));
    }

    // Başlıktan geçerli bir dosya adı üretir.
    public static string DosyaAdiYap(string baslik)
    {
        var gecersiz = Path.GetInvalidFileNameChars();
        string temiz = new string(baslik.Where(c => !gecersiz.Contains(c)).ToArray()).Trim();
        return temiz.Length == 0 ? "not" : temiz;
    }
}
