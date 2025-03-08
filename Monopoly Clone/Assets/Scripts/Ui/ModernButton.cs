using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui
{
    /// <summary>
    /// Restyles a stock Unity button: rounded fill, flat accent colour and
    /// a smooth hover / press reaction. Added at runtime by
    /// <see cref="UiThemeApplier"/>, so no prefab rewiring is required.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class ModernButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler
    {
        private Image _fill;
        private Color _baseColour;
        private Vector3 _baseScale;

        private bool _hovered;
        private bool _pressed;

        public void Initialise(Color accent)
        {
            _fill = GetComponent<Image>();
            _baseColour = accent;
            _baseScale = transform.localScale;

            if (_fill != null)
            {
                _fill.sprite = RoundedRectSprite.Get();
                _fill.type = Image.Type.Sliced;
                _fill.pixelsPerUnitMultiplier = 2.8f;
                _fill.color = accent;
            }

            // The stock ColorTint transition fights the lerp below.
            GetComponent<Button>().transition = Selectable.Transition.None;

            var label = GetComponentInChildren<TMP_Text>();
            if (label != null)
            {
                label.color = UiTheme.TextPrimary;
                label.fontStyle |= FontStyles.Bold;
                label.characterSpacing = 2f;
            }
        }

        private void Update()
        {
            if (_fill == null)
            {
                return;
            }

            var targetColour = _pressed ? UiTheme.AccentPressed
                : _hovered ? Color.Lerp(_baseColour, Color.white, 0.14f)
                : _baseColour;

            var targetScale = _baseScale * (_pressed ? UiTheme.PressedScale
                : _hovered ? UiTheme.HoverScale
                : 1f);

            var step = Time.unscaledDeltaTime * UiTheme.TransitionSpeed;

            _fill.color = Color.Lerp(_fill.color, targetColour, step);
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, step);
        }

        public void OnPointerEnter(PointerEventData eventData) => _hovered = true;
        public void OnPointerExit(PointerEventData eventData) => _hovered = _pressed = false;
        public void OnPointerDown(PointerEventData eventData) => _pressed = true;
        public void OnPointerUp(PointerEventData eventData) => _pressed = false;
    }
}
