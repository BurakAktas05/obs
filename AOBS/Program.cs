// Windows, düğme ve klavye olaylarını ana form kapanana kadar bu giriş noktasından dağıtır.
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
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new AnaForm());
        }
    }
}
