using System;

namespace MacDesk.Services
{
    public static class TaskbarService
    {
        public static void SetHidden(bool hide)
        {
            SetShellWindowVisible("Shell_TrayWnd", hide);

            try
            {
                NativeMethods.EnumWindows((hwnd, lParam) =>
                {
                    try
                    {
                        var className = new System.Text.StringBuilder(64);
                        NativeMethods.GetClassName(hwnd, className, className.Capacity);
                        if (className.ToString() == "Shell_SecondaryTrayWnd")
                        {
                            NativeMethods.ShowWindow(hwnd, hide ? NativeMethods.SW_HIDE : NativeMethods.SW_SHOW);
                        }
                    }
                    catch
                    {
                    }

                    return true;
                }, IntPtr.Zero);
            }
            catch
            {
            }
        }

        private static void SetShellWindowVisible(string className, bool visible)
        {
            try
            {
                IntPtr taskbar = NativeMethods.FindWindow(className, null);
                if (taskbar != IntPtr.Zero)
                {
                    NativeMethods.ShowWindow(taskbar, visible ? NativeMethods.SW_HIDE : NativeMethods.SW_SHOW);
                }
            }
            catch
            {
            }
        }
    }
}
