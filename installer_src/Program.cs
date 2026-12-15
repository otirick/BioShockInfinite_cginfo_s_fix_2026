using System;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("BioShock Infinite CGInfo Localization Installer")]
[assembly: AssemblyDescription("Установщик русификатора CGInfo для BioShock Infinite (обновлён для Steam 2026 + Burial at Sea Ep.2)")]
[assembly: AssemblyCompany("CGInfo / Community Fix 2026")]
[assembly: AssemblyProduct("BioShock Infinite Rusifier (CGInfo)")]
[assembly: AssemblyVersion("3.2.0.0")]
[assembly: AssemblyFileVersion("3.2.0.0")]

namespace bsi_installer
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
