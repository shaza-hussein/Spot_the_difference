//Program.cs

using System;
using System.Windows.Forms;

namespace Spot_the_difference
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SpotTheDifferenceApp.MainForm());
        }
    }
}
