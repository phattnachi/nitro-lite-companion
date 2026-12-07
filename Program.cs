using System;
using System.Threading;
using System.Windows;

namespace NitroLiteCompanion
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            bool startMinimized = false;
            if (args != null)
            {
                foreach (string a in args)
                {
                    if (string.Equals(a, "--minimized", StringComparison.OrdinalIgnoreCase))
                    {
                        startMinimized = true;
                    }
                }
            }

            bool createdNew;
            using (Mutex mutex = new Mutex(true, @"Global\NitroLiteCompanionSingleInstanceMutex", out createdNew))
            {
                if (!createdNew) return;

                Application app = new Application();
                app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
                MainWindow win = new MainWindow(startMinimized);
                if (!startMinimized)
                {
                    win.Show();
                }
                app.Run();
            }
        }
    }
}
