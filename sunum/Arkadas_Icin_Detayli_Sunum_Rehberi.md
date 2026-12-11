# Hiç Yazılım Bilmeyen Arkadaş İçin AÖBS Kurulum ve Sunum Rehberi

Merhaba! Eğer daha önce hiç kod yazmadıysan, Docker veya Antigravity nedir bilmiyorsan hiç endişelenme. Bu rehber **sıfırdan**, hiçbir teknik bilgi beklemeden hazırlanmıştır. Adım adım takip ettiğinde programı kendi bilgisayarında çalıştırabilecek, mantığını tamamen anlayacak ve hocaya rahatça sunabileceksin.

---

## BÖLÜM 1 · Önce Ne İle Uğraştığımızı Tanıyalım (Kısa Sözlük)

Sunuma çıkmadan önce bu kavramların ne demek olduğunu kendi cümlenle bilmen yeterli:

- **C# (C Sharp):** Uygulamayı yazdığımız programlama dili.
- **Windows Forms (.NET Framework 4.7.2):** Windows bilgisayarlarda açılan pencereleri, butonları, tabloları oluşturduğumuz masaüstü arayüz teknolojisi.
- **SQL Server (Veritabanı):** Öğrencilerin, derslerin ve notların bilgisayar kapansa bile kaybolmadan saklandığı düzenli tablo deposu.
- **ADO.NET:** C# programımızın SQL Server veritabanıyla konuşmasını, veri okuyup yazmasını sağlayan bağlantı köprüsü.
- **Docker:** Bilgisayara uzun uzun SQL Server kurmakla uğraşmamak için SQL Server'ı hazır bir "kutu" (konteyner) içinde çalıştıran araç. Tek komutla içinde hazır öğrenci ve not verileriyle ayağa kalkar.
- **Git / GitHub:** Kodlarımızın internette durduğu klasör. Bilgisayarına oradan indireceksin.
- **Antigravity:** Kod dosyalarını açıp inceleyebileceğin, içindeki terminalden programı tek komutla çalıştırabileceğin ve anlamadığın yerleri sorabileceğin geliştirme ortamı.

### Hocanın En Çok Soracağı 4 NTP (Nesne Tabanlı Programlama) Kavramı
1. **Sınıf (Class) ve Nesne (Object):** Sınıf bir "boş kimlik kartı şablonu" gibidir (örneğin `Ogrenci` sınıfı). İçini Ekin'in bilgileriyle doldurduğunda ortaya gerçek bir "nesne" çıkar.
2. **Kapsülleme (Encapsulation):** Veriyi korumaktır. Örneğin `SinavNotlari` sınıfında vize ve final notu dışarıdan doğrudan değiştirilemez ve `0` ile `100` arasında değilse kabul edilmez.
3. **Soyutlama (Abstraction):** Ortak bir kural şablonu koymaktır. `DegerlendirmeKurali` sınıfı der ki: *"Her kuralın mutlaka `Uygula` diye bir işi olmalı."* Ama işin detayını alt sınıflara bırakır.
4. **Kalıtım (Inheritance):** Bir sınıfın başka bir sınıfın özelliklerini miras almasıdır. `FinalBarajiKurali` ve `SinifOlcegiKurali`, `DegerlendirmeKurali` sınıfından miras alır. Ekranlarımız da Windows'un `Form` sınıfından miras alır.
5. **Çok Biçimlilik (Polymorphism):** Aynı emri verip farklı iş yaptırmaktır. Program `kural.Uygula(...)` dediğinde sıradaki nesne baraj kuralıysa baraja bakar, sınıf ölçeğiyse çan eğrisine bakar.

---

## BÖLÜM 2 · Bilgisayarına Kurulum (Antigravity + Docker ile)

Bilgisayarına şu **4 ücretsiz aracı** kurman gerekiyor (hepsi Windows içindir):

