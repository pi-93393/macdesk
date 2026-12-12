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
            ["tray.toggle"] = "Afficher / masquer la barre des tâches",
            ["tray.quit"] = "Quitter MacDesk",
            ["tray.restore"] = "Restaurer la barre des tâches Windows",
            ["chip.taskbar.show"] = "Afficher la barre des tâches Windows",
            ["chip.taskbar.hide"] = "Masquer la barre des tâches Windows",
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
            ["settings.autohide"] = "Masquer la barre des tâches au lancement (tu peux aussi utiliser le bouton dans la barre de menu)",
            ["settings.dock"] = "Dock",
            ["settings.showdock"] = "Afficher le dock",
            ["settings.position"] = "Position du dock",
            ["settings.pos.bottom"] = "Bas",
            ["settings.pos.left"] = "Gauche",
            ["settings.pos.right"] = "Droite",
            ["settings.iconsize"] = "Taille des icônes",
            ["settings.magnify"] = "Agrandissement au survol",
            ["settings.accent"] = "Couleur d'accent",
            ["settings.opacity"] = "Opacité du dock",
            ["settings.menubar"] = "Barre de menu",
            ["settings.showmenubar"] = "Afficher la barre de menu",
            ["settings.showmusic"] = "Widget musique",
            ["settings.shownetwork"] = "Widget réseau / Wi-Fi",
            ["settings.showbattery"] = "Widget batterie",
            ["settings.clockseconds"] = "Afficher les secondes sur l'horloge",
            ["settings.startup"] = "Démarrage",
            ["settings.startwith"] = "Lancer MacDesk au démarrage de Windows",
            ["settings.save"] = "Enregistrer",
            ["settings.cancel"] = "Annuler",
            ["dock.open"] = "Ouvrir",
            ["dock.remove"] = "Retirer du dock",
            ["dock.minimize"] = "Réduire",
            ["dock.restore"] = "Restaurer",
            ["dock.close"] = "Fermer",
            ["dock.files"] = "Explorateur de fichiers",
            ["dock.settingsapp"] = "Réglages",
            ["dock.empty"] = "Aucune application épinglée"
        };

        private static readonly Dictionary<string, string> English = new()
        {
            ["tray.settings"] = "MacDesk Settings",
            ["tray.toggle"] = "Show / hide the Windows taskbar",
            ["tray.quit"] = "Quit MacDesk",
            ["tray.restore"] = "Restore Windows taskbar",
            ["chip.taskbar.show"] = "Show the Windows taskbar",
            ["chip.taskbar.hide"] = "Hide the Windows taskbar",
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
            ["settings.autohide"] = "Hide the taskbar on launch (you can also use the button in the menu bar)",
            ["settings.dock"] = "Dock",
            ["settings.showdock"] = "Show the dock",
            ["settings.position"] = "Dock position",
            ["settings.pos.bottom"] = "Bottom",
            ["settings.pos.left"] = "Left",
            ["settings.pos.right"] = "Right",
            ["settings.iconsize"] = "Icon size",
            ["settings.magnify"] = "Hover magnification",
            ["settings.accent"] = "Accent color",
            ["settings.opacity"] = "Dock opacity",
            ["settings.menubar"] = "Menu bar",
            ["settings.showmenubar"] = "Show the menu bar",
            ["settings.showmusic"] = "Music widget",
            ["settings.shownetwork"] = "Network / Wi-Fi widget",
            ["settings.showbattery"] = "Battery widget",
            ["settings.clockseconds"] = "Show seconds on the clock",
            ["settings.startup"] = "Startup",
            ["settings.startwith"] = "Start MacDesk when Windows starts",
            ["settings.save"] = "Save",
            ["settings.cancel"] = "Cancel",
            ["dock.open"] = "Open",
            ["dock.remove"] = "Remove from dock",
            ["dock.minimize"] = "Minimize",
            ["dock.restore"] = "Restore",
            ["dock.close"] = "Close",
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
