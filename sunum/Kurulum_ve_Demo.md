# Kendi Bilgisayarında Kurulum ve Demo Akışı

Bu dosya projeyi kendi bilgisayarında çalıştırmak ve sunumda sırasıyla neler göstereceğini takip etmek için hazırlanmış kısa notlardır.

## 1. Gereksinimler

- Git
- Visual Studio 2022 veya üzeri (kurulumda `.NET masaüstü geliştirme` iş yükü ve `.NET Framework 4.7.2 hedefleme paketi` seçili olmalı)
- Docker Desktop (Linux containers modunda) veya Docker yoksa Visual Studio ile gelen SQL Server LocalDB

## 2. Projeyi İndirme ve Başlatma

PowerShell açıp projeyi indirin:

```powershell
git clone https://github.com/BurakAktas05/obs.git
cd obs
```

Eğer PowerShell betik çalıştırmaya izin vermezse aynı pencerede önce şunu yazın:

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
```

**Seçenek A — Docker ile (Hazır DB + Otomatik Derleme):**
1. Docker Desktop'ı açın ve hazır olmasını bekleyin.
2. `.\SunumuBaslat.ps1` komutunu çalıştırın.
3. Program açılınca **Veritabanı bağlantısı → Bağlan** tıklayın.
4. Pratik yaparken notları değiştirirseniz ilk temiz haline dönmek için:
   ```powershell
   docker compose down -v
   .\SunumuBaslat.ps1
   ```

**Seçenek B — Docker Olmadan LocalDB ile (Hazır DB):**
1. `.\YerelOrnekVeriYukle.ps1` komutunu çalıştırın. (SQL Express için `-Sunucu ".\SQLEXPRESS"` ekleyin.)
2. `AOBS.sln` dosyasını Visual Studio'da açıp **F5**'e basın.
3. **Veritabanı bağlantısı → Bağlan** tıklayın (`(localdb)\MSSQLLocalDB` dolu gelir).

**Seçenek C — Veritabanı Olmadan:**
Ana ekranda sağ alttaki **Örnek transkripti incele** butonuna basın.

## 3. Hazır Veritabanındaki Örnek Veriler

Sistem kurulduğunda 3 öğrenci (`OR-001 Ekin Aras`, `OR-002 Deniz Ural`, `OR-003 İpek Tan`), 3 ders (`YZ201`, `YZ203`, `YZ206`), 4 şube ve `Sunum deneyi (kurmaca)` kural profili (%40 vize / %60 final, final barajı 45, bağıl için en az 3 kişi, geçme katsayısı 1,00, hedefler: 6 kredi, 10 AKTS, 2,00 GANO) hazır gelir.

Ekin Aras'ın (`OR-001`) dersleri ve ekranda görünecek sonuçları:
- **2026–2027 Güz · YZ201:** Vize 90, Final 40 → Başarı 60 → Final barajı 45 altında olduğu için **FF** (0). (Tekrar alındığı için GANO'da "Önceki deneme" yazar.)
- **2026–2027 Güz · YZ203:** Vize 70, Final 80 → Başarı 76 → Sınıfta 1/3 tam not olduğu için mutlak ölçek → **BB** (3).
- **2026–2027 Bahar · YZ201 (Tekrar):** Vize 84, Final 88 → Başarı 86,4 → 3 öğrencili sınıfta bağıl değerlendirme (ort=70,67, σ=11,8, z=1,33) → **AA** (4).
- **2026–2027 Bahar · YZ206:** Vize 74, Final boş → Sınav notu bekleniyor.
- **Ortalamalar:** Güz DANO = `1,50`, Bahar DANO = `4,00`, GANO = `3,50`, Kazanılan Kredi = `6`, Kazanılan AKTS = `10`, Mezuniyet koşulları sağlanmış görünür.

## 4. Sunumda Gösterilecek Adımlar (5 Dakika)

1. **Bağlantı:** Uygulamayı açıp **Veritabanı bağlantısı → Bağlan** ile bağlanın. Bağlantı yokken işlem butonlarının kilitli olduğunu gösterin.
2. **Öğrenci / Ders / Kayıt:**
   - **Öğrenci kartları**'nda arama kutusunu gösterin. Aynı numarayı (`OR-001`) tekrar kaydetmeye çalışıp SQL `UNIQUE` hatasının yakalandığını gösterin.
   - **Dönem, şube ve ders kaydı**'nda `YZ201`'in Güz ve Bahar'da ayrı şubeler olarak açıldığını gösterin.
3. **Kural Profili ve Not Girişi:**
   - **Kural profili**'ni açıp ağırlık, baraj ve harf ölçeğinin profil üzerinden değiştirilebildiğini gösterin (sabit bir üniversite yönetmeliği uydurulmadığını belirtin).
   - **Şube not defteri**'nde Güz `YZ201` (barajdan FF) ve Bahar `YZ201` (3 kişilik sınıfta bağıl AA) satırlarını gösterin.
   - Bir öğrencinin final kutusuna `120` yazıp **Notları kaydet** diyerek `0–100` doğrulamasını gösterin (kaydetmeden çıkın).
4. **Transkript ve Final Provası:**
   - **Transkript ve mezuniyet** ekranında Güz/Bahar DANO, GANO (`3,50`), tekrar ders işareti ve alt taraftaki 3 mezuniyet şartını gösterin.
   - Bahar `YZ201` satırını seçip deneme finaline `40` yazın ve **Final provası yap** butonuna basın (`AA → FF`, `GANO 3,50 → 1,50` olur ama tablodaki gerçek final 88 kalır).
   - İsterseniz **Transkripti kaydet** ile `.txt` çıktısını alın.
5. **Kod ve Designer:**
   - Visual Studio'da `Models/AkademikModeller.cs` (`SinavNotlari`) ve `Services/DegerlendirmeServisi.cs` (`DegerlendirmeKurali`) dosyalarını gösterin.
   - `Forms/AnaForm.cs` dosyasını çift tıklayıp Windows Forms Designer görünümünü açın.
