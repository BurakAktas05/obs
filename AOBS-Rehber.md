# AÖBS · Kayıt masasından transkripte

## Çalıştırma

1. AOBS.sln dosyasını Visual Studio’da açıp F5’e bas. Proje .NET Framework 4.7.2 ve Windows Forms kullanır. Kurulum bileşenleri .NET masaüstü geliştirme ve 4.7.2 hedefleme paketidir.
2. İlk incelemede **Örnek transkripti incele** düğmesini seç. Kurmaca öğrenci dosyası, asıl transkript ekranını ve hesaplama servislerini kullanır.
3. Kalıcı kayıtlar için ana ekranda **Veritabanı bağlantısı** düğmesine bas. Kurulu SQL Server örneğini gir. LocalDB için örnek ad `(localdb)\MSSQLLocalDB`, SQL Express için örnek ad `.\SQLEXPRESS`. Sunucu adı kurulumuna bağlıdır. Uygulama Windows kimlik doğrulaması kullanır.
4. İlk kullanımda **İlk kurulumu yap** seçeneği, yetkili Windows hesabıyla AOBS veritabanını ve ilişkili tabloları kurar. Sonraki oturumlarda **Bağlan** ile şema sürümü doğrulanır.
5. Görsel düzeni değiştirmek için Çözüm Gezgini’nde **Forms → AnaForm.cs → Tasarımcıyı Görüntüle** seç. Bir etiketi seçip Properties penceresindeki Text özelliğini değiştir.

## Üç dakikalık sunum

| Ekranda yapacağın işlem | Açıklayabileceğin sonuç |
|---|---|
| Örnek öğrenci dosyasını açıp güz dönemindeki YZ201 satırını seç. | Vize 90, final 40. Kurmaca profilin %40 / %60 ağırlıklarıyla başarı puanı 60. Final 45 barajının altında kaldığından FF. İlk deneme güz DANO’suna girer. |
| Bahardaki YZ201 satırını seç. | Vize 84 ve final 88 ile başarı puanı 86,4. Sınıfta üç tam not var. Ekran sınıf ortalamasını, standart sapmayı, z puanını ve AA sonucunu gösterir. |
| **Deneme final notu** alanına 40 yazıp **Final provası yap** düğmesine bas. | Tekrar dersinin harfi AA’dan FF’ye, GANO 3,50’den 1,50’ye iner. Prova sınıfı da yeniden hesaplar. Kayıtlı sonuç ve dışa aktarılan transkript asıl notlara dayanır. |
| Üstteki özeti ve dönem satırlarını göster. | Asıl dosyada güz DANO’su 1,50, bahar DANO’su 4,00 ve GANO 3,50. Tamamlanan son denemeler 6 yerel kredi ve 10 AKTS kazandırır. Finali beklenen dersin harfi boştur. |
| **Transkripti kaydet** düğmesini seç. | Öğrenci, dönemler, sınavlar, harfler, hesap gerekçeleri ve üç mezuniyet koşulu okunabilir bir metin belgesine yazılır. |

## Kendi verinle deneme

Öğrenci kartları ekranında bir öğrenci ekle. Ders kataloğunda bir ders oluştur ve pozitif yerel kredi ile AKTS gir. **Dönem, şube ve ders kaydı** ekranında önce dersi aç, sonra öğrenciyi şubeye kaydet. Aynı öğrenciyi aynı dersin aynı dönemine tekrar eklemeyi denediğinde veritabanındaki benzersizlik kuralı devreye girer.

**Kural profili** ekranında onaylanmış ders yönergesine uygun değerler gir veya sunum için açıkça etiketlenmiş kurmaca örneği yükle. Kaydedilen profil bütün dönemlere uygulanır. Vize ve finali **Şube not defteri** ekranından kaydet. Aynı öğrencinin **Transkript ve mezuniyet** ekranını aç. Boş final, 0 final, baraja eşit final ve iki şubede aynı ders için mükerrer kayıt iyi sınama örnekleridir.

### Hesaplama tercihleri

