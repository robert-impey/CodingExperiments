using System;
using System.Windows.Forms;

namespace AsyncForms
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Initialize and run a new UrlFetcher() instance
            var urlFetcher = new UrlFetcher();
            Application.Run(urlFetcher);
        }
    }
}
