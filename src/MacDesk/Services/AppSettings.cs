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

        public bool StartWithWindows { get; set; }

        public List<string> PinnedApps { get; set; } = new()
        {
            "explorer.exe",
            "msedge.exe",
            "ms-settings:"
        };
    }
}
