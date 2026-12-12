using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MacDesk.Services;
using Localization = MacDesk.Services.Localization;

namespace MacDesk.Views
{
    public partial class MenuBarWindow : AcrylicWindow
    {
        private readonly DispatcherTimer _clockTimer = new() { Interval = TimeSpan.FromSeconds(1) };

        private Popup? _logoPopup;
        private Popup? _musicPopup;

        private Image? _musicPopupThumbnail;
        private TextBlock? _musicPopupPlaceholder;
        private TextBlock? _musicPopupTitle;
        private TextBlock? _musicPopupArtist;
        private TextBlock? _musicPopupPlayPause;

        public MenuBarWindow()
        {
            InitializeComponent();

            App.Media.Updated += OnMediaUpdated;
            App.Network.Updated += OnNetworkUpdated;
            Localization.LanguageChanged += OnLanguageChanged;

            LogoChip.MouseLeftButtonUp += (_, _) => TogglePopup(_logoPopup, () => { });
            MusicChip.MouseLeftButtonUp += (_, _) => TogglePopup(_musicPopup, RefreshMusicPopup);
            TaskbarChip.MouseLeftButtonUp += (_, _) => App.ToggleTaskbar();

            _clockTimer.Tick += (_, _) => UpdateClockAndBattery();
            _clockTimer.Start();

            EnsurePopups();
            ApplyChipVisibility();
            RefreshTaskbarChip();
            UpdateMusicChip();
            UpdateNetworkChip();
            UpdateClockAndBattery();
        }

        private void OnMediaUpdated()
        {
            UpdateMusicChip();
            if (_musicPopup is { IsOpen: true })
            {
                RefreshMusicPopup();
            }
        }

        private void OnNetworkUpdated()
        {
            UpdateNetworkChip();
        }

        private void OnLanguageChanged()
        {
            if (_logoPopup != null)
            {
                _logoPopup.Child = BuildLogoContent();
            }
            RefreshTaskbarChip();
            UpdateMusicChip();
            UpdateNetworkChip();
            UpdateClockAndBattery();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            IntPtr hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            var source = System.Windows.Interop.HwndSource.FromHwnd(hwnd);
            source?.AddHook(WndProc);
            AppBarService.Register(hwnd);
            Left = 0;
            Top = 0;
            Width = SystemParameters.FullPrimaryScreenWidth;
            AppBarService.ClaimPosition();
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == AppBarService.CallbackMessage)
            {
                AppBarService.ClaimPosition();
            }
            return IntPtr.Zero;
        }

        protected override void OnClosed(EventArgs e)
        {
            Localization.LanguageChanged -= OnLanguageChanged;
            AppBarService.Unregister();
            base.OnClosed(e);
        }

        public void RefreshAll()
        {
            ApplyAcrylic();
            ApplyChipVisibility();
            RefreshTaskbarChip();
            UpdateMusicChip();
            UpdateNetworkChip();
            UpdateClockAndBattery();
        }

        public void RefreshTaskbarChip()
        {
            TaskbarChip.ToolTip = App.TaskbarHidden
                ? Localization.T("chip.taskbar.show")
                : Localization.T("chip.taskbar.hide");
            TaskbarIcon.Opacity = App.TaskbarHidden ? 1.0 : 0.55;
        }

        private void ApplyChipVisibility()
        {
            MusicChip.Visibility = SettingsService.Current.ShowMusicWidget ? Visibility.Visible : Visibility.Collapsed;
            NetworkChip.Visibility = SettingsService.Current.ShowNetworkWidget ? Visibility.Visible : Visibility.Collapsed;
        }

        private void EnsurePopups()
        {
            if (_logoPopup == null)
            {
                _logoPopup = new Popup
                {
                    PlacementTarget = LogoChip,
                    Placement = PlacementMode.Bottom,
                    StaysOpen = false,
                    AllowsTransparency = true,
                    PopupAnimation = PopupAnimation.Fade
                };
                _logoPopup.Child = BuildLogoContent();
            }

            if (_musicPopup == null)
            {
                _musicPopup = new Popup
                {
                    PlacementTarget = MusicChip,
                    Placement = PlacementMode.Bottom,
                    StaysOpen = false,
                    AllowsTransparency = true,
                    PopupAnimation = PopupAnimation.Fade
                };
                _musicPopup.Child = BuildMusicContent();
            }
        }

        private void TogglePopup(Popup? popup, Action refreshContent)
        {
            EnsurePopups();
            if (popup == null)
            {
                return;
            }

            if (popup.IsOpen)
            {
                popup.IsOpen = false;
                return;
            }

            refreshContent();
            popup.IsOpen = true;
        }

        private FrameworkElement BuildLogoContent()
        {
            var host = new Border
            {
                Background = Theme.AccentBrush(242),
                BorderBrush = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(4),
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    BlurRadius = 20,
                    ShadowDepth = 4,
                    Opacity = 0.45
                }
            };

            var panel = new StackPanel { MinWidth = 180 };
            panel.Children.Add(BuildMenuEntry(Localization.T("menu.settings"), () =>
            {
                _logoPopup!.IsOpen = false;
                App.ShowSettings();
            }));
            panel.Children.Add(new Separator { Margin = new Thickness(8, 2, 8, 2) });
            panel.Children.Add(BuildMenuEntry(Localization.T("menu.quit"), () =>
            {
                _logoPopup!.IsOpen = false;
                App.Quit();
            }));