- Ağırlıklı puan, vize × vize ağırlığı + final × final ağırlığıdır. Yüzdeler önce 100’e bölünür. Eşik karşılaştırmalarında yuvarlanmamış puan kullanılır.
- Bağıl değerlendirme aynı açılan dersteki vize ve finali girilmiş öğrenciler üzerinden yapılır. Final barajının altında olanlar da sınıf istatistiğinde yer alır. Her öğrencinin kendi harfi belirlenirken önce final barajı kontrol edilir.
- Yeterli sayıda not ve pozitif standart sapma varsa z = (puan − sınıf ortalaması) / sınıf standart sapması. Standart sapmada tam sınıf sayısı kullanılır. Küçük sınıfta veya eşit puanlarda mutlak harf ölçeği uygulanır.
- DANO ilgili dönemin tamamlanan dersleri üzerinden hesaplanır. GANO, ders başına son tamamlanan denemeyi kullanır. Her ikisinde de katsayılar yerel kredi ile ağırlıklandırılır. Kazanılmış kredi ve AKTS için profilin geçme katsayısı aranır.
- Mezuniyet ekranı yerel kredi, AKTS ve GANO hedeflerini ayrı ayrı denetler. Bekleyen notlar ayrıca gösterilir. Zorunlu ders, staj ve kuruma özgü diğer mezuniyet süreçlerinin tanımlanması ayrı bir yönetmelik gerektirir.
- Örnek profilin adı ve sayıları kurmacadır. Gerçek kurum için hem sayısal sınırların hem de kullanılan değerlendirme yönteminin yönergeyle uyumu kontrol edilmelidir.

## Dosyalar ve izlenecek kod

Her form iki parçadan oluşur. Örneğin **NotGirisFormu.Designer.cs** düğmeyi ve tabloyu yerleştirir, **NotGirisFormu.cs** ise düğmeye basıldığında hangi işlemin yapılacağını belirler. İki dosyadaki `partial` ifadesi parçaları tek sınıf olarak birleştirir.

| Dosya | Görevi |
|---|---|
| AOBS.sln, AOBS/AOBS.csproj | İlki Visual Studio çözümünü açar. İkincisi hedef framework’ü, derlenecek dosyaları ve uygulamaya gömülecek SQL şemasını tanımlar. |
| Program.cs | Ana formu başlatır ve Windows’un tıklama gibi olaylarını işlemesini sağlar. |
| Models/AkademikModeller.cs | Öğrenci, katalog dersi, açılan şube, ders kaydı, sınav notları ve kural profilini tanımlar. |
| Forms/AnaForm.cs, BaglantiFormu.cs | Kayıt masası, örnek dosya ve SQL Server bağlantısı. |
| Forms/OgrenciFormu.cs, DersFormu.cs | Arama, yeni kart, düzenleme ve silme işlemleri. |
| Forms/DersKayitFormu.cs, NotGirisFormu.cs | Dönemde şube açma, öğrenci kaydetme ve sınav notlarını girme. Aynı notu iki pencerede düzenlemeye karşı satır sürümü denetlenir. |
| Forms/KuralFormu.cs, TranskriptFormu.cs | Kural düzenleme, transkript, harfin gerekçesi, final provası ve dosyaya aktarma. |
| Forms/Ekran.cs | Formların ortak seçim, hata bildirimi ve işlem sırasında çift tıklamayı önleme davranışı. |
| Services/KuralServisi.cs | Harf ölçeğini okur. Katsayıları, sıralamayı, hedefleri ve sınırları doğrular. |
| Services/DegerlendirmeServisi.cs | Aynı şube içindeki istatistikleri bir kez hesaplar. Her öğrencinin barajını ve harf notunu değerlendirir. |
| Services/TranskriptServisi.cs | Dersleri dönemlere ayırır, tekrarları işler, DANO/GANO ve kazanılan kredileri hesaplar. |
| Services/OrnekDosyaServisi.cs | Sunumda incelenen öğrenciyi ve bağıl hesabın ihtiyaç duyduğu sınıf arkadaşlarının kurmaca notlarını sağlar. |
| Veritabani/01_TablolariOlustur.sql | Tabloları, dış anahtarları, benzersizlik ve aralık kontrollerini kurar. |
| Veritabani/AkademikDepo.cs | ADO.NET bağlantısını açar, girdileri SQL parametreleriyle iletir ve gelen satırları C# nesnelerine çevirir. |

## NTP’yi tek bir not üzerinden anlat

**Kapsülleme.** `SinavNotlari` vizeyi ve finali oluşturulurken doğrular. Bu özellikler yalnızca okunabilir. Yeni not girişi için geçerli yeni bir nesne gerekir.

**Soyutlama ve kalıtım.** `DegerlendirmeKurali` ortak `Uygula` işlemini tanımlar. `FinalBarajiKurali` ve `SinifOlcegiKurali` bu sınıftan türeyip kendi hesabını yazar.

**Çok biçimlilik.** Servis, aynı `Uygula` çağrısını sıradaki kural nesnesine gönderir. Final barajı sonucu belirlerse işlem o öğrenci için tamamlanır. Diğer öğrencilerde sonraki kural harfi hesaplar.
