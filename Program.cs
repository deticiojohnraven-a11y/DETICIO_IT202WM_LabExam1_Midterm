using System;
using System.Windows.Forms;

namespace DETICIO_IT202WM_LabExam1_Midterm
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
