# AÖBS · Proje Rehberi

## Çalıştırma Özeti

1. `AOBS.sln` dosyasını Visual Studio'da açıp **F5** ile çalıştırabilirsiniz (`.NET Framework 4.7.2` ve Windows Forms).
2. Veritabanı olmadan bakmak için ana ekranda **Örnek transkripti incele** düğmesi kullanılabilir.
3. Hazır SQL Server veritabanı için Docker kullanıyorsanız `.\SunumuBaslat.ps1`, Docker olmadan LocalDB kullanıyorsanız `.\YerelOrnekVeriYukle.ps1` çalıştırıp **Veritabanı bağlantısı → Bağlan** diyebilirsiniz.
4. Kendi boş SQL Server örneğinize (`(localdb)\MSSQLLocalDB` veya `.\SQLEXPRESS`) sıfırdan kurmak için bağlantı penceresindeki **İlk kurulumu yap** düğmesini kullanabilirsiniz.
5. Form tasarımlarını görmek veya düzenlemek için Çözüm Gezgini'nden `AOBS → Forms → AnaForm.cs` (veya diğer formlar) üzerine çift tıklayıp Designer'ı açabilirsiniz.

## Hesaplama Kuralları

- **Ağırlıklı Puan:** `(Vize * VizeYuzdesi + Final * (100 - VizeYuzdesi)) / 100`. Vize veya final boşsa (`null`) başarı puanı hesaplanmaz.
- **Baraj ve Bağıl Değerlendirme:** Aynı açılan şubedeki (`AcilanId`) vize ve finali girilmiş öğrencilerden sınıf ortalaması ve standart sapma hesaplanır. Her öğrenci için önce final barajı kontrol edilir; barajın altındaysa FF verilir. Şubedeki tam not sayısı profildeki `EnAzKisi` sınırından azsa veya standart sapma 0 ise mutlak ölçeğe geçilir, aksi halde z puanına göre bağıl harf verilir.
- **DANO ve GANO:** DANO ilgili dönemdeki tamamlanmış derslerden hesaplanır. GANO hesabında aynı ders birden fazla alınmışsa sadece son tamamlanan deneme kullanılır. Kazanılan kredi ve AKTS için profilin geçme katsayısı aranır.
- **Mezuniyet Kontrolü:** Profildeki yerel kredi, AKTS ve GANO hedefleri ayrı ayrı denetlenir. Örnek profil kurmaca değerler içerir; gerçek bir kurum kuralı varsayılmamıştır.

## Dosya Listesi

| Dosya | Görevi |
|---|---|
| `AOBS.sln`, `AOBS/AOBS.csproj` | Visual Studio çözümü, .NET Framework 4.7.2 ayarları ve gömülü SQL şeması. |
| `AOBS/Program.cs` | Uygulamanın giriş noktası (`Main`), `AnaForm`'u başlatır. |
| `Models/AkademikModeller.cs` | `Ogrenci`, `Ders`, `AcilanDers`, `SinavNotlari`, `DersKaydi`, `HarfBasamagi`, `KuralProfili`, `NotSonucu`. |
| `Forms/AnaForm.cs`, `BaglantiFormu.cs` | Ana ekran ve SQL Server bağlantısı. |
| `Forms/OgrenciFormu.cs`, `DersFormu.cs` | Öğrenci ve ders kartı ekleme, arama, güncelleme, silme. |
| `Forms/DersKayitFormu.cs`, `NotGirisFormu.cs` | Dönemde şube açma, öğrenci kaydı ve vize-final not girişi. |
| `Forms/KuralFormu.cs`, `TranskriptFormu.cs` | Kural profili düzenleme, transkript, final provası ve `.txt` aktarma. |
| `Forms/Ekran.cs` | Formların ortak tablo doldurma, onay ve `async/await` hata yakalama yardımcısı. |
| `Services/KuralServisi.cs` | Harf ölçeğini okur, sıralamayı ve sınırları doğrular. |
| `Services/DegerlendirmeServisi.cs` | `DegerlendirmeKurali`, `FinalBarajiKurali`, `SinifOlcegiKurali` sınıflarını çalıştırır. |
| `Services/TranskriptServisi.cs` | Dönemlere ayırma, tekrar dersler, DANO/GANO ve kredi/AKTS hesaplamaları. |
| `Services/OrnekDosyaServisi.cs` | Veritabanı olmadan incelenebilen örnek öğrenci verisi. |
| `Veritabani/01_TablolariOlustur.sql` | Tablolar, yabancı anahtarlar, `UNIQUE` ve `CHECK` kuralları. |
| `Veritabani/02_OrnekVeri.sql` | Yerel SQL Server için hazır örnek veriler. |
| `Veritabani/AkademikDepo.cs` | Parametreli ADO.NET sorguları ve satır sürümü (`rowversion`) kontrolü. |
