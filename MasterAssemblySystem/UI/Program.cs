using System;
using System.Windows.Forms;
using MasterAssemblySystem.UI.Forms;

namespace MasterAssemblySystem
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
