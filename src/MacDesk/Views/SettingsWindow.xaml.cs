using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MacDesk.Services;
using Localization = MacDesk.Services.Localization;

namespace MacDesk.Views
{
    public partial class SettingsWindow : Window
    {
        private string _selectedAccent;

        public SettingsWindow()
        {
            InitializeComponent();
            _selectedAccent = SettingsService.Current.AccentColor;
            WireAccentSwatches();
            ApplyLocalization();
            LoadValues();
        }

        private void WireAccentSwatches()
        {
            foreach (var border in AccentPanel.Children.OfType<Border>())
            {
                border.MouseLeftButtonUp += (_, _) =>
                {
                    _selectedAccent = (string)border.Tag;
                    UpdateAccentSelection();
                };
            }
            UpdateAccentSelection();
        }

        private void UpdateAccentSelection()
        {
            foreach (var border in AccentPanel.Children.OfType<Border>())
            {
                bool selected = string.Equals((string)border.Tag, _selectedAccent, StringComparison.OrdinalIgnoreCase);
                border.BorderThickness = new Thickness(selected ? 3 : 1);
                border.BorderBrush = selected
                    ? Brushes.White
                    : new SolidColorBrush(Color.FromArgb(70, 255, 255, 255));
            }
        }

        private void ApplyLocalization()
        {
            Title = Localization.T("settings.title");
            HeaderText.Text = Localization.T("settings.title");
            GeneralLabel.Text = Localization.T("settings.general");
            LanguageLabel.Text = Localization.T("settings.language");
            TaskbarLabel.Text = Localization.T("settings.taskbar");
            AutoHideCheck.Content = Localization.T("settings.autohide");
            DockLabel.Text = Localization.T("settings.dock");
            ShowDockCheck.Content = Localization.T("settings.showdock");
            PositionLabel.Text = Localization.T("settings.position");
            IconSizeLabel.Text = Localization.T("settings.iconsize");
            MagnifyLabel.Text = Localization.T("settings.magnify");
            OpacityLabel.Text = Localization.T("settings.opacity");
            AccentLabel.Text = Localization.T("settings.accent");
            MenuBarLabel.Text = Localization.T("settings.menubar");
            ShowMenuBarCheck.Content = Localization.T("settings.showmenubar");
            ShowMusicCheck.Content = Localization.T("settings.showmusic");
            ShowNetworkCheck.Content = Localization.T("settings.shownetwork");
            ShowBatteryCheck.Content = Localization.T("settings.showbattery");
            ClockSecondsCheck.Content = Localization.T("settings.clockseconds");
            StartupLabel.Text = Localization.T("settings.startup");
            StartWithCheck.Content = Localization.T("settings.startwith");
            CancelButton.Content = Localization.T("settings.cancel");
            SaveButton.Content = Localization.T("settings.save");

            SetComboContent(PositionCombo, new[]
            {
                Localization.T("settings.pos.bottom"),
                Localization.T("settings.pos.left"),
                Localization.T("settings.pos.right")
            });
        }

        private static void SetComboContent(ComboBox combo, string[] contents)
        {
            for (int i = 0; i < combo.Items.Count && i < contents.Length; i++)
            {
                if (combo.Items[i] is ComboBoxItem item)
                {
                    item.Content = contents[i];
                }
            }
        }

        private void LoadValues()
        {
            var settings = SettingsService.Current;

            AutoHideCheck.IsChecked = settings.AutoHideTaskbar;
            ShowDockCheck.IsChecked = settings.ShowDock;
            ShowMenuBarCheck.IsChecked = settings.ShowMenuBar;
            ShowMusicCheck.IsChecked = settings.ShowMusicWidget;
            ShowNetworkCheck.IsChecked = settings.ShowNetworkWidget;
            ShowBatteryCheck.IsChecked = settings.ShowBattery;
            ClockSecondsCheck.IsChecked = settings.ClockSeconds;
            StartWithCheck.IsChecked = settings.StartWithWindows;
            IconSizeSlider.Value = settings.DockIconSize;
            MagnifySlider.Value = settings.MagnificationPercent;
            OpacitySlider.Value = settings.DockOpacityPercent;
            LanguageCombo.SelectedIndex = settings.Language == "en" ? 1 : 0;

            string position = settings.DockPosition;
            for (int i = 0; i < PositionCombo.Items.Count; i++)
            {
                if (PositionCombo.Items[i] is ComboBoxItem item && (string)item.Tag == position)
                {
                    PositionCombo.SelectedIndex = i;
                    break;
                }
            }

            IconSizeSlider.ValueChanged += (_, _) => IconSizeValue.Text = (int)IconSizeSlider.Value + " px";
            MagnifySlider.ValueChanged += (_, _) => MagnifyValue.Text = (int)MagnifySlider.Value + " %";
            OpacitySlider.ValueChanged += (_, _) => OpacityValue.Text = (int)OpacitySlider.Value + " %";
            IconSizeValue.Text = settings.DockIconSize + " px";
            MagnifyValue.Text = settings.MagnificationPercent + " %";
            OpacityValue.Text = settings.DockOpacityPercent + " %";
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            var settings = SettingsService.Current;

            settings.AutoHideTaskbar = AutoHideCheck.IsChecked == true;
            settings.ShowDock = ShowDockCheck.IsChecked == true;
            settings.ShowMenuBar = ShowMenuBarCheck.IsChecked == true;
            settings.ShowMusicWidget = ShowMusicCheck.IsChecked == true;
            settings.ShowNetworkWidget = ShowNetworkCheck.IsChecked == true;
            settings.ShowBattery = ShowBatteryCheck.IsChecked == true;
            settings.ClockSeconds = ClockSecondsCheck.IsChecked == true;
            settings.StartWithWindows = StartWithCheck.IsChecked == true;
            settings.DockIconSize = (int)IconSizeSlider.Value;
            settings.MagnificationPercent = (int)MagnifySlider.Value;
            settings.DockOpacityPercent = (int)OpacitySlider.Value;
            settings.AccentColor = _selectedAccent;
            settings.Language = (LanguageCombo.SelectedItem as ComboBoxItem)?.Tag as string ?? "fr";
            settings.DockPosition = (PositionCombo.SelectedItem as ComboBoxItem)?.Tag as string ?? "bottom";

            StartupService.SetRunAtStartup(settings.StartWithWindows);
            SettingsService.Save();
            App.RefreshUi();

            Close();
        }

        private void OnCancel(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
