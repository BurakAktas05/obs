# AÖBS · Teknik Rehber ve Kod Haritası

Bu rehber, projenin içinde hangi dosyanın ne işe yaradığını ve not/transkript hesaplamalarının arka planda nasıl çalıştığını sade bir dille özetler. Sunumdan önce projeye hızlıca göz gezdirmek için birebirdir.

---

## 1. Uygulamayı Hızlıca Tanıma

1. `AOBS.sln` dosyasını Visual Studio'da açıp **F5**'e bastığında uygulama başlar. (Proje `.NET Framework 4.7.2` ve klasik Windows Forms kullanır.)
2. İlk kez incelemek için ana ekrandaki **Örnek transkripti incele** düğmesine basabilirsin. Bu ekran gerçek veritabanına dokunmadan bellek üzerindeki kurmaca bir öğrenci dosyasını (`Ekin Aras`) gerçek hesaplama servislerinden geçirip gösterir.
3. Gerçek ve kalıcı kayıtlarla çalışmak için iki hazır yolun var:
   - **Docker kullanıyorsan:** PowerShell'de `.\SunumuBaslat.ps1` çalıştır, ardından uygulamada **Veritabanı bağlantısı → Bağlan** de.
   - **LocalDB / SQL Express kullanıyorsan:** PowerShell'de `.\YerelOrnekVeriYukle.ps1` çalıştır, ardından uygulamada **Veritabanı bağlantısı → Bağlan** de (`(localdb)\MSSQLLocalDB`).
   - **Boş bir SQL Server'a sıfırdan kurmak istersen:** **Veritabanı bağlantısı → İlk kurulumu yap** düğmesi `AOBS` veritabanını ve tablolarını otomatik oluşturur.
4. Tasarımı görmek veya değiştirmek için Çözüm Gezgini'nden **Forms → AnaForm.cs** üzerine çift tıklayarak Visual Studio Designer'ı açabilirsin.

---

## 2. Hesaplama Mantığı Neden Böyle Tasarlandı?

Sunumda hoca "Bu sayı nasıl çıktı?" diye sorduğunda rahatça açıklayabilmen için kurallar şunlardır:

- **Ağırlıklı Başarı Puanı:** $\text{Başarı} = (\text{Vize} \times \text{Vize Yüzdesi} + \text{Final} \times (100 - \text{Vize Yüzdesi})) / 100$. Yüzdeler otomatik 100'e bölünür ve eşik kontrollerinde yuvarlanmamış gerçek değer kullanılır.
- **Boş Final ile Sıfır Final Farkı:** C# tarafında notlar `decimal?` (nullable) tutulur. Final kutusu boş bırakılırsa değer `null` olur, başarı puanı hesaplanmaz ve ders *"Sınav notu bekleniyor"* olarak kalır. `0` girilirse öğrenci sınava girmiş ve `0` almış sayılır; hesaba katılır ve barajdan FF olur.
- **Bağıl Değerlendirme ve Sınıf Arkadaşları:** Bir öğrencinin harf notu sadece kendi notuna değil, aynı açılan şubedeki (`AcilanId`) vize ve finali tam girilmiş diğer öğrencilere de bağlıdır. Final barajının altında kalan öğrenci de sınıfın genel ortalamasına ve standart sapmasına dahil edilir, ancak kendi harfi belirlenirken önce `FinalBarajiKurali` çalıştığı için FF alır.
- **Küçük Sınıf veya Sıfır Standart Sapma:** Şubedeki tamamlanmış not sayısı profildeki `EnAzKisi` değerinden küçükse ya da herkes aynı puanı aldığı için standart sapma ($\sigma$) `0` çıkarsa, sıfıra bölme hatası olmaması için sistem otomatik olarak **mutlak harf ölçeğine** geçer. Aksi halde $z = (\text{puan} - \text{sınıf ortalaması}) / \sigma$ formülüyle bağıl harf verilir.
- **DANO, GANO ve Ders Tekrarı:**
  - **DANO (Dönem Ortalaması):** İlgili dönemdeki tamamlanmış tüm derslerin `(katsayı × yerel kredi)` toplamının o dönemki tamamlanmış yerel krediye bölünmesiyle bulunur.
  - **GANO (Genel Ortalama):** Öğrenci aynı dersi birden fazla kez aldıysa yalnızca **son tamamlanan denemesi** hesaba girer.
  - **Kazanılan Kredi ve AKTS:** Yalnızca geçme katsayısını (`GecmeKatsayisi`) sağlayan son denemeler toplanır; tekrar edilen bir dersin kredisi iki kez sayılmaz.