            host.Child = panel;
            return host;
        }

        private static FrameworkElement BuildMenuEntry(string label, Action onClick)
        {
            var border = new Border
            {
                Padding = new Thickness(10, 7, 10, 7),
                CornerRadius = new CornerRadius(6),
                Background = Brushes.Transparent,
                Cursor = Cursors.Hand
            };

            border.Child = new TextBlock
            {
                Text = label,
                Foreground = Brushes.White,
                FontSize = 13
            };

            border.MouseEnter += (_, _) => border.Background = new SolidColorBrush(Color.FromArgb(45, 255, 255, 255));
            border.MouseLeave += (_, _) => border.Background = Brushes.Transparent;
            border.MouseLeftButtonUp += (_, _) => onClick();
            return border;
        }

        private FrameworkElement BuildMusicContent()
        {
            var host = new Border
            {
                Background = Theme.AccentBrush(242),
                BorderBrush = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(16),
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    BlurRadius = 20,
                    ShadowDepth = 4,
                    Opacity = 0.45
                }
            };

            var panel = new StackPanel { Width = 250 };

            _musicPopupThumbnail = new Image
            {
                Width = 96,
                Height = 96,
                Stretch = Stretch.UniformToFill,
                HorizontalAlignment = HorizontalAlignment.Center,
                Visibility = Visibility.Collapsed,
                Margin = new Thickness(0, 0, 0, 10)
            };

            _musicPopupPlaceholder = new TextBlock
            {
                Text = "\uE8D6",
                FontFamily = new FontFamily("Segoe MDL2 Assets"),
                FontSize = 40,
                Foreground = new SolidColorBrush(Color.FromArgb(160, 255, 255, 255)),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 10)
            };

            _musicPopupTitle = new TextBlock
            {
                FontSize = 15,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };

            _musicPopupArtist = new TextBlock
            {
                FontSize = 13,
                Foreground = new SolidColorBrush(Color.FromArgb(200, 255, 255, 255)),
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 2, 0, 12)
            };

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            buttons.Children.Add(BuildMediaButton("\u23EE", () => _ = App.Media.SkipPreviousAsync()));

            _musicPopupPlayPause = BuildMediaButton("\uE768", () => _ = App.Media.TogglePlayPauseAsync());
            buttons.Children.Add(_musicPopupPlayPause);

            buttons.Children.Add(BuildMediaButton("\u23ED", () => _ = App.Media.SkipNextAsync()));

            panel.Children.Add(_musicPopupThumbnail);
            panel.Children.Add(_musicPopupPlaceholder);
            panel.Children.Add(_musicPopupTitle);
            panel.Children.Add(_musicPopupArtist);
            panel.Children.Add(buttons);

            host.Child = panel;
            return host;
        }

        private static TextBlock BuildMediaButton(string glyph, Action onClick)
        {
            var text = new TextBlock
            {
                Text = glyph,
                FontFamily = new FontFamily("Segoe MDL2 Assets, Segoe UI Symbol"),
                FontSize = 22,
                Foreground = Brushes.White,
                Margin = new Thickness(14, 0, 14, 0),
                Cursor = Cursors.Hand
            };
            text.MouseLeftButtonUp += (_, _) => onClick();
            return text;
        }

        private void RefreshMusicPopup()
        {
            var media = App.Media;
            _musicPopupTitle!.Text = media.HasSession ? media.Title : Localization.T("music.none");
            _musicPopupArtist!.Text = media.HasSession ? media.Artist : "";

            if (media.Thumbnail != null)
            {
                _musicPopupThumbnail!.Source = media.Thumbnail;
                _musicPopupThumbnail!.Visibility = Visibility.Visible;
                _musicPopupPlaceholder!.Visibility = Visibility.Collapsed;
            }
            else
            {
                _musicPopupThumbnail!.Visibility = Visibility.Collapsed;
                _musicPopupPlaceholder!.Visibility = Visibility.Visible;
            }

            _musicPopupPlayPause!.Text = media.IsPlaying ? "\uE769" : "\uE768";
        }

        private void UpdateMusicChip()
        {
            var media = App.Media;
            MusicText.Text = media.HasSession
                ? (string.IsNullOrEmpty(media.Artist) ? media.Title : media.Title + " — " + media.Artist)
                : Localization.T("music.none");
        }

        private void UpdateNetworkChip()
        {
            var network = App.Network;

            if (!network.IsConnected)
            {
                NetworkIcon.Text = "\uE74D";
                NetworkText.Text = Localization.T("net.offline");
            }
            else
            {
                NetworkIcon.Text = network.IsWifi ? "\uE701" : "\uE839";
                NetworkText.Text = string.IsNullOrEmpty(network.Ssid) ? Localization.T("net.wifi") : network.Ssid;
            }

            NetworkChip.ToolTip = NetworkText.Text;
        }

        private void UpdateClockAndBattery()
        {
            var culture = new CultureInfo(SettingsService.Current.Language == "en" ? "en-US" : "fr-FR");
            var now = DateTime.Now;

            string format = SettingsService.Current.ClockSeconds ? "ddd d MMM  HH:mm:ss" : "ddd d MMM  HH:mm";
            ClockText.Text = now.ToString(format, culture);
            ClockChip.ToolTip = now.ToString("dddd d MMMM yyyy", culture);

            if (!SettingsService.Current.ShowBattery)
            {
                BatteryChip.Visibility = Visibility.Collapsed;
                return;
            }

            var power = System.Windows.Forms.SystemInformation.PowerStatus;
            if (power.BatteryChargeStatus == System.Windows.Forms.BatteryChargeStatus.NoSystemBattery
                || power.BatteryChargeStatus == System.Windows.Forms.BatteryChargeStatus.Unknown)
            {
                BatteryChip.Visibility = Visibility.Collapsed;
            }
            else
            {
                BatteryChip.Visibility = Visibility.Visible;
                int percent = (int)Math.Round(power.BatteryLifePercent * 100);
                BatteryText.Text = percent + " %";
                BatteryChip.ToolTip = Localization.T("battery.label");
            }
        }
    }
}
