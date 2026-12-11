// Bütün formlar kullanıcı seçimini, işlem sırasında beklemeyi ve hata bildirimini burada paylaşır.
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOBS.Forms
{
    internal static class Ekran
    {
        // Bekleme sırasında ikinci tıklamayı engelle; hata olsa da finally ile formu tekrar kullanıma aç.
        public static async Task Calistir(Form form, Func<Task> islem)
        {
            if (!form.Enabled)
                return;
            form.Enabled = false;
            form.UseWaitCursor = true;
            try
            {
                await islem();
            }
            catch (Exception hata)
            {
                var sql = hata as SqlException;
                string mesaj = hata.Message;
                if (sql != null)
                {
                    if (sql.Number == 2601 || sql.Number == 2627)
                        mesaj = "Bu numara, kod, şube veya dönem kaydı zaten var.";
                    else if (sql.Number == 547)
                        mesaj = "Bu işlem ilişkili kayıtları veya veri kurallarını etkiliyor. Önce kayıtları kontrol edin.";
                    else
                        mesaj = "SQL Server işlemi tamamlanamadı. Örnek adını, Windows hesabının erişimini ve şema kurulumunu kontrol edin.\n\n" + sql.Message;
                }

                MessageBox.Show(form, mesaj, "AÖBS · İşlem bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                if (!form.IsDisposed)
                {
                    form.UseWaitCursor = false;
                    form.Enabled = true;
                }
            }
        }

        public static bool Onay(Form form, string soru) => MessageBox.Show(form, soru, "AÖBS", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        public static T Sec<T>(ComboBox kutu)
            where T : class => kutu.SelectedItem as T ?? throw new InvalidOperationException("Önce listeden bir kayıt seçin.");
        public static bool Eslesir(string arama, params string[] alanlar) => alanlar.Any(a => a.IndexOf(arama.Trim(), StringComparison.CurrentCultureIgnoreCase) >= 0);
        public static void Tablo<T>(DataGridView tablo, List<T> veri)
        {
            tablo.DataSource = veri;
            if (tablo.Columns.Contains("Id"))
                tablo.Columns["Id"].Visible = false;
            tablo.ClearSelection();
        }

        public static int SeciliId(DataGridView tablo)
        {
            if (tablo.SelectedRows.Count == 0)
                throw new InvalidOperationException("Listeden bir satır seçin.");
            return Convert.ToInt32(tablo.SelectedRows[0].Cells["Id"].Value);
        }
    }
}
