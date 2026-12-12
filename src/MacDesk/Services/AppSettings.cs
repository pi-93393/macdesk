using System.Collections.Generic;

namespace MacDesk.Services
{
    public sealed class AppSettings
    {
        public string Language { get; set; } = "fr";

        public bool ShowMenuBar { get; set; } = true;

        public bool ShowDock { get; set; } = true;

        public bool AutoHideTaskbar { get; set; } = true;

        public int DockIconSize { get; set; } = 52;

        public int DockOpacityPercent { get; set; } = 65;

        public string DockPosition { get; set; } = "bottom";

        public int MagnificationPercent { get; set; } = 128;

        public string AccentColor { get; set; } = "#FF1C1818";

        public bool ShowMusicWidget { get; set; } = true;

        public bool ShowNetworkWidget { get; set; } = true;

        public bool ShowBattery { get; set; } = true;

        public bool ClockSeconds { get; set; }

        public bool StartWithWindows { get; set; }

        public List<string> PinnedApps { get; set; } = new()
        {
            "explorer.exe",
            "msedge.exe",
            "ms-settings:"
        };
    }
}
