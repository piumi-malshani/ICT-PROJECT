using System;
using System.Windows.Forms;

namespace PROJECT1
{
    internal static class Program
    {
        // The application starts here.
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // The first window the user sees is the Login page.
            Application.Run(new LoginForm());
        }
    }
}
