using UnityEngine;

namespace Ui
{
    /// <summary>
    /// Central palette for the refreshed interface. The original build
    /// scattered inline colour tags through the Ui scripts, so every
    /// colour now lives here instead.
    /// </summary>
    public static class UiTheme
    {
        public static readonly Color Surface = Hex("1B2432");
        public static readonly Color SurfaceRaised = Hex("252F40");
        public static readonly Color Accent = Hex("3DD68C");
        public static readonly Color AccentPressed = Hex("2FB474");
        public static readonly Color Danger = Hex("F2545B");
        public static readonly Color Money = Hex("F5C451");
        public static readonly Color TextPrimary = Hex("F4F7FB");
        public static readonly Color TextMuted = Hex("93A1B5");

        public const float CornerRadius = 14f;
        public const float HoverScale = 1.04f;
        public const float PressedScale = 0.97f;
        public const float TransitionSpeed = 12f;

        /// <summary>Wraps text in a TextMeshPro colour tag.</summary>
        public static string Tint(string value, Color colour)
        {
            return $"<color=#{ColorUtility.ToHtmlStringRGB(colour)}>{value}</color>";
        }

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var colour);
            return colour;
        }
    }
}
