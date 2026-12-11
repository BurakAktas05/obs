// Programın ilk başladığı yer burasıdır. Windows Forms arayüzünü hazırlar ve AnaForm'u ekrana getirir.
using System;
using System.Windows.Forms;
using AOBS.Forms;

namespace AOBS
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // Butonların ve yazıların modern Windows görünümünde çizilmesini sağlar.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Ana pencereyi başlatır; kullanıcı bu pencereyi kapatana kadar program açık kalır.
            Application.Run(new AnaForm());
        }
    }
}
