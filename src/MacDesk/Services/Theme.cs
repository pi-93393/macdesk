using System.Windows.Media;

namespace MacDesk.Services
{
    public static class Theme
    {
        public static Color AccentColor
        {
            get
            {
                try
                {
                    return (Color)ColorConverter.ConvertFromString(SettingsService.Current.AccentColor);
                }
                catch
                {
                    return Color.FromRgb(0x1C, 0x18, 0x18);
                }
            }
        }

        public static SolidColorBrush AccentBrush(byte alpha)
        {
            var color = AccentColor;
            color.A = alpha;
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }

        public static SolidColorBrush HoverBrush()
        {
            var brush = new SolidColorBrush(Color.FromArgb(34, 255, 255, 255));
            brush.Freeze();
            return brush;
        }
    }
}
