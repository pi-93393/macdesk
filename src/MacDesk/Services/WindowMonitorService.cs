using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Threading;

namespace MacDesk.Services
{
    public sealed class AppWindowInfo
    {
        public string ProcessName { get; set; } = "";
        public string Title { get; set; } = "";
        public string ExePath { get; set; } = "";
        public List<IntPtr> Windows { get; } = new();
    }

    public sealed class WindowMonitorService
    {
        private readonly DispatcherTimer _timer;

        public List<AppWindowInfo> Apps { get; private set; } = new();

        public event Action? Updated;

        public WindowMonitorService()
        {
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            _timer.Tick += (_, _) => Refresh();
            _timer.Start();
        }

        public void Refresh()
        {
            Apps = CollectWindows();
            Updated?.Invoke();
        }

        private List<AppWindowInfo> CollectWindows()
        {
            var apps = new List<AppWindowInfo>();
            var byProcess = new Dictionary<string, AppWindowInfo>(StringComparer.OrdinalIgnoreCase);
            var processCache = new Dictionary<uint, AppWindowInfo?>();
            uint currentPid = (uint)Environment.ProcessId;
            IntPtr shellWindow = NativeMethods.GetShellWindow();

            NativeMethods.EnumWindows((hwnd, lParam) =>
            {
                try
                {
                    if (hwnd == shellWindow) return true;
                    if (!NativeMethods.IsWindowVisible(hwnd)) return true;

                    long exStyle = NativeMethods.GetWindowLongPtr(hwnd, NativeMethods.GWL_EXSTYLE).ToInt64();
                    if ((exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0) return true;
                    if (NativeMethods.IsCloaked(hwnd)) return true;

                    int length = NativeMethods.GetWindowTextLength(hwnd);
                    if (length == 0) return true;

                    NativeMethods.GetWindowThreadProcessId(hwnd, out uint pid);
                    if (pid == currentPid) return true;

                    if (!processCache.TryGetValue(pid, out var info))
                    {
                        info = DescribeProcess(pid, byProcess);
                        processCache[pid] = info;
                    }

                    if (info == null) return true;

                    var title = new StringBuilder(length + 1);
                    NativeMethods.GetWindowText(hwnd, title, title.Capacity);
                    var titleText = title.ToString();

                    info.Windows.Add(hwnd);
                    if (info.Title.Length == 0 || titleText.Length > info.Title.Length)
                    {
                        info.Title = titleText;
                    }
                }
                catch
                {
                }

                return true;
            }, IntPtr.Zero);

            apps.AddRange(byProcess.Values);
            apps.Sort((a, b) => string.Compare(a.ProcessName, b.ProcessName, StringComparison.OrdinalIgnoreCase));
            return apps;
        }

        private static AppWindowInfo? DescribeProcess(uint pid, Dictionary<string, AppWindowInfo> byProcess)
        {
            try
            {
                using var process = Process.GetProcessById((int)pid);
                if (process == null) return null;

                var info = new AppWindowInfo
                {
                    ProcessName = process.ProcessName
                };

                try
                {
                    info.ExePath = process.MainModule?.FileName ?? "";
                }
                catch
                {
                    info.ExePath = "";
                }

                byProcess[info.ProcessName] = info;
                return info;
            }
            catch
            {
                return null;
            }
        }
    }
}
