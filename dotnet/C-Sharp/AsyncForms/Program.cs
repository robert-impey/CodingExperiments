using System;
using Gtk;

namespace AsyncForms
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.Init("AsyncForms", ref args);

            var urlFetcher = new UrlFetcher();
            urlFetcher.ShowAll();
            Application.Run();
        }
    }
}
