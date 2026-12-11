# 2. Sunum Akışı ve Canlı Demo Senaryosu

Bu belge, hocamızın değerlendirme kriterlerindeki 3 ana başlığa göre (**%40 Tasarım ve Kod Kalitesi**, **%30 Fonksiyonellik ve Hata Yönetimi**, **%30 Sunum ve Demo**) sunumu en akıcı, en özgüvenli şekilde yapman için hazırlandı.

Panik yapacak hiçbir şey yok: veritabanındaki sayılar özellikle senin sunumda **akıldan bile kontrol edebileceğin** kadar temiz seçildi!

---

## Hazır Veritabanı Kopya Kağıdın (Ekranda Ne Göreceksin?)

İlk kurulumdan sonra sistemde şu veriler hazır gelir:

### Öğrenciler (3 Kişi)
- `OR-001` — **Ekin Aras** (Yazılım Mühendisliği) *(Demo boyunca ana kahramanımız)*
- `OR-002` — **Deniz Ural** (Yazılım Mühendisliği) *(Bağıl değerlendirme için sınıf arkadaşı)*
- `OR-003` — **İpek Tan** (Yazılım Mühendisliği) *(Bağıl değerlendirme için sınıf arkadaşı)*

### Aktif Kural Profili (`Sunum deneyi (kurmaca)`)
- **Vize / Final Ağırlığı:** `%40` Vize, `%60` Final
- **Final Barajı:** `45` (Final 45'ten küçükse ortalama kaç olursa olsun `FF`)
- **Bağıl İçin En Az Kişi:** `3` (Sınıfta 3'ten az tam not varsa mutlak ölçeğe düşer)
- **Geçme Katsayısı:** `1,00` (`DD` ve üzeri krediyi kazandırır)
- **Mezuniyet Hedefleri:** En az `6` Yerel Kredi, `10` AKTS, `2,00` GANO

### Ekin Aras'ın (`OR-001`) 4 Derslik Hikayesi

| Dönem | Ders | Kredi / AKTS | Vize | Final | Başarı | Sonuç & Sebep | GANO Durumu |
|---|---|---|---|---|---|---|---|
| 2026–2027 Güz | `YZ201` Nesne Tabanlı Programlama | 3 / 5 | 90 | 40 | `60,00` | Final `40 < baraj 45` → **FF** (0) | Önceki deneme (Bahar'da tekrar aldı) |
| 2026–2027 Güz | `YZ203` Veri Modelleme | 3 / 5 | 70 | 80 | `76,00` | Sınıfta 1/3 tam not → Mutlak ölçek → **BB** (3) | Dahil (`3 × 3 = 9`) |
| 2026–2027 Bahar | `YZ201` Nesne Tabanlı Programlama *(Tekrar)* | 3 / 5 | 84 | 88 | `86,40` | Sınıfta 3/3 tam not → Bağıl ($n=3$, ort=$70{,}67$, $\sigma=11{,}8$, $z=1{,}33$) → **AA** (4) | Dahil (`4 × 3 = 12`) |
| 2026–2027 Bahar | `YZ206` Yazılım Atölyesi | 3 / 5 | 74 | *Boş* | *Bekliyor* | Final girilmedi → **—** | Bekliyor |

**Ekrandaki Özet Sayılar (Kağıt Üstünde Doğrula):**
- **Güz DANO:** $(0 \times 3 + 3 \times 3) / 6 = \mathbf{1{,}50}$ *(Güzde aldığı iki ders de ortalamaya girer)*
- **Bahar DANO:** $(4 \times 3) / 3 = \mathbf{4{,}00}$ *(`YZ206` finali boş olduğu için ortalamaya katılmaz)*
- **GANO:** $(4 \times 3 + 3 \times 3) / 6 = \mathbf{3{,}50}$ *(`YZ201`'in sadece son denemesi olan AA alınır)*
- **Kazanılan Kredi / AKTS:** `6` Kredi / `10` AKTS *(`YZ201` tekrar edildiği için kredisi 1 kez sayılır)*
- **Mezuniyet Durumu:** 3 sayısal koşulun tamamı sağlanmış görünür (`6/6 Kredi`, `10/10 AKTS`, `3,50/2,00 GANO`).

---

## Dakika Dakika Canlı Demo Planı (Toplam 5 Dakika)

### 0:00 – 1:00 · Açılış ve Veritabanı Bağlantısı
1. Uygulamayı başlat. Ana ekrandaki butonların başlangıçta pasif (kilitli) olduğuna dikkat çek.
2. **Veritabanı bağlantısı → Bağlan** tıkla. Ana menüdeki tüm butonların aktif olduğunu göster.
3. **Ne söylemelisin:**
   > "Hocam projemiz C# (.NET Framework 4.7.2) Windows Forms ile geliştirilmiş Akademik Öğrenci Bilgi Sistemi (AÖBS). Veritabanı olarak Docker içinde (veya LocalDB'de) Microsoft SQL Server kullanıyoruz ve ADO.NET ile parametreli sorgular üzerinden bağlanıyoruz. Bağlantı doğrulanmadan kullanıcı işlem yapamıyor."

### 1:00 – 2:00 · Öğrenci, Ders ve Dönem/Şube Ayrımı (Veri Mimarisi + Hata Yönetimi)
1. **Öğrenci kartları** ekranını aç. Arama kutusuna `"Ekin"` yazarak anlık filtrelemeyi göster.
2. **Hata Yönetimi Demosu 1 (Mükerrer Kayıt):** **Yeni kart** de, numara kısmına yine `OR-001`, ad ve program kısmına bir şey yazıp **Kaydet**'e bas.
   - Uygulama çökmez! SQL'deki `UNIQUE` kısıtlaması yakalanır ve *"Bu numara, kod, şube veya dönem kaydı zaten var."* mesajı çıkar.
3. **Ders kataloğu** ve **Dönem, şube ve ders kaydı** ekranlarını açıp `YZ201` dersinin hem Güz hem Bahar döneminde ayrı birer şube (`AcilanDers`) olarak açıldığını göster.
4. **Ne söylemelisin:**
   > "Bir öğrenci aynı dersi iki farklı dönemde tekrar alabiliyor. Sadece öğrenciye ders bağlasaydık eski dönemin notu kaybolurdu. Bu yüzden Ders Kataloğu, Açılan Şube ve Ders Kaydı tablolarını birbirinden ayırdık."

### 2:00 – 3:15 · Kural Profili, Not Girişi, Baraj ve Bağıl Değerlendirme
1. **Kural profili** ekranını aç. Yüzdelerin, barajın, harf ölçeğinin ve mezuniyet hedeflerinin sabit (hardcoded) olmadığını, profil üzerinden değiştirilebildiğini göster.
   - **Önemli cümle:** *"Hocam gerçek bir üniversite yönetmeliği uydurmadık; örnek senaryo olarak kurmaca bir sunum profili tanımladık, gerçek kurum kuralları buradan girilebiliyor."*
2. **Şube not defteri** ekranını aç:
   - Önce `2026–2027 Güz / YZ201` şubesini seç: Ekin'in vizesi `90`, finali `40`. Başarı puanı `60` olmasına rağmen `Gerekçe` sütununda `Final 40 < baraj 45` yazdığı için **FF** kaldığını göster.
   - Sonra `2026–2027 Bahar / YZ201` şubesini seç: 3 öğrencinin (Ekin, Deniz, İpek) notlarıyla bağıl değerlendirme yapıldığını ve `Gerekçe` sütununda `Bağıl · n=3, ort=70,67, σ=11,8, z=1,33` yazdığını göster.
3. **Hata Yönetimi Demosu 2 (Kapsülleme):** Herhangi bir öğrenciyi seçip final kutusuna `120` yaz, **Notları kaydet**'e bas.
   - `SinavNotlari` kurucu metodu devreye girer ve *"Sınav notları 0 ile 100 arasında olmalı."* uyarısını verir. *(Hata mesajını gösterdikten sonra kaydetmeden ekranı kapat.)*

### 3:15 – 4:15 · Transkript, Ders Tekrarı, Final Provası ve Mezuniyet
1. **Transkript ve mezuniyet** ekranını aç (`OR-001 Ekin Aras` seçili).
2. Üstte **GANO 3,50**, **Kazanılan kredi 6**, **Kazanılan AKTS 10**, **Sonuç bekleyen 1** özetini göster.
3. Tabloda Güz `YZ201`'in yanında **"Önceki deneme"**, Bahar `YZ201`'in yanında **"Dahil"** yazdığını vurgula.
4. **Canlı Final Provası (En Etkileyici An!):**
   - Bahar `YZ201` satırını seç.
   - Alt kısımdaki **Deneme final notu** kutusuna `40` yazıp **Final provası yap** butonuna bas.
   - Ekranda anında: `Prova · Harf AA → FF | GANO 3,50 → 1,50` yazar!
   - Tablodaki gerçek finalin hâlâ `88` kaldığını göster: *"Bu işlem veritabanını değiştirmez, kaydın kopyası üzerinde çalışır ve bütün sınıfla bağıl hesabı yeniden yapar."*
5. **Transkripti kaydet** butonuyla `.txt` çıktı alabildiğini göster (istersen masaüstüne bir örnek kaydet).

### 4:15 – 5:00 · Kod ve NTP (OOP) Kanıtı
Visual Studio'yu öne al ve sadece 3 küçük noktayı göstererek projeye hakimiyetini kanıtla:
1. `Models/AkademikModeller.cs` → `SinavNotlari` sınıfında **Kapsülleme** (`0–100` kontrolü ve read-only özellikler).
2. `Services/DegerlendirmeServisi.cs` → `DegerlendirmeKurali` (**Soyutlama**), `FinalBarajiKurali` ve `SinifOlcegiKurali` (**Kalıtım**), `DegerlendirmeKurali[]` dizisinde `kural.Uygula(...)` (**Çok Biçimlilik**).
3. `Forms/AnaForm.cs` dosyasını çift tıklayıp **Windows Forms Designer** üzerinde düzenlenebilir olduğunu göster.