### 1. Git Kurulumu
- İnternetten **Git for Windows** indirip *"Next, Next"* diyerek kur. (Projeyi GitHub'dan indirmek için lazım.)

### 2. Docker Desktop Kurulumu
- **Docker Desktop for Windows** indirip kur ve bilgisayarı yeniden başlat.
- Docker Desktop'ı aç. Sol alt köşede yeşil **"Engine running"** yazmasını bekle.
- *Önemli kontrol:* Sağ alt saat yanındaki Docker simgesine sağ tıkla. Menüde *"Switch to Windows containers"* yazıyorsa doğru yerdesin (yani Linux konteynerleri açık demektir). Eğer *"Switch to Linux containers"* yazıyorsa ona tıkla ve geçmesini bekle.

### 3. Visual Studio Build Tools (veya Visual Studio Community) Kurulumu
> **Neden lazım?** Bizim programımız Windows masaüstü (`.NET Framework 4.7.2`) uygulamasıdır. Antigravity kodları açıp çalıştırır ama C# Windows Forms kodunu Windows `.exe` programına çevirmek için Microsoft'un derleyicisine (`MSBuild`) ihtiyaç duyar.
- **Visual Studio 2022 Community** (veya daha hafif olan **Visual Studio Build Tools**) indir.
- Kurulum ekranında şu **iki kutucuğu** mutlaka işaretle:
  1. **.NET masaüstü geliştirme** (`.NET desktop development`)
  2. Sağdaki "Bireysel Bileşenler" sekmesinden **.NET Framework 4.7.2 hedefleme paketi** (`Targeting Pack`)
- *(Bonus: Visual Studio Community kurarsan formların görsel tasarım ekranını da açıp hocaya gösterebilirsin.)*

### 4. Antigravity İndirme ve Projeyi Açma
1. **Antigravity** uygulamasını indirip kur ve aç.
2. Antigravity içinde üst menüden **Terminal → New Terminal** (veya `Ctrl + ` ` tuşu) ile terminal penceresini aç.
3. Terminalde Masaüstü'ne gidip projeyi GitHub'dan indir:
   ```powershell
   cd Desktop
   git clone https://github.com/BurakAktas05/obs.git
   ```
4. Şimdi Antigravity'de **File → Open Folder** diyerek Masaüstü'ndeki `obs` klasörünü seç ve aç. Artık soldaki panelde bütün proje dosyalarını görebilirsin!

### 5. Projeyi Tek Komutla Çalıştırma (Hazır Veritabanı Dahil)
1. Docker Desktop'ın açık ve yeşil olduğundan emin ol.
2. Antigravity'deki terminali aç (zaten `obs` klasörünün içinde açılır).
3. İlk seferde Windows güvenlik izni isterse önce şu komutu yazıp Enter'a bas:
   ```powershell
   Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
   ```
4. Şimdi başlatıcı komutu yaz ve Enter'a bas:
   ```powershell
   .\SunumuBaslat.ps1
   ```
   **Bekle (ilk seferde Docker SQL Server görüntüsünü indireceği için internet hızına göre birkaç dakika sürebilir, sonraki açılışlarda saniyeler içinde açılır):**
   - Bu komut Docker içinde SQL Server veritabanını başlatır,
   - İçine tabloları ve hazır örnek öğrencileri/notları otomatik yükler,
   - C# kodunu derler,
   - Masaüstü ekranını karşına getirir!
5. Açılan pencerede **Veritabanı bağlantısı** butonuna tıkla, ardından **Bağlan** butonuna bas. Sunucu adresi (`127.0.0.1,14333`) otomatik yazılı gelir, tek tıkla bağlanırsın!

### Acil Durum / B Planı (Docker Çalışmazsa Ne Yaparsın?)
- **Docker açılmazsa (örneğin okul bilgisayarında):** Antigravity terminalinde `.\YerelOrnekVeriYukle.ps1` yazıp Enter'a bas, sonra `.\AOBS\bin\Release\AOBS.exe` (veya Visual Studio'da `AOBS.sln` → `F5`) çalıştır. Bağlan ekranında `(localdb)\MSSQLLocalDB` hazır gelir.
- **Hiçbir veritabanı bağlanmazsa:** Programı açtığında ana ekranda sağ altta **"Örnek transkripti incele"** butonu vardır. Ona basarsan veritabanı olmadan da aynı hesaplamaları ve ekranı hocaya canlı gösterebilirsin!

### Pratik Yaparken Verileri Bozdun mu? İlk Tertemiz Haline Döndürme
Sunuma çıkmadan hemen önce deneme sırasında değiştirdiğin notları sıfırlamak için Antigravity terminaline şu iki satırı yaz:
```powershell
docker compose down -v
.\SunumuBaslat.ps1
```

### Antigravity Sohbet Kutusunu Yardımcı Olarak Kullanma
Antigravity'nin sağ tarafındaki sohbet kutusuna hiç kod bilmeden Türkçe yazarak yardım alabilirsin. Örneğin:
- *"Şu hatayı aldım, nasıl çözerim?"* (hatayı kopyalayıp yapıştır)
- *"Docker konteynerini sıfırlayıp `SunumuBaslat.ps1` ile uygulamayı tekrar aç"*
- *"`AOBS/Services/DegerlendirmeServisi.cs` dosyasını bana hiç kod bilmeyen birine anlatır gibi satır satır anlat"*

---

## BÖLÜM 3 · Ekranda Neler Var? (Tüm Ekranlar ve Butonlar)

Uygulama açıldığında karşına **Ana Ekran (Kayıt Masası)** gelir. Bağlantı yapılmadan işlem butonları kilitlidir; bağlanınca hepsi açılır:

1. **Veritabanı bağlantısı:** SQL Server'a bağlanma ekranı. **Bağlan** mevcut hazır veritabanına girer; **İlk kurulumu yap** ise bomboş bir SQL Server'a tabloları sıfırdan kurar.
2. **Öğrenci kartları:** Öğrenci ekleme, adını/numarasını/programını değiştirme, silme ve üstteki arama kutusuyla anında arama ekranı.
3. **Ders kataloğu:** Üniversitedeki derslerin sabit tanımlarını (Ders Kodu, Adı, Yerel Kredi, AKTS) tutar. (Bir derse öğrenci kaydolduysa o dersin kredisi geçmiş transkriptler bozulmasın diye sonradan değiştirilemez.)
4. **Dönem, şube ve ders kaydı:** Katalogdaki bir dersi belirli bir yıl ve döneme (Güz/Bahar/Yaz) şube olarak açar (örneğin `2026–2027 Güz YZ201 A Şubesi`) ve öğrencileri o şubeye kaydeder. (Not girilmiş öğrenci şubeden çıkarılamaz.)
5. **Kural profili:** Vize/final ağırlığını, final barajını, bağıl değerlendirme için gereken en az öğrenci sayısını, geçme katsayısını, mezuniyet hedeflerini ve harf ölçeğini ayarladığımız ekran. *"Kurmaca sunum profilini doldur"* butonu test örneğini doldurur.
6. **Şube not defteri:** Seçilen şubedeki öğrencilere vize ve final notu girilen ekran. Boş bırakılan sınav "beklemede" kalır; `0` yazılırsa hesaba katılır. Not girilince sağ sütunlarda başarı puanı, harf ve gerekçe otomatik hesaplanır.
7. **Transkript ve mezuniyet:** Bir öğrencinin dönem dönem tüm derslerini, DANO ve GANO'sunu, tekrar aldığı dersleri, mezuniyet için 3 şartı (Yerel Kredi, AKTS, GANO) sağlayıp sağlamadığını gösterir. Alttaki **Final provası yap** kutusu gerçek notu bozmadan deneme yapmanı sağlar; **Transkripti kaydet** ise `.txt` dosyası olarak dışa aktarır.
8. **Örnek transkripti incele (Ana ekran alt kısım):** Veritabanı bağlantısı olmadan aynı transkript ekranını örnek öğrenciyle açar.

---

## BÖLÜM 4 · Hazır Veritabanındaki Sayıları Kağıt Üzerinde Anla

Hocaya göstereceğin hazır veritabanında 3 öğrenci var:
- `OR-001` **Ekin Aras** *(Ana örnek öğrencimiz)*
- `OR-002` **Deniz Ural** ve `OR-003` **İpek Tan** *(Bağıl değerlendirme yani çan eğrisi için sınıf arkadaşları)*

**Kural Profili (`Sunum deneyi (kurmaca)`):**
- Vize **%40**, Final **%60**
- Final barajı: **45** (Final 45'ten küçükse ortalama kaç olursa olsun **FF**)
- Bağıl değerlendirme için en az **3** tam notlu öğrenci lazım (3'ten azsa mutlak ölçek uygulanır)
- Geçme katsayısı: **1,00** (`DD` ve üzeri geçer)
- Mezuniyet hedefleri: **6** Yerel Kredi, **10** AKTS, **2,00** GANO

**Ekin Aras'ın 4 Satırlık Not Hikayesi:**
1. **2026–2027 Güz · YZ201 (Nesne Tabanlı Programlama):** Vize `90`, Final `40`.
   - Hesap: `90 × %40 + 40 × %60 = 36 + 24 = 60` puan.
   - Ama Final (`40`) < Baraj (`45`) olduğu için **FF** (katsayı `0`) alır!
2. **2026–2027 Güz · YZ203 (Veri Modelleme):** Vize `70`, Final `80`.
   - Hesap: `70 × %40 + 80 × %60 = 28 + 48 = 76` puan.
   - Bu şubede sadece 1 öğrenci olduğu için (`1 < 3`) mutlak ölçeğe göre `70–84` arası **BB** (katsayı `3`) alır.
   - **Güz DANO:** `(0 × 3 + 3 × 3) / 6 = 1,50`.
3. **2026–2027 Bahar · YZ201 (Tekrar aldığı ders):** Vize `84`, Final `88`.
   - Hesap: `84 × %40 + 88 × %60 = 33,6 + 52,8 = 86,4` puan.
   - Bu şubede 3 öğrencinin de notu girilmiş (`OR-001`, `OR-002`, `OR-003`). Sınıf ortalaması `70,67`, standart sapma `11,8`, Ekin'in z puanı `(86,4 - 70,67) / 11,8 = 1,33` çıkar. `z ≥ 1` olduğu için bağıl ölçekten **AA** (katsayı `4`) alır!
4. **2026–2027 Bahar · YZ206 (Yazılım Atölyesi):** Vize `74`, Final **Boş**.
   - Final girilmediği için harf hesaplanmaz, "Sınav notu bekleniyor" yazar.
   - **Bahar DANO:** `(4 × 3) / 3 = 4,00` (finali boş olan YZ206 hesaba girmez).
5. **Genel Özet (GANO & Mezuniyet):**
   - Ekin `YZ201`'i iki kez aldığı için GANO'da sadece **son deneme (AA)** sayılır, Güz'deki `FF` satırında **"Önceki deneme"** yazar.
   - **GANO:** `(4 × 3 + 3 × 3) / 6 = 3,50`.
   - **Kazanılan Kredi / AKTS:** `6` Kredi / `10` AKTS (aynı dersin kredisi 2 kez sayılmaz).
   - **Mezuniyet:** 3 hedef de sağlanmış görünür (`6/6 Kredi`, `10/10 AKTS`, `3,50/2,00 GANO`).

---

## BÖLÜM 5 · Sunum Sırasında Adım Adım Konuşma Metni (5 Dakika)

Uygulamayı açtıktan sonra sırasıyla şunları yap ve altındaki cümleleri kendi doğallığınla söyle:

### 1. Açılış (0:00 – 0:45)
- **Yap:** Ana ekranda işlem butonlarının gri (pasif) olduğunu göster. **Veritabanı bağlantısı → Bağlan** tıkla.
- **Söyle:** *"Hocam projemiz C# Windows Forms ile yazılmış, ADO.NET üzerinden Microsoft SQL Server'a bağlanan Akademik Öğrenci Bilgi Sistemi (AÖBS). Veritabanını Docker konteyneri içinde hazır çalıştırıyoruz. Güvenlik ve bütünlük için veritabanı bağlanmadan diğer butonlar açılmıyor."*

### 2. Öğrenci, Ders ve Şube Mantığı + Hata Yakalama (0:45 – 1:45)
- **Yap:** **Öğrenci kartları** ekranını aç. Arama kutusuna `Ekin` yaz. Sonra **Yeni kart** butonuna bas, numara kutusuna `OR-001`, ad ve program kutusuna rastgele bir şey yazıp **Kaydet**'e bas.
- **Söyle:** *"Aynı öğrenci numarasını tekrar girmeye çalıştığımızda veritabanındaki UNIQUE kısıtlaması devreye giriyor ve program çökmeden kullanıcıya Türkçe uyarı veriyor."*
- **Yap:** Ekranı kapat, **Dönem, şube ve ders kaydı** ekranını açıp `YZ201`'in hem Güz hem Bahar'da ayrı şubeler olarak açıldığını göster.
- **Söyle:** *"Bir öğrenci aynı dersi iki kez alabileceği için dersi, açılan şubeyi ve öğrenci kaydını ayrı tablolarda tuttuk."*

### 3. Kural Profili ve Not Girişi (1:45 – 3:00)
- **Yap:** **Kural profili** ekranını açıp kapat.
- **Söyle:** *"Hocam gerçek bir üniversite yönetmeliği uydurmadık; ağırlıklar, final barajı, harf eşikleri ve mezuniyet hedefleri profil üzerinden değiştirilebiliyor. Biz sunum için kurmaca bir örnek profil kullandık."*
- **Yap:** **Şube not defteri** ekranını aç. Önce `Güz / YZ201` şubesinde Ekin'in `60` ortalama ile final barajından (`40 < 45`) **FF** aldığını, ardından `Bahar / YZ201` şubesinde 3 kişiyle bağıl değerlendirmeden **AA** aldığını göster.
- **Yap (Hata testi):** Bir öğrenciyi seç, final kutusuna `120` yazıp **Notları kaydet**'e bas.
- **Söyle:** *"Sınav notları 0–100 dışında girildiğinde model katmanındaki kapsülleme kontrolü bunu yakalayıp uyarı veriyor."* (Kaydetmeden pencereyi kapat.)

### 4. Transkript, Ders Tekrarı, Final Provası ve Mezuniyet (3:00 – 4:15)
- **Yap:** **Transkript ve mezuniyet** ekranını aç (`OR-001 Ekin Aras` seçili).
- **Söyle:** *"Güz DANO 1,50, Bahar DANO 4,00, GANO ise 3,50. Tekrar alınan YZ201'in Güz satırında 'Önceki deneme', Bahar satırında 'Dahil' yazıyor; kredisi de sadece bir kez sayılıyor. Altta ise yerel kredi, AKTS ve GANO için 3 mezuniyet kontrolünü görüyoruz."*
- **Yap:** Tabloda Bahar `YZ201` satırını seç. **Deneme final notu** kutusuna `40` yazıp **Final provası yap** butonuna bas.
- **Söyle:** *"Final provasında gerçek veritabanı kaydını bozmadan 'Acaba finalden 40 alsaydı ne olurdu?' sorusunu simüle ediyoruz. Harf AA'dan FF'ye, GANO 3,50'den 1,50'ye düşüyor ama tablodaki gerçek final notu hâlâ 88 kalıyor."*

### 5. Kodu Gösterme (4:15 – 5:00)
Hoca *"Kodu biraz görelim"* derse Antigravity'de şu **2 dosyayı** açman yeterlidir:
1. **`AOBS/Models/AkademikModeller.cs`** → `SinavNotlari` sınıfını göster: *"Burada kapsülleme yaptık hocam. Vize ve Final salt okunur, kurucu metotta 0–100 kontrolü yapılıyor. `decimal?` ile boş sınavla sıfırı ayırdık."*
2. **`AOBS/Services/DegerlendirmeServisi.cs`** → `DegerlendirmeKurali`, `FinalBarajiKurali`, `SinifOlcegiKurali` ve `Hesapla` metodunu göster: *"Burada soyutlama, kalıtım ve çok biçimlilik var hocam. `DegerlendirmeKurali` soyut sınıfından türeyen iki kural sınıfımız var. Servis bunları aynı dizide tutup sırayla `kural.Uygula(...)` çağırıyor."*

*(Hoca "Formlar Designer'dan açılıyor mu?" derse Visual Studio'da `AOBS/Forms/AnaForm.cs` üzerine çift tıklayıp tasarım ekranını gösterebilirsin.)*

---

## BÖLÜM 6 · Hoca Sorarsa? (Kısa ve Net Cevaplar)

- **Soru:** *"Boş bırakılan final ile 0 girilen final arasındaki fark nedir?"*
  - **Cevap:** *"C# tarafında `decimal?` (nullable) kullandık. Boş bırakılırsa `null` olur, hesaplamaya girmez ve 'sınav notu bekleniyor' yazar. `0` girilirse öğrenci sınava girip sıfır almış sayılır, barajdan FF olur ve ortalamayı düşürür."*
- **Soru:** *"Neden tek bir öğrencinin transkriptini açarken şubedeki diğer öğrencileri de okuyorsun?"*
  - **Cevap:** *"Bağıl değerlendirmede öğrencinin z puanı şubesindeki diğer öğrencilerin ortalamasına ve standart sapmasına bağlıdır. Sadece kendi notunu çekseydik bağıl harfini hesaplayamazdık."*
- **Soru:** *"Sınıftaki herkes aynı puanı alırsa standart sapma 0 olur, program hata vermez mi?"*
  - **Cevap:** *"Sıfıra bölme hatası olmasın diye `SinifOlcegiKurali` içinde `sapma == 0` kontrolü yaptık; o durumda otomatik olarak mutlak harf ölçeğine geçiyor ve gerekçesini ekrana yazıyor."*
- **Soru:** *"SQL Injection açığına karşı ne yaptınız?"*
  - **Cevap:** *"`AkademikDepo.cs` içinde hiçbir sorguda string birleştirme yapmadık, bütün değerleri `SqlParameter` ile gönderdik."*
- **Soru:** *"İki kişi aynı anda aynı öğrencinin notunu değiştirmeye çalışırsa ne olur?"*
  - **Cevap:** *"Veritabanında `Surum` (`rowversion`) sütunu tuttuk. İkinci kaydeden kişinin elindeki sürüm eskidiği için güncelleme sıfır satır etkiler ve sistem eski veriyi ezmeden listeyi yenilemesini ister."*
- **Soru:** *"Katalogdaki bir dersin kredisini sonradan değiştirebilir miyim?"*
  - **Cevap:** *"O derse henüz öğrenci kaydı yoksa değiştirilebilir; ama kayıt açıldıktan sonra eski transkriptler bozulmasın diye kredi/AKTS değişikliğine izin vermiyoruz."*
- **Soru:** *"Notu girilmiş öğrenciyi şubeden veya sistemden silebilir miyim?"*
  - **Cevap:** *"Hayır, veri bütünlüğü için engelledik. Notu olan kayıt şubeden çıkarılamaz; öğrenci veya ders silinmeye çalışıldığında da veritabanı ilişkisi bunu durdurur ve uyarı çıkar."*
