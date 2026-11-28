# Manuel kontrol planı

Bu liste, uygulamada elle denenecek adımlardır. İşaretli maddeler gerçekten denenmiştir; işaretsiz olanlar henüz denenmemiştir.

Not dosyasının yeri: `%AppData%\YMH219-NotepadApp\notlar.json` (Dosya Gezgini'ne `%AppData%\YMH219-NotepadApp` yazarak açılır).

- [x] Yeni not ekleme: başlık ve içerik yazıp Kaydet'e basınca not listede görünüyor.
- [x] Not düzenleme: içeriği değiştirince "Son düzenleme" saati değişiyor, "Oluşturma" saati aynı kalıyor.
- [x] Not silme: onay penceresi çıkıyor, Evet deyince not listeden kalkıyor.
- [x] Uygulamayı kapatıp yeniden açma: notlar geri geliyor.
- [x] TXT dışa aktarma: seçili not .txt olarak kaydediliyor, dosya Windows Not Defteri'nde Türkçe karakterlerle açılıyor.
- [x] Arama kutusu: başlık veya içerikte geçen kelimeyle liste süzülüyor.
- [x] JSON yedeği kaydetme ve yedekten yükleme çalışıyor.
- [ ] `notlar.json` dosyası silinince uygulama boş defterle açılıyor, hata vermiyor.
- [x] `notlar.json` içeriği bozulunca (içine rastgele yazı yazılınca) uygulama kapanmıyor, uyarı veriyor ve bozuk dosyayı `.bozuk-...` adıyla yedekliyor.
- [ ] Yedekten yükleme sırasında geçerli olmayan bir .json dosyası seçilince hata mesajı gösteriliyor.
- [ ] Başka bir Windows bilgisayarda temiz klondan çalıştırma.
