# 2. Sunum Akışı ve Canlı Demo Senaryosu

Bu belge, **Nesne Tabanlı Programlama Proje Değerlendirme Kriterleri** esas alınarak hazırlanmış adım adım sunum planıdır.

- **A. Proje Tasarımı ve Kod Kalitesi (%40):** NTP prensipleri, gereksinimlere uygunluk, kod düzeni.
- **B. Fonksiyonellik ve Hata Yönetimi (%30):** Tüm işlevlerin çalışması, kararlılık, exception yakalama.
- **C. Sunum ve Demo (%30):** Anlaşılır anlatım, sorunsuz canlı demo, projeye hakimiyet.

---

## Hazır Veritabanındaki Sunum Verileri (Ezberlemene Gerek Yok, Referans Tablo)

Veritabanı ilk açıldığında sistemde **3 öğrenci**, **3 ders**, **4 şube**, **8 ders kaydı** ve **1 kural profili** (`Sunum deneyi (kurmaca)`) hazırdır:

### Öğrenciler
- `OR-001` — **Ekin Aras** (Yazılım Mühendisliği) *(Ana demo öğrencisi)*
- `OR-002` — **Deniz Ural** (Yazılım Mühendisliği) *(Bağıl değerlendirmede sınıf arkadaşı)*
- `OR-003` — **İpek Tan** (Yazılım Mühendisliği) *(Bağıl değerlendirmede sınıf arkadaşı)*

### Kural Profili (`Sunum deneyi (kurmaca)`)
- **Vize Ağırlığı:** `%40` (Final otomatik `%60`)
- **Final Barajı:** `45`
- **Bağıl İçin En Az Kişi:** `3`
- **Geçme Katsayısı:** `1,00` (`DD` ve üzeri geçer)
- **Mezuniyet Hedefleri:** En az `6` Yerel Kredi, `10` AKTS, `2,00` GANO
- **Harf Ölçeği:** `AA (4; 85; z≥1)`, `BB (3; 70; z≥0)`, `CC (2; 60; z≥-0,5)`, `DD (1; 50; z≥-1)`, `FF (0; 0; z≥-2)`

### Ekin Aras (`OR-001`) Ders Geçmişi ve Beklenen Sonuçlar

