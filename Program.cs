using System;
using System.Windows.Forms;
using CRM_FixBro.Forms;

namespace CRM_FixBro
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
