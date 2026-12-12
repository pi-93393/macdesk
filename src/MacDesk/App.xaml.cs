using System;
using System.Threading;
using System.Windows;
using MacDesk.Services;
using MacDesk.Views;
using Localization = MacDesk.Services.Localization;

namespace MacDesk
{
    public partial class App : Application
    {
        private static Mutex? _mutex;
        private static System.Windows.Forms.NotifyIcon? _tray;
        private static SettingsWindow? _settingsWindow;

        public static MediaService Media { get; private set; } = null!;
        public static NetworkStatusService Network { get; private set; } = null!;
        public static WindowMonitorService Windows { get; private set; } = null!;

        public static bool TaskbarHidden { get; private set; }

        public static DockWindow? Dock { get; private set; }
        public static MenuBarWindow? MenuBar { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            _mutex = new Mutex(true, "MacDesk_SingleInstance", out bool createdNew);
            if (!createdNew)
            {
                Shutdown();
                return;
            }

            base.OnStartup(e);

            SettingsService.Load();
            Localization.SetLanguage(SettingsService.Current.Language);

            Media = new MediaService();
            Network = new NetworkStatusService();
            Windows = new WindowMonitorService();
            _ = Media.StartAsync();

            TaskbarHidden = SettingsService.Current.AutoHideTaskbar;
            if (TaskbarHidden)
            {
                TaskbarService.SetAutoHide(true);
            }

            if (SettingsService.Current.ShowMenuBar)
            {
                MenuBar = new MenuBarWindow();
                MenuBar.Show();
            }

            if (SettingsService.Current.ShowDock)
            {
                Dock = new DockWindow();
                Dock.Show();
            }

            InitTray();
        }

        public static void ToggleTaskbar()
        {
            TaskbarHidden = !TaskbarHidden;
            TaskbarService.SetAutoHide(TaskbarHidden);
            MenuBar?.RefreshTaskbarChip();
        }

        private static void InitTray()
        {
            _tray = new System.Windows.Forms.NotifyIcon
            {
                Icon = CreateTrayIcon(),
                Visible = true,
                Text = "MacDesk"
            };
            _tray.ContextMenuStrip = BuildTrayMenu();
            _tray.DoubleClick += (_, _) => ShowSettings();
        }

        private static System.Windows.Forms.ContextMenuStrip BuildTrayMenu()
        {
            var menu = new System.Windows.Forms.ContextMenuStrip();
            menu.Items.Add(Localization.T("tray.settings"), null, (_, _) => ShowSettings());
            menu.Items.Add(Localization.T("tray.toggle"), null, (_, _) => ToggleTaskbar());
            menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());
            menu.Items.Add(Localization.T("tray.quit"), null, (_, _) => Quit());
            return menu;
        }

        private static System.Drawing.Icon CreateTrayIcon()
        {
            var bitmap = new System.Drawing.Bitmap(32, 32);
            using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                graphics.Clear(System.Drawing.Color.Transparent);
                using var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(30, 30, 32));
                graphics.FillEllipse(brush, 1, 1, 30, 30);
                using var font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
                using var format = new System.Drawing.StringFormat
                {
                    Alignment = System.Drawing.StringAlignment.Center,
                    LineAlignment = System.Drawing.StringAlignment.Center
                };
                graphics.DrawString("M", font, System.Drawing.Brushes.White, 16f, 16f, format);
            }

            IntPtr handle = bitmap.GetHicon();
            bitmap.Dispose();
            return System.Drawing.Icon.FromHandle(handle);
        }

        public static void ShowSettings()
        {
            if (_settingsWindow != null)
            {
                _settingsWindow.Activate();
                return;
            }

            _settingsWindow = new SettingsWindow();
            _settingsWindow.Closed += (_, _) => _settingsWindow = null;
            _settingsWindow.Show();
        }

        public static void RefreshUi()
        {
            Localization.SetLanguage(SettingsService.Current.Language);

            if (SettingsService.Current.ShowMenuBar && MenuBar == null)
            {
                MenuBar = new MenuBarWindow();
                MenuBar.Show();
            }
            else if (!SettingsService.Current.ShowMenuBar && MenuBar != null)
            {
                MenuBar.Close();
                MenuBar = null;
            }
            MenuBar?.RefreshAll();

            if (SettingsService.Current.ShowDock && Dock == null)
            {
                Dock = new DockWindow();
                Dock.Show();
            }
            else if (!SettingsService.Current.ShowDock && Dock != null)
            {
                Dock.Close();
                Dock = null;
            }
            Dock?.RefreshAll();

            if (_tray != null)
            {
                _tray.ContextMenuStrip?.Dispose();
                _tray.ContextMenuStrip = BuildTrayMenu();
            }
        }

        public static void Quit()
        {
            if (TaskbarHidden)
            {
                TaskbarService.SetAutoHide(false);
            }

            if (_tray != null)
            {
                _tray.Visible = false;
                _tray.Dispose();
                _tray = null;
            }

            Application.Current.Shutdown();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _mutex?.ReleaseMutex();
            _mutex?.Dispose();
            base.OnExit(e);
        }
    }
}