| Dönem | Ders | Kredi / AKTS | Vize | Final | Başarı Puanı | Değerlendirme Yöntemi & Harf | GANO Etkisi |
|---|---|---|---|---|---|---|---|
| 2026–2027 Güz | `YZ201` Nesne Tabanlı Programlama | 3 / 5 | 90 | 40 | `60,00` | Final `40 < baraj 45` → **FF** (0) | Önceki deneme (Bahar'da tekrar aldı) |
| 2026–2027 Güz | `YZ203` Veri Modelleme | 3 / 5 | 70 | 80 | `76,00` | Sınıfta 1/3 tam not → Mutlak ölçek → **BB** (3) | Dahil (`3 × 3 = 9`) |
| 2026–2027 Bahar | `YZ201` Nesne Tabanlı Programlama *(Tekrar)* | 3 / 5 | 84 | 88 | `86,40` | Sınıfta 3/3 tam not → Bağıl ($n=3$, ort=$70{,}67$, $\sigma=11{,}8$, $z=1{,}33$) → **AA** (4) | Dahil (`4 × 3 = 12`) |
| 2026–2027 Bahar | `YZ206` Yazılım Atölyesi | 3 / 5 | 74 | *Boş* | *Bekliyor* | Sınav notu bekleniyor → **—** | Bekliyor |

- **Güz DANO:** $(0 \times 3 + 3 \times 3) / 6 = \mathbf{1{,}50}$
- **Bahar DANO:** $(4 \times 3) / 3 = \mathbf{4{,}00}$ *(YZ206 finali boş olduğu için ortalamaya girmez)*
- **GANO:** $(4 \times 3 + 3 \times 3) / 6 = \mathbf{3{,}50}$
- **Kazanılan Kredi / AKTS:** `6` Kredi / `10` AKTS *(YZ201 tekrar edildiği için kredisi 1 kez sayılır)*
- **Mezuniyet Durumu:** 3 sayısal koşul sağlandı (`6/6 Kredi`, `10/10 AKTS`, `3,50/2,00 GANO`)

---

## 5 Dakikalık Canlı Demo Adımları

### 1. Dakika — Giriş ve Mimari (0:00 – 1:00)
1. Uygulamayı başlat ve **Veritabanı bağlantısı → Bağlan** ile SQL Server'a bağlan.
2. **Ne söylemelisin:**
   > "Projemiz C# Windows Forms ile yazılmış, ADO.NET üzerinden Microsoft SQL Server'a bağlanan Akademik Öğrenci Bilgi Sistemi (AÖBS). Veritabanı Docker içindeki SQL Server 2022 konteynerinde (veya LocalDB'de) hazır çalışıyor. Kodumuzu `Models`, `Services`, `Veritabani` ve `Forms` katmanlarına ayırdık."

### 2. Dakika — Öğrenci, Ders ve Şube/Kayıt Yönetimi (1:00 – 2:00)
1. **Öğrenci kartları** ekranını aç: Arama kutusuna `"Ekin"` yaz, listeyi filtrelediğini göster.
2. **Hata Yönetimi Canlı Testi 1:** Mevcut numara `OR-001` ile yeni bir öğrenci kaydetmeyi dene → SQL `UNIQUE` kısıtlaması `SqlException` fırlatır, uygulama çökmeden *"Bu numara, kod, şube veya dönem kaydı zaten var."* uyarısını gösterir.
3. **Ders kataloğu** ve **Dönem, şube ve ders kaydı** ekranlarını aç; `YZ201` dersinin hem Güz hem Bahar döneminde ayrı `AcilanDers` (şube) olarak açıldığını göster.
4. **Ne söylemelisin:**
   > "Öğrenci, ders tanımı ve dönem şubesini ayrı tablolarda tuttuk. Böylece bir öğrenci aynı dersi iki farklı dönemde tekrar alabildiğinde eski dönem verisi silinmiyor."

### 3. Dakika — Not Girişi, Baraj ve Bağıl Değerlendirme (2:00 – 3:15)
1. **Kural profili** ekranını açıp `Sunum deneyi (kurmaca)` profilindeki ağırlık, baraj ve harf ölçeğini kısaca göster. *(Önemli: Gerçek üniversite yönetmeliği uydurmadığımızı, kuralların profil üzerinden yönetildiğini vurgula.)*
2. **Şube not defteri** ekranını aç:
   - `2026–2027 Güz / YZ201` şubesini seç → Ekin'in vize `90`, final `40` ile başarı puanının `60` olmasına rağmen `Final 40 < baraj 45` gerekçesiyle **FF** aldığını göster.
   - `2026–2027 Bahar / YZ201` şubesini seç → 3 öğrencinin (Ekin, Deniz, İpek) notlarıyla bağıl değerlendirme yapıldığını, `Gerekçe` sütununda `n=3, ort=70,67, σ=11,8, z=1,33` yazdığını göster.
3. **Hata Yönetimi Canlı Testi 2:** Vize veya Final kutusuna `120` yazıp **Notları kaydet**'e bas → `SinavNotlari` kurucu metodu (Encapsulation) `ArgumentException` fırlatır ve *"Sınav notları 0 ile 100 arasında olmalı."* uyarısı çıkar. *(Sonra değeri eski haline bırakıp kaydetme.)*

### 4. Dakika — Transkript, Tekrar Ders, Final Provası ve Mezuniyet (3:15 – 4:15)
1. **Transkript ve mezuniyet** ekranını aç, `OR-001 Ekin Aras` seçili iken göster:
   - Üst özette **GANO 3,50**, **Kazanılan kredi 6**, **Kazanılan AKTS 10**, **Sonuç bekleyen 1**.
   - Tabloda Güz `YZ201` satırının GANO sütununda **"Önceki deneme"**, Bahar `YZ201` satırında **"Dahil"** yazdığını göster.
   - Altta 3 mezuniyet şartının (`Yerel kredi`, `AKTS`, `GANO`) ayrı ayrı doğrulandığını göster.
2. **Final Provası Canlı Gösterimi:**
   - Bahar `YZ201` satırını seç.
   - **Deneme final notu** kutusuna `40` yazıp **Final provası yap**'a bas.
   - Alt satırda: `Prova · Harf AA → FF | GANO 3,50 → 1,50` sonucunu göster.
   - Asıl tablodaki finalin hâlâ `88` kaldığını, gerçek kaydın bozulmadığını vurgula (`FinalProvaKopyasi`).
3. **Transkripti kaydet** düğmesine basıp `.txt` dosyasını masaüstüne aktar ve açıp göster (opsiyonel, zaman kalırsa).

### 5. Dakika — Kod ve NTP Prensipleri Özeti (4:15 – 5:00)
Visual Studio'yu öne getirip sadece 2 dosya açarak kod hakimiyetini göster:
1. `Models/AkademikModeller.cs` → `SinavNotlari` (Kapsülleme).
2. `Services/DegerlendirmeServisi.cs` → `abstract class DegerlendirmeKurali`, `FinalBarajiKurali`, `SinifOlcegiKurali` ve `kural.Uygula(sonuc, profil)` (Soyutlama, Kalıtım, Çok Biçimlilik).
3. Designer'ı göstermek için `Forms/AnaForm.cs` dosyasını tasarım görünümünde açıp kapat.
