using System;
using System.Runtime.InteropServices;

namespace MacDesk.Services
{
    public static class AppBarService
    {
        public const uint CallbackMessage = 0x8001;

        private static IntPtr _hwnd;
        private static bool _registered;

        public static void Register(IntPtr hwnd)
        {
            if (_registered || hwnd == IntPtr.Zero)
            {
                return;
            }

            try
            {
                _hwnd = hwnd;
                var data = NewData();
                data.uCallbackMessage = CallbackMessage;
                NativeMethods.SHAppBarMessage(NativeMethods.ABM_NEW, ref data);
                _registered = true;
                ClaimPosition();
            }
            catch
            {
                _registered = false;
            }
        }

        public static void Unregister()
        {
            if (!_registered)
            {
                return;
            }

            try
            {
                var data = NewData();
                NativeMethods.SHAppBarMessage(NativeMethods.ABM_REMOVE, ref data);
            }
            catch
            {
            }

            _registered = false;
        }

        public static void ClaimPosition()
        {
            if (!_registered)
            {
                return;
            }

            try
            {
                var data = NewData();
                data.uEdge = NativeMethods.ABE_TOP;
                data.rc = GetTopStripRect();
                NativeMethods.SHAppBarMessage(NativeMethods.ABM_QUERYPOS, ref data);
                data.rc.Top = 0;
                NativeMethods.SHAppBarMessage(NativeMethods.ABM_SETPOS, ref data);
            }
            catch
            {
            }
        }

        private static NativeMethods.APPBARDATA NewData()
        {
            return new NativeMethods.APPBARDATA
            {
                cbSize = Marshal.SizeOf<NativeMethods.APPBARDATA>(),
                hWnd = _hwnd
            };
        }

        private static NativeMethods.RECT GetTopStripRect()
        {
            if (NativeMethods.GetWindowRect(_hwnd, out var windowRect))
            {
                return new NativeMethods.RECT
                {
                    Left = 0,
                    Top = 0,
                    Right = Math.Max(windowRect.Right - windowRect.Left, 1),
                    Bottom = Math.Max(windowRect.Bottom - windowRect.Top, 1)
                };
            }

            return new NativeMethods.RECT
            {
                Left = 0,
                Top = 0,
                Right = 1920,
                Bottom = 30
            };
        }
    }
}
