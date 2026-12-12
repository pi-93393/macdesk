using System;
using System.Collections.Generic;

namespace MacDesk.Services
{
    public static class Localization
    {
        public static event Action LanguageChanged;

        private static readonly Dictionary<string, string> French = new()
        {
            ["tray.settings"] = "Réglages MacDesk",
            ["tray.quit"] = "Quitter MacDesk",
            ["tray.restore"] = "Restaurer la barre des tâches Windows",
            ["menu.settings"] = "Réglages",
            ["menu.quit"] = "Quitter",
            ["music.none"] = "Aucune lecture en cours",
            ["net.offline"] = "Non connecté",
            ["net.wifi"] = "Wi-Fi",
            ["battery.label"] = "Batterie",
            ["settings.title"] = "Réglages MacDesk",
            ["settings.general"] = "Général",
            ["settings.language"] = "Langue",
            ["settings.taskbar"] = "Barre des tâches Windows",
            ["settings.autohide"] = "Masquer automatiquement la barre des tâches",
            ["settings.dock"] = "Dock",
            ["settings.showdock"] = "Afficher le dock",
            ["settings.iconsize"] = "Taille des icônes",
            ["settings.opacity"] = "Opacité du dock",
            ["settings.menubar"] = "Barre de menu",
            ["settings.showmenubar"] = "Afficher la barre de menu",
            ["settings.startup"] = "Démarrage",
            ["settings.startwith"] = "Lancer MacDesk au démarrage de Windows",
            ["settings.save"] = "Enregistrer",
            ["settings.cancel"] = "Annuler",
            ["dock.open"] = "Ouvrir",
            ["dock.remove"] = "Retirer du dock",
            ["dock.files"] = "Explorateur de fichiers",
            ["dock.settingsapp"] = "Réglages",
            ["dock.empty"] = "Aucune application épinglée"
        };

        private static readonly Dictionary<string, string> English = new()
        {
            ["tray.settings"] = "MacDesk Settings",
            ["tray.quit"] = "Quit MacDesk",
            ["tray.restore"] = "Restore Windows taskbar",
            ["menu.settings"] = "Settings",
            ["menu.quit"] = "Quit",
            ["music.none"] = "Nothing playing",
            ["net.offline"] = "Not connected",
            ["net.wifi"] = "Wi-Fi",
            ["battery.label"] = "Battery",
            ["settings.title"] = "MacDesk Settings",
            ["settings.general"] = "General",
            ["settings.language"] = "Language",
            ["settings.taskbar"] = "Windows taskbar",
            ["settings.autohide"] = "Automatically hide the Windows taskbar",
            ["settings.dock"] = "Dock",
            ["settings.showdock"] = "Show the dock",
            ["settings.iconsize"] = "Icon size",
            ["settings.opacity"] = "Dock opacity",
            ["settings.menubar"] = "Menu bar",
            ["settings.showmenubar"] = "Show the menu bar",
            ["settings.startup"] = "Startup",
            ["settings.startwith"] = "Start MacDesk when Windows starts",
            ["settings.save"] = "Save",
            ["settings.cancel"] = "Cancel",
            ["dock.open"] = "Open",
            ["dock.remove"] = "Remove from dock",
            ["dock.files"] = "File Explorer",
            ["dock.settingsapp"] = "Settings",
            ["dock.empty"] = "No pinned app"
        };

        private static Dictionary<string, string> _strings = French;

        public static void SetLanguage(string language)
        {
            _strings = language == "en" ? English : French;
            LanguageChanged?.Invoke();
        }

        public static string T(string key)
        {
            return _strings.TryGetValue(key, out var value) ? value : key;
        }
    }
}
