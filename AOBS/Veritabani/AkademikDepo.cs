// SQL bağlantısı her işlemde kısa süre açılır. Parametreler ve okuyucu burada yönetilir.
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using AOBS.Models;

namespace AOBS.Veritabani
{
    public sealed class AkademikDepo
    {
        public string Sunucu { get; }

        public AkademikDepo(string sunucu)
        {
            if (string.IsNullOrWhiteSpace(sunucu))
                throw new ArgumentException("SQL Server örnek adını girin.");
            Sunucu = sunucu.Trim();
        }

        private SqlConnection BaglantiAc(string katalog = "AOBS")
        {
            var ayar = new SqlConnectionStringBuilder
            {
                DataSource = Sunucu,
                InitialCatalog = katalog,
                IntegratedSecurity = true,
                ConnectTimeout = 6,
                ApplicationName = "AÖBS"
            };
            // Başlatıcı yalnızca seçilen Docker örneği için SQL hesabını bu sürece aktarır.
            // Diğer sunucular mevcut Windows kimlik doğrulamasını kullanır.
            if (string.Equals(Sunucu, Environment.GetEnvironmentVariable("AOBS_DOCKER_SERVER"), StringComparison.OrdinalIgnoreCase))
            {
                ayar.IntegratedSecurity = false;
                ayar.UserID = "sa";
                ayar.Password = Environment.GetEnvironmentVariable("AOBS_DOCKER_PASSWORD");
            }
            var baglanti = new SqlConnection(ayar.ConnectionString);
            try
            {
                baglanti.Open();
                return baglanti;
            }
            catch
            {
                baglanti.Dispose();
                throw;
            }
        }

        public void SemaDogrula()
        {
            using var baglanti = BaglantiAc();
            using var komut = new SqlCommand("SELECT Surum FROM dbo.AobsSema", baglanti);
            if (!Equals(komut.ExecuteScalar(), 1))
                throw new InvalidOperationException("AÖBS şema sürümü uyumsuz.");
        }

        public void Kur()
        {
            using (var ana = BaglantiAc("master"))
            using (var sorgu = new SqlCommand("SELECT DB_ID(N'AOBS')", ana))
            {
                if (sorgu.ExecuteScalar() == DBNull.Value)
                {
                    sorgu.CommandText = "CREATE DATABASE [AOBS]";
                    sorgu.ExecuteNonQuery();
                }
            }

            using var baglanti = BaglantiAc();
            using var islem = baglanti.BeginTransaction(IsolationLevel.Serializable);
            using var komut = new SqlCommand("SELECT OBJECT_ID(N'dbo.AobsSema', N'U')", baglanti, islem);
            if (komut.ExecuteScalar() == DBNull.Value)
            {
                komut.CommandText = "SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped=0";
                if ((int)komut.ExecuteScalar() != 0)
                    throw new InvalidOperationException("AOBS adı başka tablolar içeren bir veritabanında kullanılıyor. Ayrı bir SQL Server örneği seçin.");
                using var dosya = Assembly.GetExecutingAssembly().GetManifestResourceStream("AOBS.Sema.sql");
                using var okuyucu = new StreamReader(dosya);
                komut.CommandText = okuyucu.ReadToEnd();
                komut.ExecuteNonQuery();
            }

            islem.Commit();
            SemaDogrula();
        }

        private static SqlParameter P(string ad, object deger) => new SqlParameter(ad, deger ?? DBNull.Value);
        // Okuyucu satır satır ilerler. Dönüştürücü her satırı uygun C# modeline çevirir.
        private List<T> Oku<T>(string sql, Func<SqlDataReader, T> donustur, params SqlParameter[] alanlar)
        {
            using var baglanti = BaglantiAc();
            using var komut = new SqlCommand(sql, baglanti);
            komut.Parameters.AddRange(alanlar);
            using var okuyucu = komut.ExecuteReader();
            var sonuc = new List<T>();
            while (okuyucu.Read())
                sonuc.Add(donustur(okuyucu));
            return sonuc;
        }

