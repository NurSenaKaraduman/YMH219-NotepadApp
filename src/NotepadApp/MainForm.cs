using System.Text.Json;

namespace NotepadApp;

public sealed class MainForm : Form
{
    private static readonly Color Navy = Color.FromArgb(24, 39, 69);
    private static readonly Color HataRengi = Color.FromArgb(175, 32, 53);

    private readonly NotDeposu depo = new();
    private readonly SplitContainer bolme = new() { Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel1 };
    private readonly TextBox ara = new() { Dock = DockStyle.Fill, PlaceholderText = "Ara: başlık veya içerik" };
    private readonly ListBox liste = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly TextBox baslik = new() { Dock = DockStyle.Fill };
    private readonly TextBox icerik = new()
    {
        Dock = DockStyle.Fill, Multiline = true, AcceptsReturn = true,
        ScrollBars = ScrollBars.Vertical, Font = new Font("Segoe UI", 11)
    };
    private readonly Label tarihler = new() { AutoSize = true, Margin = new Padding(0, 8, 0, 0) };
    private readonly ToolStripStatusLabel durum = new() { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
    private readonly ToolStripStatusLabel sayac = new();
    private Button kaydetDugme = null!, silDugme = null!, disaAktarDugme = null!;

    private Not? secili;        // düzenleyicide açık olan not
    private bool doldurulyor;   // kod arayüzü doldururken olayların tetiklenmemesi için
    private bool degisti;       // düzenleyicide kaydedilmemiş değişiklik var mı

    public MainForm()
    {
        Text = "Not Defteri | YMH219";
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(246, 247, 251);
        ForeColor = Navy;
        ClientSize = new Size(1000, 640);
        MinimumSize = new Size(820, 520);
        StartPosition = FormStartPosition.CenterScreen;

        KurArayuz();

        liste.SelectedIndexChanged += (_, _) => ListeSecimDegisti();
        ara.TextChanged += (_, _) => AramaDegisti();
        baslik.TextChanged += (_, _) => { if (!doldurulyor && secili != null) degisti = true; };
        icerik.TextChanged += (_, _) => { if (!doldurulyor && secili != null) degisti = true; };
        Load += (_, _) => Baslat();
        FormClosing += (_, e) =>
        {
            DegisikligiUygula();
            if (!KaydetGuvenli()
                && MessageBox.Show(this, "Notlar kaydedilemedi. Yine de kapatılsın mı?", "Kapat",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                e.Cancel = true;
        };
    }

    // ---------- Arayüz ----------

    private void KurArayuz()
    {
        var baslikPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, BackColor = Navy,
            FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(20, 8, 0, 12)
        };
        baslikPanel.Controls.Add(new Label
        {
            Text = "Not Defteri", AutoSize = true, ForeColor = Color.White,
            Font = new Font("Segoe UI", 20, FontStyle.Bold)
        });
        baslikPanel.Controls.Add(new Label
        {
            Text = "Notların bu bilgisayarda JSON dosyası olarak saklanır • Kapatıp açsan da korunur",
            AutoSize = true, ForeColor = Color.FromArgb(212, 222, 242)
        });

        // Sol: arama + not listesi
        var sol = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(14, 12, 8, 12) };
        sol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sol.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sol.Controls.Add(new Label { Text = "NOTLARIM", AutoSize = true, Margin = new Padding(0, 0, 0, 6) }, 0, 0);
        ara.Margin = new Padding(0, 0, 0, 8);
        sol.Controls.Add(ara, 0, 1);
        sol.Controls.Add(liste, 0, 2);
        bolme.Panel1.Controls.Add(sol);

        // Sağ: başlık, içerik, tarihler, düğmeler
        var sag = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Padding = new Padding(8, 12, 14, 12) };
        sag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sag.Controls.Add(new Label { Text = "BAŞLIK", AutoSize = true, Margin = new Padding(0, 0, 0, 6) }, 0, 0);
        baslik.Margin = new Padding(0, 0, 0, 12);
        sag.Controls.Add(baslik, 0, 1);
        sag.Controls.Add(new Label { Text = "İÇERİK", AutoSize = true, Margin = new Padding(0, 0, 0, 6) }, 0, 2);
        sag.Controls.Add(icerik, 0, 3);
        sag.Controls.Add(tarihler, 0, 4);

        var dugmeler = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, Margin = new Padding(0, 12, 0, 0) };
        dugmeler.Controls.Add(Dugme("Yeni Not", YeniNot));
        kaydetDugme = Dugme("Kaydet", NotuKaydet);
        disaAktarDugme = Dugme("TXT Dışa Aktar", TxtDisaAktar);
        silDugme = Dugme("Sil", NotuSil);
        dugmeler.Controls.Add(kaydetDugme);
        dugmeler.Controls.Add(disaAktarDugme);
        dugmeler.Controls.Add(silDugme);
        sag.Controls.Add(dugmeler, 0, 5);
        bolme.Panel2.Controls.Add(sag);

