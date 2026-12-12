using System.Windows;
using System.Windows.Controls;
using MacDesk.Services;
using Localization = MacDesk.Services.Localization;

namespace MacDesk.Views
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
            ApplyLocalization();
            LoadValues();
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
            IconSizeLabel.Text = Localization.T("settings.iconsize");
            OpacityLabel.Text = Localization.T("settings.opacity");
            MenuBarLabel.Text = Localization.T("settings.menubar");
            ShowMenuBarCheck.Content = Localization.T("settings.showmenubar");
            StartupLabel.Text = Localization.T("settings.startup");
            StartWithCheck.Content = Localization.T("settings.startwith");
            CancelButton.Content = Localization.T("settings.cancel");
            SaveButton.Content = Localization.T("settings.save");
        }

        private void LoadValues()
        {
            var settings = SettingsService.Current;

            AutoHideCheck.IsChecked = settings.AutoHideTaskbar;
            ShowDockCheck.IsChecked = settings.ShowDock;
            ShowMenuBarCheck.IsChecked = settings.ShowMenuBar;
            StartWithCheck.IsChecked = settings.StartWithWindows;
            IconSizeSlider.Value = settings.DockIconSize;
            OpacitySlider.Value = settings.DockOpacityPercent;
            LanguageCombo.SelectedIndex = settings.Language == "en" ? 1 : 0;

            IconSizeSlider.ValueChanged += (_, _) => IconSizeValue.Text = (int)IconSizeSlider.Value + " px";
            OpacitySlider.ValueChanged += (_, _) => OpacityValue.Text = (int)OpacitySlider.Value + " %";
            IconSizeValue.Text = settings.DockIconSize + " px";
            OpacityValue.Text = settings.DockOpacityPercent + " %";
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            var settings = SettingsService.Current;

            settings.AutoHideTaskbar = AutoHideCheck.IsChecked == true;
            settings.ShowDock = ShowDockCheck.IsChecked == true;
            settings.ShowMenuBar = ShowMenuBarCheck.IsChecked == true;
            settings.StartWithWindows = StartWithCheck.IsChecked == true;
            settings.DockIconSize = (int)IconSizeSlider.Value;
            settings.DockOpacityPercent = (int)OpacitySlider.Value;
            settings.Language = (LanguageCombo.SelectedItem as ComboBoxItem)?.Tag as string ?? "fr";

            TaskbarService.SetAutoHide(settings.AutoHideTaskbar);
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
