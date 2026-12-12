using System;
using System.Linq;
using System.Reflection;
using Microsoft.Win32;

namespace MacDesk.Services
{
    public static class StartupService
    {
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "MacDesk";

        public static void SetRunAtStartup(bool enabled)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true);
                if (key == null)
                {
                    return;
                }

                if (enabled)
                {
                    var exePath = Assembly.GetExecutingAssembly().Location;
                    if (string.IsNullOrEmpty(exePath))
                    {
                        return;
                    }
                    key.SetValue(ValueName, "\"" + exePath + "\"");
                }
                else if (key.GetValueNames().Contains(ValueName))
                {
                    key.DeleteValue(ValueName, false);
                }
            }
            catch
            {
            }
        }
    }
}
