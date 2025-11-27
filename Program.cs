using System;
using System.Windows.Forms;

namespace AcademiaDoZe
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmMatricula());
        }
    }
}
