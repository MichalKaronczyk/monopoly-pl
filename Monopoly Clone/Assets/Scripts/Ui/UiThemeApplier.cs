using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ui
{
    /// <summary>
    /// Walks the canvas once on startup and applies the refreshed look:
    /// rounded panels, modern buttons and Polish labels. Doing this in
    /// code keeps the change reviewable, instead of burying it in the
    /// serialised scene file.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class UiThemeApplier : MonoBehaviour
    {
        [SerializeField] private bool translateLabels = true;

        private void Awake()
        {
            foreach (var canvas in FindObjectsOfType<Canvas>())
            {
                StylePanels(canvas);
                StyleButtons(canvas);

                if (translateLabels)
                {
                    TranslateLabels(canvas);
                }
            }
        }

        private static void StylePanels(Canvas canvas)
        {
            foreach (var image in canvas.GetComponentsInChildren<Image>(true))
            {
                // Buttons get their own treatment, and anything already
                // showing artwork (tile images, tokens) is left alone.
                if (image.GetComponent<Button>() != null || image.sprite != null)
                {
                    continue;
                }

                image.sprite = RoundedRectSprite.Get();
                image.type = Image.Type.Sliced;
                image.pixelsPerUnitMultiplier = 2.8f;
                image.color = new Color(UiTheme.SurfaceRaised.r, UiTheme.SurfaceRaised.g,
                    UiTheme.SurfaceRaised.b, 0.94f);
            }
        }

        private static void StyleButtons(Canvas canvas)
        {
            foreach (var button in canvas.GetComponentsInChildren<Button>(true))
            {
                if (button.GetComponent<ModernButton>() != null)
                {
                    continue;
                }

                var accent = IsQuitButton(button) ? UiTheme.Danger : UiTheme.Accent;
                button.gameObject.AddComponent<ModernButton>().Initialise(accent);
            }
        }

        private static bool IsQuitButton(Button button)
        {
            if (button.GetComponent<QuitGame>() != null)
            {
                return true;
            }

            var label = button.GetComponentInChildren<TMP_Text>();

            return label != null && (label.text.Trim() == "Quit" || label.text.Trim() == Lang.Quit);
        }

        private static void TranslateLabels(Canvas canvas)
        {
            foreach (var label in canvas.GetComponentsInChildren<TMP_Text>(true))
            {
                var current = label.text.Trim();

                foreach (var (english, polish) in Lang.SceneLabels)
                {
                    if (current != english)
                    {
                        continue;
                    }

                    label.text = polish;
                    break;
                }

                label.color = UiTheme.TextPrimary;
            }
        }
    }
}