        // Hiç satır etkilenmezse ekran eski bir kaydı düzenliyor olabilir; yenileme istenir.
        private void Yaz(string sql, params SqlParameter[] alanlar)
        {
            using var baglanti = BaglantiAc();
            using var komut = new SqlCommand(sql, baglanti);
            komut.Parameters.AddRange(alanlar);
            if (komut.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("Kayıt değişmiş, kullanımda veya artık mevcut değil. Listeyi yenileyin.");
        }

        public List<Ogrenci> Ogrenciler() => Oku("SELECT Id,Numara,AdSoyad,Program FROM dbo.Ogrenci ORDER BY Numara", r => new Ogrenci 
        {
            Id = r.GetInt32(0),
            Numara = r.GetString(1),
            AdSoyad = r.GetString(2),
            Program = r.GetString(3) 
        });
        public void OgrenciKaydet(Ogrenci o)
        {
            if (string.IsNullOrWhiteSpace(o.Numara) || string.IsNullOrWhiteSpace(o.AdSoyad) || string.IsNullOrWhiteSpace(o.Program))
                throw new ArgumentException("Numara, ad soyad ve program alanlarını doldurun.");
            Yaz(o.Id == 0 ? "INSERT dbo.Ogrenci(Numara,AdSoyad,Program) VALUES(@no,@ad,@program)" : "UPDATE dbo.Ogrenci SET Numara=@no, AdSoyad=@ad, Program=@program WHERE Id=@id", P("@no", o.Numara.Trim()), P("@ad", o.AdSoyad.Trim()), P("@program", o.Program.Trim()), P("@id", o.Id));
        }

        public void OgrenciSil(int id) => Yaz("DELETE dbo.Ogrenci WHERE Id=@id", P("@id", id));
        public List<Ders> Dersler() => Oku("SELECT Id,Kod,Ad,Kredi,Akts FROM dbo.Ders ORDER BY Kod", r => new Ders 
        {
            Id = r.GetInt32(0),
            Kod = r.GetString(1),
            Ad = r.GetString(2),
            Kredi = r.GetDecimal(3),
            Akts = r.GetDecimal(4) 
        });
        public void DersKaydet(Ders d)
        {
            if (string.IsNullOrWhiteSpace(d.Kod) || string.IsNullOrWhiteSpace(d.Ad) || d.Kredi <= 0 || d.Akts <= 0)
                throw new ArgumentException("Ders kodu, adı ve sıfırdan büyük kredi ile AKTS girin.");
            Yaz(d.Id == 0 ? "INSERT dbo.Ders(Kod,Ad,Kredi,Akts) VALUES(@kod,@ad,@kr,@ak)" : @"UPDATE dbo.Ders SET Kod=@kod,Ad=@ad,Kredi=@kr,Akts=@ak WHERE Id=@id AND
            ((Kredi=@kr AND Akts=@ak) OR NOT EXISTS(SELECT 1 FROM dbo.DersKaydi WHERE DersId=@id))", P("@kod", d.Kod.Trim()), P("@ad", d.Ad.Trim()), P("@kr", d.Kredi), P("@ak", d.Akts), P("@id", d.Id));
        }

        public void DersSil(int id) => Yaz("DELETE dbo.Ders WHERE Id=@id", P("@id", id));
        public List<AcilanDers> Subeler() => Oku(@"SELECT a.Id,a.Yil,a.Donem,a.Sube,d.Kod+' · '+d.Ad FROM dbo.AcilanDers a
        JOIN dbo.Ders d ON d.Id=a.DersId ORDER BY a.Yil DESC,a.Donem DESC,d.Kod,a.Sube", r => new AcilanDers 
        {
            Id = r.GetInt32(0),
            Yil = r.GetInt32(1),
            Donem = r.GetInt32(2),
            Sube = r.GetString(3),
            Ders = r.GetString(4) 
        });
        public int SubeAc(int ders, int yil, int donem, string sube)
        {
            if (string.IsNullOrWhiteSpace(sube))
                throw new ArgumentException("Şube adını girin.");
            return Oku("INSERT dbo.AcilanDers(DersId,Yil,Donem,Sube) OUTPUT INSERTED.Id VALUES(@d,@y,@t,@s)", r => r.GetInt32(0), P("@d", ders), P("@y", yil), P("@t", donem), P("@s", sube.Trim()))[0];
        }

        public void Kaydet(int ogrenci, int acilan) => Yaz(@"INSERT dbo.DersKaydi(OgrenciId,AcilanId,DersId,Yil,Donem)
        SELECT @o,Id,DersId,Yil,Donem FROM dbo.AcilanDers WHERE Id=@a", P("@o", ogrenci), P("@a", acilan));
        public void KaydiCikar(int id, byte[] surum) => Yaz("DELETE dbo.DersKaydi WHERE Id=@id AND Surum=@s AND Vize IS NULL AND Final IS NULL", P("@id", id), P("@s", surum));
        // Transkript için öğrencinin katıldığı şubelerdeki tüm sınıfı okur. Bağıl hesap bu gruba dayanır.
        public List<DersKaydi> Kayitlar(int? acilan = null, int? ogrenci = null) => Oku(@"SELECT k.Id,k.OgrenciId,k.DersId,k.AcilanId,k.Yil,k.Donem,
        d.Kod,d.Ad,d.Kredi,d.Akts,o.Numara+' · '+o.AdSoyad,k.Vize,k.Final,k.Surum
        FROM dbo.DersKaydi k JOIN dbo.Ders d ON d.Id=k.DersId JOIN dbo.Ogrenci o ON o.Id=k.OgrenciId
        WHERE (@a IS NULL OR k.AcilanId=@a) AND (@o IS NULL OR EXISTS
        (SELECT 1 FROM dbo.DersKaydi t WHERE t.AcilanId=k.AcilanId AND t.OgrenciId=@o))
        ORDER BY k.Yil,k.Donem,d.Kod,o.Numara", r => new DersKaydi 
        {
            Id = r.GetInt32(0),
            OgrenciId = r.GetInt32(1),
            DersId = r.GetInt32(2),
            AcilanId = r.GetInt32(3),
            Yil = r.GetInt32(4),
            Donem = r.GetInt32(5),
            Kod = r.GetString(6),
            Ad = r.GetString(7),
            Kredi = r.GetDecimal(8),
            Akts = r.GetDecimal(9),
            Ogrenci = r.GetString(10),
            Notlar = new SinavNotlari(r.IsDBNull(11) ? (decimal? )null : r.GetDecimal(11), r.IsDBNull(12) ? (decimal? )null : r.GetDecimal(12)),
            Surum = (byte[])r[13] 
        }, new SqlParameter("@a", SqlDbType.Int) { Value = (object)acilan ?? DBNull.Value }, new SqlParameter("@o", SqlDbType.Int) { Value = (object)ogrenci ?? DBNull.Value });
        // Satır sürümü son okumadan beri değişmişse güncelleme yapılmaz.
        public void NotKaydet(DersKaydi k, SinavNotlari notlar) => Yaz("UPDATE dbo.DersKaydi SET Vize=@v,Final=@f WHERE Id=@id AND Surum=@s", P("@v", notlar.Vize), P("@f", notlar.Final), P("@id", k.Id), P("@s", k.Surum));
        public KuralProfili ProfilOku()
        {
            var liste = Oku("SELECT Ad,VizeYuzdesi,FinalBaraji,EnAzKisi,GecmeKatsayisi,HedefKredi,HedefAkts,HedefGano,Olcek FROM dbo.KuralProfili WHERE Id=1", r => new KuralProfili 
            {
                Ad = r.GetString(0),
                VizeYuzdesi = r.GetDecimal(1),
                FinalBaraji = r.GetDecimal(2),
                EnAzKisi = r.GetInt32(3),
                GecmeKatsayisi = r.GetDecimal(4),
                HedefKredi = r.GetDecimal(5),
                HedefAkts = r.GetDecimal(6),
                HedefGano = r.GetDecimal(7),
                Olcek = r.GetString(8) 
            });
            if (liste.Count == 0)
                return null;
            Services.KuralServisi.Dogrula(liste[0]);
            return liste[0];
        }

        public void ProfilKaydet(KuralProfili p)
        {
            Services.KuralServisi.Dogrula(p);
            Yaz(@"MERGE dbo.KuralProfili WITH(HOLDLOCK) AS t USING (SELECT 1 AS Id) AS s ON s.Id=t.Id
        WHEN MATCHED THEN UPDATE SET Ad=@ad,VizeYuzdesi=@v,FinalBaraji=@f,EnAzKisi=@n,GecmeKatsayisi=@g,HedefKredi=@k,HedefAkts=@a,HedefGano=@h,Olcek=@ol
        WHEN NOT MATCHED THEN INSERT(Id,Ad,VizeYuzdesi,FinalBaraji,EnAzKisi,GecmeKatsayisi,HedefKredi,HedefAkts,HedefGano,Olcek)
        VALUES(1,@ad,@v,@f,@n,@g,@k,@a,@h,@ol);", P("@ad", p.Ad.Trim()), P("@v", p.VizeYuzdesi), P("@f", p.FinalBaraji), P("@n", p.EnAzKisi), P("@g", p.GecmeKatsayisi), P("@k", p.HedefKredi), P("@a", p.HedefAkts), P("@h", p.HedefGano), P("@ol", p.Olcek));
        }
    }
}
