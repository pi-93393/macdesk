using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MacDesk.Services;
using Localization = MacDesk.Services.Localization;
using Path = System.IO.Path;

namespace MacDesk.Views
{
    public partial class DockWindow : AcrylicWindow
    {
        private readonly Dictionary<string, ImageSource?> _iconCache = new();
        private string _lastSignature = "";

        private static AppSettings Settings => SettingsService.Current;

        public DockWindow()
        {
            InitializeComponent();
            Localization.LanguageChanged += OnLanguageChanged;
            SizeChanged += (_, _) => PositionDock();
            App.Windows.Updated += OnWindowsUpdated;
        }

        private void OnWindowsUpdated()
        {
            BuildItems();
        }

        private void OnLanguageChanged()
        {
            _lastSignature = "";
            BuildItems();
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
            _lastSignature = "";
            BuildItems();
            PositionDock();
        }

        private void PositionDock()
        {
            var area = SystemParameters.WorkArea;

            switch (Settings.DockPosition)
            {
                case "left":
                    Left = area.Left + 6;
                    Top = Math.Max(0, (area.Height - ActualHeight) / 2);
                    break;
                case "right":
                    Left = Math.Max(0, area.Right - ActualWidth - 6);
                    Top = Math.Max(0, (area.Height - ActualHeight) / 2);
                    break;
                default:
                    Left = Math.Max(0, (area.Width - ActualWidth) / 2);
                    Top = Math.Max(0, area.Bottom - ActualHeight);
                    break;
            }
        }

        private string ComputeSignature()
        {
            var parts = new List<string>
            {
                Settings.DockPosition,
                Settings.DockIconSize.ToString(),
                Settings.MagnificationPercent.ToString(),
                Settings.AccentColor,
                Settings.DockOpacityPercent.ToString()
            };
            parts.AddRange(Settings.PinnedApps);
            foreach (var app in App.Windows.Apps)
            {
                parts.Add(app.ProcessName);
            }
            return string.Join("|", parts);
        }

        private void BuildItems()
        {
            if (ItemsPanel == null)
            {
                return;
            }

            var signature = ComputeSignature();
            if (signature == _lastSignature)
            {
                return;
            }
            _lastSignature = signature;

            BuildItemsCore();
            PositionDock();
        }

        private void BuildItemsCore()
        {
            bool vertical = Settings.DockPosition != "bottom";
            ItemsPanel.Orientation = vertical ? Orientation.Vertical : Orientation.Horizontal;
            ItemsPanel.Children.Clear();

            var runningNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var app in App.Windows.Apps)
            {
                runningNames.Add(app.ProcessName);
            }

            var pinnedProcesses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int itemsBuilt = 0;

            foreach (var pin in Settings.PinnedApps)
            {
                if (string.IsNullOrWhiteSpace(pin))
                {
                    continue;
                }

                bool isUri = pin.Contains("://", StringComparison.Ordinal);
                var item = BuildPinnedItem(pin, isUri, runningNames);
                if (item == null)
                {
                    continue;
                }

                if (!isUri)
                {
                    pinnedProcesses.Add(Path.GetFileNameWithoutExtension(pin));
                }

                ItemsPanel.Children.Add(item);
                itemsBuilt++;
            }

            foreach (var app in App.Windows.Apps)
            {
                if (pinnedProcesses.Contains(app.ProcessName))
                {
                    continue;
                }

                ItemsPanel.Children.Add(BuildRunningItem(app));
                itemsBuilt++;
            }

            if (itemsBuilt == 0)
            {
                ItemsPanel.Children.Add(new TextBlock
                {
                    Text = Localization.T("dock.empty"),
                    Foreground = new SolidColorBrush(Color.FromArgb(230, 255, 255, 255)),
                    Margin = new Thickness(8),
                    FontSize = 12,
                    VerticalAlignment = VerticalAlignment.Center
                });
            }
        }

        private FrameworkElement? BuildPinnedItem(string pin, bool isUri, HashSet<string> runningNames)
        {
            string name = ResolveName(pin);
            string processName = Path.GetFileNameWithoutExtension(pin);
            string? exePath = isUri ? null : ResolveExePath(pin);
            ImageSource? icon = exePath == null ? null : GetIcon(exePath);

            var iconElement = CreateIconElement(icon, isUri ? GlyphFor(pin) : null, name);

            var dot = new Ellipse
            {
                Width = 4,
                Height = 4,
                Fill = new SolidColorBrush(Color.FromArgb(220, 255, 255, 255)),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 3, 0, 0),
                Visibility = runningNames.Contains(processName) ? Visibility.Visible : Visibility.Hidden
            };

            var inner = new StackPanel();
            inner.Children.Add(iconElement);
            inner.Children.Add(dot);

            var border = new Border
            {
                Child = inner,
                Width = Settings.DockIconSize + 8,
                Margin = new Thickness(3),
                Cursor = Cursors.Hand,
                ToolTip = name,
                Background = Brushes.Transparent,
                CornerRadius = new CornerRadius(10),
                Tag = pin
            };

