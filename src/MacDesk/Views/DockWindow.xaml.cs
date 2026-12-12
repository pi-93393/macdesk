using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MacDesk.Services;
using Path = System.IO.Path;
using Localization = MacDesk.Services.Localization;

namespace MacDesk.Views
{
    public partial class DockWindow : AcrylicWindow
    {
        private readonly Dictionary<string, ImageSource?> _iconCache = new();

        private static AppSettings Settings => SettingsService.Current;

        public DockWindow()
        {
            InitializeComponent();
            Localization.LanguageChanged += OnLanguageChanged;
            SizeChanged += (_, _) => PositionDock();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            BuildItems();
        }

        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);
            PositionDock();
        }

        protected override void OnClosed(EventArgs e)
        {
            Localization.LanguageChanged -= OnLanguageChanged;
            base.OnClosed(e);
        }

        public void RefreshAll()
        {
            ApplyAcrylic();
            BuildItems();
            PositionDock();
        }

        private void OnLanguageChanged()
        {
            BuildItems();
            PositionDock();
        }

        private void PositionDock()
        {
            var area = SystemParameters.WorkArea;
            Left = Math.Max(0, (area.Width - ActualWidth) / 2);
            Top = Math.Max(0, area.Bottom - ActualHeight);
        }

        private void BuildItems()
        {
            ItemsPanel.Children.Clear();
            var running = GetRunningProcessNames();

            foreach (var pin in Settings.PinnedApps)
            {
                var item = BuildItem(pin, running);
                if (item != null)
                {
                    ItemsPanel.Children.Add(item);
                }
            }

            if (ItemsPanel.Children.Count == 0)
            {
                ItemsPanel.Children.Add(new TextBlock
                {
                    Text = Localization.T("dock.empty"),
                    Foreground = new SolidColorBrush(Color.FromArgb(230, 255, 255, 255)),
                    Margin = new Thickness(8, 0, 8, 0),
                    FontSize = 12,
                    VerticalAlignment = VerticalAlignment.Center
                });
            }
        }

        private FrameworkElement? BuildItem(string pin, HashSet<string> running)
        {
            if (string.IsNullOrWhiteSpace(pin))
            {
                return null;
            }

            bool isUri = pin.Contains("://", StringComparison.Ordinal);
            string name = ResolveName(pin);
            string processName = Path.GetFileNameWithoutExtension(pin);
            string? exePath = isUri ? null : ResolveExePath(pin);
            ImageSource? icon = exePath == null ? null : GetIcon(exePath);

            FrameworkElement iconElement = icon != null
                ? new Image
                {
                    Source = icon,
                    Width = Settings.DockIconSize,
                    Height = Settings.DockIconSize,
                    Stretch = Stretch.Uniform
                }
                : new TextBlock
                {
                    Text = GlyphFor(pin),
                    FontFamily = new FontFamily("Segoe MDL2 Assets"),
                    FontSize = Math.Max(18, Settings.DockIconSize * 0.5),
                    Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

            var dot = new Ellipse
            {
                Width = 4,
                Height = 4,
                Fill = new SolidColorBrush(Color.FromArgb(220, 255, 255, 255)),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 3, 0, 0),
                Visibility = running.Contains(processName) ? Visibility.Visible : Visibility.Hidden
            };

            var inner = new StackPanel();
            inner.Children.Add(iconElement);
            inner.Children.Add(dot);

            var border = new Border
            {
                Child = inner,
                Width = Settings.DockIconSize + 8,
                Margin = new Thickness(3, 0, 3, 0),
                Cursor = Cursors.Hand,
                ToolTip = name,
                Background = Brushes.Transparent,
                Tag = pin
            };

            var scale = new ScaleTransform(1, 1);
            border.RenderTransformOrigin = new Point(0.5, 1);
            border.RenderTransform = scale;

            border.MouseEnter += (_, _) => AnimateScale(scale, 1.28);
            border.MouseLeave += (_, _) => AnimateScale(scale, 1.0);
            border.MouseLeftButtonUp += (_, _) => Launch(pin);
            border.ContextMenu = BuildContextMenu(pin);

            return border;
        }

        private ContextMenu BuildContextMenu(string pin)
        {
            var menu = new ContextMenu();

            var open = new MenuItem { Header = Localization.T("dock.open") };
            open.Click += (_, _) => Launch(pin);

            var remove = new MenuItem { Header = Localization.T("dock.remove") };
            remove.Click += (_, _) =>
            {
                Settings.PinnedApps.Remove(pin);
                SettingsService.Save();
                BuildItems();
                PositionDock();
            };

            menu.Items.Add(open);
            menu.Items.Add(remove);
            return menu;
        }

        private static void AnimateScale(ScaleTransform transform, double target)
        {
            var animation = new DoubleAnimation(target, TimeSpan.FromMilliseconds(140))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            transform.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
            transform.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
        }

        private static string ResolveName(string pin)
        {
            if (pin.StartsWith("ms-settings", StringComparison.OrdinalIgnoreCase))
            {
                return Localization.T("dock.settingsapp");
            }
            if (pin.StartsWith("explorer", StringComparison.OrdinalIgnoreCase))
            {
                return Localization.T("dock.files");
            }
            var name = Path.GetFileNameWithoutExtension(pin);
            return string.IsNullOrEmpty(name) ? pin : name;
        }

        private static string GlyphFor(string pin)
        {
            if (pin.StartsWith("ms-settings", StringComparison.OrdinalIgnoreCase))
            {
                return "\uE713";
            }
            if (pin.Contains("http", StringComparison.OrdinalIgnoreCase))
            {
                return "\uE774";
            }
            if (pin.StartsWith("explorer", StringComparison.OrdinalIgnoreCase))
            {
                return "\uE8B7";
            }
            return "\uE71D";
        }

        private static string? ResolveExePath(string pin)
        {
            try
            {
                if (File.Exists(pin))
                {
                    return Path.GetFullPath(pin);
                }

                var fileName = Path.GetFileName(pin);
                var candidates = new List<string> { fileName };
                if (!fileName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                {
                    candidates.Add(fileName + ".exe");
                }

                foreach (var candidate in candidates)
                {
                    string? appPath = GetAppPathsValue(candidate);
                    if (appPath != null && File.Exists(appPath))
                    {
                        return appPath;
                    }
                }

                var pathVariable = Environment.GetEnvironmentVariable("PATH") ?? "";
                foreach (var dir in pathVariable.Split(';'))
                {
                    if (string.IsNullOrWhiteSpace(dir))
                    {
                        continue;
                    }
                    foreach (var candidate in candidates)
                    {
                        var full = Path.Combine(dir.Trim(), candidate);
                        if (File.Exists(full))
                        {
                            return full;
                        }
                    }
                }
            }
            catch
            {
            }

            return null;
        }

        private static string? GetAppPathsValue(string fileName)
        {
            try
            {
                using var machine = Microsoft.Win32.Registry.LocalMachine
                    .OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\" + fileName);
                if (machine?.GetValue(null) is string machineValue && File.Exists(machineValue))
                {
                    return machineValue;
                }

                using var user = Microsoft.Win32.Registry.CurrentUser
                    .OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\" + fileName);
                if (user?.GetValue(null) is string userValue && File.Exists(userValue))
                {
                    return userValue;
                }
            }
            catch
            {
            }

            return null;
        }

        private ImageSource? GetIcon(string exePath)
        {
            if (_iconCache.TryGetValue(exePath, out var cached))
            {
                return cached;
            }

            ImageSource? source = null;
            try
            {
                using var icon = System.Drawing.Icon.ExtractAssociatedIcon(exePath);
                if (icon != null)
                {
                    using var bitmap = icon.ToBitmap();
                    IntPtr handle = bitmap.GetHbitmap();
                    try
                    {
                        source = Imaging.CreateBitmapSourceFromHBitmap(
                            handle, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                        source.Freeze();
                    }
                    finally
                    {
                        NativeMethods.DeleteObject(handle);
                    }
                }
            }
            catch
            {
                source = null;
            }

            _iconCache[exePath] = source;
            return source;
        }

        private static HashSet<string> GetRunningProcessNames()
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                foreach (var process in Process.GetProcesses())
                {
                    names.Add(process.ProcessName);
                }
            }
            catch
            {
            }
            return names;
        }

        private static void Launch(string pin)
        {
            try
            {
                Process.Start(new ProcessStartInfo(pin) { UseShellExecute = true });
            }
            catch
            {
            }
        }
    }
}
