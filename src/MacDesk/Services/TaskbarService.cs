using System;
using System.Runtime.InteropServices;

namespace MacDesk.Services
{
    public static class TaskbarService
    {
        public static void SetAutoHide(bool enable)
        {
            try
            {
                var data = new NativeMethods.APPBARDATA
                {
                    cbSize = Marshal.SizeOf<NativeMethods.APPBARDATA>(),
                    lParam = enable ? NativeMethods.ABS_AUTOHIDE : NativeMethods.ABS_ALWAYSONTOP
                };
                NativeMethods.SHAppBarMessage(NativeMethods.ABM_SETSTATE, ref data);
            }
            catch
            {
            }
        }
    }
}