- **Mezuniyet Kontrolü ve Gerçek Yönetmelik:** Ekran; kazanılmış yerel kredi, kazanılmış AKTS ve GANO hedeflerini profil üzerinden ayrı ayrı kontrol eder. Gerçek bir üniversiteye ait uydurma katsayılar koyulmamıştır; örnek profil bilerek *"Sunum deneyi (kurmaca)"* olarak adlandırılmıştır. Gerçek kurum için profil ekranından onaylı yönetmelik değerleri girilebilir.

---

## 3. Hangi Dosya Ne İş Yapar?

Her form iki `partial` dosyadan oluşur: `*.Designer.cs` görsel kontrollerin yerini/rengini tanımlar (Visual Studio Designer burayı yönetir), `*.cs` ise düğmelere basıldığında çalışacak kodları içerir.

| Dosya / Klasör | Görevi (Sade Anlatım) |
|---|---|
| `AOBS.sln`, `AOBS/AOBS.csproj` | Visual Studio çözüm ve proje ayarları (.NET Framework 4.7.2 ve gömülü SQL şeması). |
| `AOBS/Program.cs` | Uygulamanın başlangıç noktası (`Main`); Windows olay döngüsünü ve `AnaForm`'u başlatır. |
| `Models/AkademikModeller.cs` | `Ogrenci`, `Ders`, `AcilanDers`, `SinavNotlari`, `DersKaydi`, `KuralProfili`, `NotSonucu` sınıfları. |
| `Forms/AnaForm.cs` | Ana kontrol paneli; SQL bağlantısını tutar ve diğer tüm formları açar. |
| `Forms/BaglantiFormu.cs` | SQL Server örneğine bağlanır, şemayı doğrular veya ilk kurulumu yapar. |
| `Forms/OgrenciFormu.cs` | Öğrenci kartı ekleme, düzenleme, silme ve anlık arama ekranı. |
| `Forms/DersFormu.cs` | Katalog dersi (kod, ad, yerel kredi, AKTS) ekleme, düzenleme ve silme ekranı. |
| `Forms/DersKayitFormu.cs` | Dönem/yıl bazlı şube açma ve şubeye öğrenci kaydetme/çıkarma ekranı. |
| `Forms/NotGirisFormu.cs` | Şube not defteri; vize/final girişi, anlık başarı/harf/gerekçe hesaplama ve `rowversion` kontrolü. |
| `Forms/KuralFormu.cs` | Vize ağırlığı, final barajı, harf ölçeği ve mezuniyet hedeflerini ayarlama ekranı. |
| `Forms/TranskriptFormu.cs` | Öğrenci karnesi; DANO/GANO, mezuniyet kontrolü, hesap izi, **Final Provası** ve `.txt` çıktısı. |
| `Forms/Ekran.cs` | Tüm formların ortak kullandığı `async/await` hata yakalama, onay kutusu ve tablo doldurma yardımcısı. |
| `Services/KuralServisi.cs` | Metin olarak girilen harf ölçeğini ayrıştırır, sıralamayı ve sayısal sınırları doğrular. |
| `Services/DegerlendirmeServisi.cs` | `DegerlendirmeKurali`, `FinalBarajiKurali`, `SinifOlcegiKurali` sınıflarını barındıran hesap motoru. |
| `Services/TranskriptServisi.cs` | Dönem ayırma, ders tekrarı ayıklama, DANO/GANO ve kredi/AKTS hesaplamaları. |
| `Services/OrnekDosyaServisi.cs` | Veritabanı olmadan sunum yapılabilmesi için bellek içi kurmaca öğrenci dosyasını sağlar. |
| `Veritabani/01_TablolariOlustur.sql` | Tabloları, dış anahtarları, benzersizlik (`UNIQUE`) ve aralık (`CHECK`) kurallarını kurar. |
| `Veritabani/02_OrnekVeri.sql` | LocalDB / SQL Express / SSMS için hazır sunum verilerini yükleyen SQL betiği. |
| `Veritabani/AkademikDepo.cs` | ADO.NET ile SQL bağlantısını açar, `SqlParameter` ile güvenli sorgu çalıştırır ve nesneleri doldurur. |
| `compose.yaml`, `docker/*`, `SunumuBaslat.ps1` | Docker SQL Server 2022 kurulumu ve tek komutluk başlatıcı. |
| `YerelOrnekVeriYukle.ps1` | Docker olmadan LocalDB / SQL Express üzerine hazır sunum veritabanını yükleyen betik. |
