using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LastGrounds
{
    /// <summary>
    /// A selectable option row ("MUSIC   &lt; 7 &gt;"). Left/right (keyboard, D-pad) change the value.
    /// With the mouse or a finger, the "&lt;" and "&gt;" arrows have their own hit areas
    /// (<see cref="OptionStepperArrow"/>); a click elsewhere on the row lowers the value if it lands
    /// left of the number and raises it if it lands right of it.
    /// </summary>
    public class OptionStepper : Selectable, IPointerClickHandler
    {
        public enum Setting { MusicVolume, SfxVolume }

        [SerializeField] Setting setting = Setting.MusicVolume;
        [SerializeField] Text valueText;
        [SerializeField] Text lessText;
        [SerializeField] Text moreText;
        [SerializeField] AudioClip preview;

        protected override void OnEnable()
        {
            base.OnEnable();
            Refresh();
        }

        public override void OnMove(AxisEventData eventData)
        {
            if (eventData.moveDir == MoveDirection.Left) { Step(-1); eventData.Use(); }
            else if (eventData.moveDir == MoveDirection.Right) { Step(1); eventData.Use(); }
            else base.OnMove(eventData);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsInteractable() || eventData.button != PointerEventData.InputButton.Left) return;
            // Split at the number, not at the middle of the row: the arrows sit on the right-hand side,
            // so splitting at the middle made the "<" arrow raise the volume.
            RectTransform pivot = valueText != null ? valueText.rectTransform : (RectTransform)transform;
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(pivot, eventData.position, eventData.pressEventCamera, out local)) return;
            Step(local.x < pivot.rect.center.x ? -1 : 1);
        }

        public void Step(int steps)
        {
            if (!IsInteractable()) return;
            EventSystem es = EventSystem.current;
            if (es != null) es.SetSelectedGameObject(gameObject);
            if (setting == Setting.MusicVolume) GameSettings.MusicVolume += steps * 0.1f;
            else
            {
                GameSettings.SfxVolume += steps * 0.1f;
                if (preview != null) AudioManager.PlaySfx(preview);
            }
            Refresh();
        }

        void Refresh()
        {
            if (valueText == null) return;
            float v = setting == Setting.MusicVolume ? GameSettings.MusicVolume : GameSettings.SfxVolume;
            int level = Mathf.RoundToInt(v * 10f);
            valueText.text = level.ToString();
            if (lessText != null) lessText.enabled = level > 0;
            if (moreText != null) moreText.enabled = level < 10;
        }
    }
}
