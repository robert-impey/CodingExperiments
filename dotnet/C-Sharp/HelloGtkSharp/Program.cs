using System;
using Gtk;

namespace HelloGtkSharp
{
    class MainClass
    {
        static void Main(string[] args)
        {
            Application.Init("HelloGtkSharp", ref args);
            var win = new MainWindow();
            win.Show();
            Application.Run();
        }
    }
}
