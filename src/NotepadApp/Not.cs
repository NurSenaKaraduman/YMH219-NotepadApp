namespace NotepadApp;

// Tek bir notu temsil eder. JSON'a bu sınıfın genel özellikleri yazılır.
public sealed class Not
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Baslik { get; set; } = "";
    public string Icerik { get; set; } = "";
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

    // Başlık veya içerik değişince düzenleme tarihi de güncellenir.
    public void Guncelle(string baslik, string icerik)
    {
        Baslik = baslik;
        Icerik = icerik;
        DuzenlemeTarihi = DateTime.Now;
    }

    // Arama kutusu için: boş arama her notla eşleşir.
    public bool Eslesiyor(string aranan) =>
        aranan.Length == 0
        || Baslik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
        || Icerik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase);

    // Liste kutusunda görünen yazı.
    public override string ToString() =>
        (string.IsNullOrWhiteSpace(Baslik) ? "(başlıksız not)" : Baslik) + "  ·  " + DuzenlemeTarihi.ToString("dd.MM HH:mm");
}
