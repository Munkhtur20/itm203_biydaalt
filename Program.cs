using System;
using System.Windows.Forms;
using FitnessClub.Forms;

namespace FitnessClub
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