            AttachCommonBehaviors(border);
            border.MouseLeftButtonUp += (_, _) =>
            {
                var running = App.Windows.Apps.FirstOrDefault(candidate =>
                    string.Equals(candidate.ProcessName, processName, StringComparison.OrdinalIgnoreCase));
                if (running != null)
                {
                    WindowActions.Toggle(running);
                }
                else
                {
                    Launch(pin);
                }
            };
            border.ContextMenu = BuildPinnedContextMenu(pin, processName);

            return border;
        }

        private FrameworkElement BuildRunningItem(AppWindowInfo app)
        {
            ImageSource? icon = null;
            if (!string.IsNullOrEmpty(app.ExePath) && File.Exists(app.ExePath))
            {
                icon = GetIcon(app.ExePath);
            }

            string tooltip = string.IsNullOrEmpty(app.Title) ? app.ProcessName : app.Title;
            var iconElement = CreateIconElement(icon, null, tooltip);

            var dot = new Ellipse
            {
                Width = 4,
                Height = 4,
                Fill = new SolidColorBrush(Color.FromArgb(220, 255, 255, 255)),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 3, 0, 0),
                Visibility = Visibility.Visible
            };

            var inner = new StackPanel();
            inner.Children.Add(iconElement);
            inner.Children.Add(dot);

            var border = new Border
            {
                Child = inner,
                Width = Settings.DockIconSize + 8,
                Margin = new Thickness(3),
                Cursor = Cursors.Hand,
                ToolTip = tooltip,
                Background = Brushes.Transparent,
                CornerRadius = new CornerRadius(10),
                Tag = app
            };

            AttachCommonBehaviors(border);
            border.MouseLeftButtonUp += (_, _) => WindowActions.Toggle(app);
            border.ContextMenu = BuildRunningContextMenu(app);

            return border;
        }

        private FrameworkElement CreateIconElement(ImageSource? icon, string? glyph, string fallbackText)
        {
            if (icon != null)
            {
                return new Image
                {
                    Source = icon,
                    Width = Settings.DockIconSize,
                    Height = Settings.DockIconSize,
                    Stretch = Stretch.Uniform
                };
            }

            if (glyph != null)
            {
                return new TextBlock
                {
                    Text = glyph,
                    FontFamily = new FontFamily("Segoe MDL2 Assets"),
                    FontSize = Math.Max(18, Settings.DockIconSize * 0.5),
                    Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
            }

            var letter = string.IsNullOrEmpty(fallbackText) ? "?" : char.ToUpper(fallbackText.Trim()[0]).ToString();
            return new TextBlock
            {
                Text = letter,
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = Math.Max(18, Settings.DockIconSize * 0.45),
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        private void AttachCommonBehaviors(Border border)
        {
            var scale = new ScaleTransform(1, 1);
            border.RenderTransformOrigin = new Point(0.5, 1);
            border.RenderTransform = scale;

            double magnification = Math.Max(1.0, Settings.MagnificationPercent / 100.0);

            border.MouseEnter += (_, _) =>
            {
                AnimateScale(scale, magnification);
                border.Background = Theme.HoverBrush();
            };
            border.MouseLeave += (_, _) =>
            {
                AnimateScale(scale, 1.0);
                border.Background = Brushes.Transparent;
            };
        }

        private ContextMenu BuildPinnedContextMenu(string pin, string processName)
        {
            var menu = new ContextMenu();

            var open = new MenuItem { Header = Localization.T("dock.open") };
            open.Click += (_, _) => Launch(pin);
            menu.Items.Add(open);

            var app = App.Windows.Apps.FirstOrDefault(candidate =>
                string.Equals(candidate.ProcessName, processName, StringComparison.OrdinalIgnoreCase));
            if (app != null)
            {
                var restore = new MenuItem { Header = Localization.T("dock.restore") };
                restore.Click += (_, _) => WindowActions.RestoreAll(app);
                var minimize = new MenuItem { Header = Localization.T("dock.minimize") };
                minimize.Click += (_, _) => WindowActions.MinimizeAll(app);
                var close = new MenuItem { Header = Localization.T("dock.close") };
                close.Click += (_, _) => WindowActions.CloseAll(app);
                menu.Items.Add(restore);
                menu.Items.Add(minimize);
                menu.Items.Add(close);
                menu.Items.Add(new Separator());
            }

            var remove = new MenuItem { Header = Localization.T("dock.remove") };
            remove.Click += (_, _) =>
            {
                Settings.PinnedApps.Remove(pin);
                SettingsService.Save();
                _lastSignature = "";
                BuildItems();
            };
            menu.Items.Add(remove);

            return menu;
        }

        private ContextMenu BuildRunningContextMenu(AppWindowInfo app)
        {
            var menu = new ContextMenu();

            var restore = new MenuItem { Header = Localization.T("dock.restore") };
            restore.Click += (_, _) => WindowActions.RestoreAll(app);

            var minimize = new MenuItem { Header = Localization.T("dock.minimize") };
            minimize.Click += (_, _) => WindowActions.MinimizeAll(app);

            menu.Items.Add(restore);
            menu.Items.Add(minimize);
            menu.Items.Add(new Separator());

            var close = new MenuItem { Header = Localization.T("dock.close") };
            close.Click += (_, _) => WindowActions.CloseAll(app);
            menu.Items.Add(close);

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