        var durumCubugu = new StatusStrip();
        durumCubugu.Items.Add(durum);
        durumCubugu.Items.Add(sayac);

        var menu = new MenuStrip();
        var dosya = new ToolStripMenuItem("Dosya");
        dosya.DropDownItems.Add(new ToolStripMenuItem("Yeni Not", null, (_, _) => YeniNot()) { ShortcutKeys = Keys.Control | Keys.N });
        dosya.DropDownItems.Add(new ToolStripMenuItem("Kaydet", null, (_, _) => NotuKaydet()) { ShortcutKeys = Keys.Control | Keys.S });
        dosya.DropDownItems.Add(new ToolStripMenuItem("TXT Olarak Dışa Aktar...", null, (_, _) => TxtDisaAktar()) { ShortcutKeys = Keys.Control | Keys.E });
        dosya.DropDownItems.Add(new ToolStripSeparator());
        dosya.DropDownItems.Add(new ToolStripMenuItem("JSON Yedeği Kaydet...", null, (_, _) => YedekKaydet()));
        dosya.DropDownItems.Add(new ToolStripMenuItem("JSON Yedeğinden Yükle...", null, (_, _) => YedektenYukle()));
        dosya.DropDownItems.Add(new ToolStripSeparator());
        dosya.DropDownItems.Add(new ToolStripMenuItem("Çıkış", null, (_, _) => Close()));
        menu.Items.Add(dosya);
        MainMenuStrip = menu;

