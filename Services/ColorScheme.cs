using MudBlazor.Utilities;
using System;
using System.Linq;

namespace Bible_Blazer_PWA.Services
{
    /// <summary>
    /// Shades of the application, all of the hue of the main color the user has chosen.
    /// AppThemeProvider publishes them as CSS variables, so a new color repaints every screen at once.
    /// </summary>
    public class ColorScheme
    {
        public const string Main = "var(--app-main)";
        public const string OnMain = "var(--app-on-main)";
        public const string Link = "var(--app-link)";
        public const string TintStrong = "var(--app-tint-strong)";
        public static string Tint(int level) => $"var(--app-tint-{level})";

        // WCAG asks for 4.5 for text and for 3 for icons and large text.
        private const double LinkContrast = 5;
        private const double OnMainContrast = 3;

        public MudColor MainColor { get; }
        public MudColor OnMainColor { get; }
        /// <summary>Backing of the buttons that lie on the main color.</summary>
        private string ButtonColor => OnMainColor.ToString(MudColorOutputFormats.Hex) + "33";
        public MudColor LinkColor { get; }
        public MudColor TintStrongColor { get; }
        public MudColor[] TintColors { get; }

        public ColorScheme(string mainColor)
        {
            MainColor = new MudColor(mainColor);
            var white = new MudColor("#ffffff");

            // Full saturation makes light shades glaring.
            TintColors = new[] { Shade(0.5, 0.94), Shade(0.5, 0.965), white };
            TintStrongColor = Shade(0.4, 0.89);
            OnMainColor = Contrast(white, MainColor) >= OnMainContrast ? white : Shade(0.6, 0.13);
            LinkColor = LightestReadable(TintColors[0]);
        }

        public string ToCss()
        {
            var tints = TintColors.Select((color, index) => $"--app-tint-{index + 1}:{color.Value};");
            return $":root{{--app-main:{MainColor.Value};--app-on-main:{OnMainColor.Value};--app-button:{ButtonColor};--app-link:{LinkColor.Value};"
                + $"--app-tint-strong:{TintStrongColor.Value};{string.Concat(tints)}}}";
        }

        private MudColor Shade(double maxSaturation, double lightness) =>
            new(MainColor.H, Math.Min(MainColor.S, maxSaturation), lightness, 1.0);

        // The lightest one, because a very dark link would look like the text around it.
        private MudColor LightestReadable(MudColor background)
        {
            for (double lightness = 0.5; lightness > 0; lightness -= 0.01)
            {
                var color = new MudColor(MainColor.H, MainColor.S, lightness, 1.0);
                if (Contrast(color, background) >= LinkContrast)
                    return color;
            }
            return new MudColor("#000000");
        }

        public static double Contrast(MudColor first, MudColor second)
        {
            double a = Luminance(first), b = Luminance(second);
            return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
        }

        private static double Luminance(MudColor color)
        {
            static double Channel(byte value)
            {
                double c = value / 255.0;
                return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
            }
            return 0.2126 * Channel(color.R) + 0.7152 * Channel(color.G) + 0.0722 * Channel(color.B);
        }
    }
}
