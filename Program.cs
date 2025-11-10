
using SistemPubs.Vistas;
using System;
using System.Windows.Forms;

namespace SistemaPubs
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}