        // Dock sırası: önce Fill, en son menü eklenir (menü en üstte yerleşir).
        Controls.Add(bolme);
        Controls.Add(durumCubugu);
        Controls.Add(baslikPanel);
        Controls.Add(menu);
    }

    private static Button Dugme(string metin, Action tikla)
    {
        var d = new Button
        {
            Text = metin, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(10, 4, 10, 4), Margin = new Padding(0, 0, 10, 0),
            BackColor = Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false
        };
        d.FlatAppearance.BorderSize = 0;
        d.EnabledChanged += (_, _) => d.BackColor = d.Enabled ? Navy : Color.FromArgb(218, 224, 235);
        d.Click += (_, _) => tikla();
        return d;
    }

    private void Bildir(string mesaj, bool hata = false)
    {
        durum.Text = mesaj;
        durum.ForeColor = hata ? HataRengi : Navy;
    }

    // ---------- Açılış ----------

    private void Baslat()
    {
        bolme.Panel1MinSize = 240;
        bolme.Panel2MinSize = 380;
        bolme.SplitterDistance = 370;

        string mesaj = depo.Yukle();   // dosya yoksa/bozuksa mesaj döner, uygulama kapanmaz
        ListeyiYenile(null);
        if (liste.Items.Count > 0) liste.SelectedIndex = 0;
        else EditoruDoldur();
        Bildir(mesaj, depo.SonIslemHatali); if (depo.SonIslemHatali) MessageBox.Show(this, mesaj, "Not dosyası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    // ---------- Liste ve düzenleyici ----------

    private void ListeyiYenile(Guid? seciliId)
    {
        doldurulyor = true;
        try
        {
            string aranan = ara.Text.Trim();
            var gorunen = depo.Notlar
                .Where(n => n.Eslesiyor(aranan))
                .OrderByDescending(n => n.DuzenlemeTarihi)
                .ToList();
            liste.BeginUpdate();
            liste.Items.Clear();
            foreach (var not in gorunen) liste.Items.Add(not);
            liste.EndUpdate();
            liste.SelectedIndex = seciliId is Guid id ? gorunen.FindIndex(n => n.Id == id) : -1;
            sayac.Text = aranan.Length == 0
                ? $"{depo.Notlar.Count} not"
                : $"{gorunen.Count} / {depo.Notlar.Count} not gösteriliyor";
        }
        finally { doldurulyor = false; }
    }

    private void ListeSecimDegisti()
    {
        if (doldurulyor) return;
        var yeni = liste.SelectedItem as Not;
        DegisikligiUygula();            // önceki notun değişikliği varsa kaydedilir
        secili = yeni;
        ListeyiYenile(yeni?.Id);        // başlık değişmiş olabilir, listeyi tazele
        EditoruDoldur();
    }

    private void AramaDegisti()
    {
        if (doldurulyor) return;
        DegisikligiUygula();
        ListeyiYenile(secili?.Id);
        if (liste.SelectedIndex < 0 && secili != null)
        {
            secili = null;
            EditoruDoldur();
        }
    }

    private void EditoruDoldur()
    {
        doldurulyor = true;
        baslik.Text = secili?.Baslik ?? "";
        icerik.Text = secili?.Icerik ?? "";
        baslik.Enabled = icerik.Enabled = secili != null;
        degisti = false;
        doldurulyor = false;
        TarihEtiketiniGuncelle();
        kaydetDugme.Enabled = disaAktarDugme.Enabled = silDugme.Enabled = secili != null;
    }

    private void TarihEtiketiniGuncelle() =>
        tarihler.Text = secili == null
            ? "Bir not seç ya da \"Yeni Not\" ile ekle."
            : $"Oluşturma: {secili.OlusturmaTarihi:dd.MM.yyyy HH:mm}     Son düzenleme: {secili.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";

    // Düzenleyicideki değişikliği nota yazar ve dosyaya kaydeder. Değişiklik varsa true döner.
    private bool DegisikligiUygula()
    {
        if (secili == null || !degisti) return false;
        string yeniBaslik = baslik.Text.Trim();
        if (yeniBaslik.Length == 0) yeniBaslik = "Başlıksız not";
        secili.Guncelle(yeniBaslik, icerik.Text);
        degisti = false;
        KaydetGuvenli();
        return true;
    }

    // ---------- İşlemler ----------

    private bool KaydetGuvenli()
    {
        try
        {
            depo.Kaydet();
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Bildir("Notlar kaydedilemedi: " + ex.Message, true);
            return false;
        }
    }

    private void YeniNot()
    {
        DegisikligiUygula();
        if (ara.Text.Length > 0) ara.Clear();   // yeni not filtreye takılmasın
        var not = new Not { Baslik = "Yeni not" };
        depo.Notlar.Add(not);
        secili = not;
        KaydetGuvenli();
        ListeyiYenile(not.Id);
        EditoruDoldur();
        baslik.Focus();
        baslik.SelectAll();
        Bildir("Yeni not oluşturuldu. Başlığı ve içeriği yazıp Kaydet'e bas.");
    }

    private void NotuKaydet()
    {
        if (secili == null) { Bildir("Kaydedilecek not seçili değil.", true); return; }
        DegisikligiUygula();
        if (KaydetGuvenli()) Bildir($"Not kaydedildi ({DateTime.Now:HH:mm:ss}).");
        ListeyiYenile(secili.Id);
        TarihEtiketiniGuncelle();
    }

    private void NotuSil()
    {
        if (secili == null) { Bildir("Silinecek not seçili değil.", true); return; }
        var cevap = MessageBox.Show(this, $"\"{secili.Baslik}\" notu silinsin mi? Bu işlem geri alınamaz.", "Notu sil",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes) return;
        depo.Notlar.Remove(secili);
        secili = null;
        degisti = false;
        KaydetGuvenli();
        ListeyiYenile(null);
        EditoruDoldur();
        Bildir("Not silindi.");
    }

    private void TxtDisaAktar()
    {
        if (secili == null) { Bildir("Dışa aktarılacak not seçili değil.", true); return; }
        DegisikligiUygula();
        using var dialog = new SaveFileDialog
        {
            Title = "Notu TXT olarak dışa aktar",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = NotDeposu.DosyaAdiYap(secili.Baslik) + ".txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            NotDeposu.TxtOlarakKaydet(secili, dialog.FileName);
            Bildir("Not dışa aktarıldı: " + dialog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Bildir("Dışa aktarılamadı: " + ex.Message, true);
        }
    }

    private void YedekKaydet()
    {
        DegisikligiUygula();
        using var dialog = new SaveFileDialog
        {
            Title = "Tüm notları JSON olarak yedekle",
            Filter = "JSON dosyası (*.json)|*.json",
            FileName = "notlar-yedek.json"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            NotDeposu.Yaz(dialog.FileName, depo.Notlar);
            Bildir($"{depo.Notlar.Count} not yedeklendi: {dialog.FileName}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Bildir("Yedek kaydedilemedi: " + ex.Message, true);
        }
    }

    private void YedektenYukle()
    {
        DegisikligiUygula();
        using var dialog = new OpenFileDialog
        {
            Title = "JSON yedeğinden notları yükle",
            Filter = "JSON dosyası (*.json)|*.json"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            int eklenen = depo.IceAktar(dialog.FileName);
            KaydetGuvenli();
            ListeyiYenile(secili?.Id);
            Bildir($"{eklenen} yeni not yüklendi (zaten var olanlar atlandı).");
        }
        catch (JsonException)
        {
            Bildir("Seçilen dosya geçerli bir not dosyası değil (bozuk JSON).", true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Bildir("Dosya bulunamadı veya okunamadı: " + ex.Message, true);
        }
    }
}
