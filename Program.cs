using System;
using System.Windows.Forms;
using ContactManagementSystem.Forms;

namespace ContactManagementSystem
{
    static class Program
    {
        /// <summary>
        /// Application entry point. Shows login first (same flow as sample IMS project).
        /// </summary>
        [STAThread]
        static void Main()
        {
            SQLitePCL.Batteries.Init();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Database.DatabaseSetup.Initialize();

            Application.Run(new LoginForm());
        }
    }
}
