using System;
using System.Linq;

namespace MacDesk.Services
{
    public static class WindowActions
    {
        public static void Toggle(AppWindowInfo app)
        {
            try
            {
                IntPtr target = app.Windows.FirstOrDefault(hwnd => !NativeMethods.IsIconic(hwnd));
                if (target == IntPtr.Zero)
                {
                    target = app.Windows[0];
                }

                if (NativeMethods.IsIconic(target))
                {
                    NativeMethods.ShowWindow(target, NativeMethods.SW_RESTORE);
                    NativeMethods.SetForegroundWindow(target);
                }
                else if (NativeMethods.GetForegroundWindow() == target)
                {
                    NativeMethods.ShowWindow(target, NativeMethods.SW_MINIMIZE);
                }
                else
                {
                    NativeMethods.SetForegroundWindow(target);
                }
            }
            catch
            {
            }
        }

        public static void MinimizeAll(AppWindowInfo app)
        {
            foreach (var hwnd in app.Windows)
            {
                try
                {
                    NativeMethods.ShowWindow(hwnd, NativeMethods.SW_MINIMIZE);
                }
                catch
                {
                }
            }
        }

        public static void RestoreAll(AppWindowInfo app)
        {
            foreach (var hwnd in app.Windows)
            {
                try
                {
                    NativeMethods.ShowWindow(hwnd, NativeMethods.SW_RESTORE);
                }
                catch
                {
                }
            }
        }

        public static void CloseAll(AppWindowInfo app)
        {
            foreach (var hwnd in app.Windows)
            {
                try
                {
                    NativeMethods.PostMessage(hwnd, NativeMethods.WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                }
                catch
                {
                }
            }
        }
    }
}
