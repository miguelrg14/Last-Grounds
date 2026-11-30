using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LastGrounds
{
    /// <summary>
    /// A selectable option row ("MUSIC   &lt; 7 &gt;"). Left/right (keyboard, D-pad) change the value;
    /// clicking or tapping the left half lowers it and the right half raises it.
    /// </summary>
    public class OptionStepper : Selectable, IPointerClickHandler
    {
        public enum Setting { MusicVolume, SfxVolume }

        [SerializeField] Setting setting = Setting.MusicVolume;
        [SerializeField] Text valueText;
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
            if (!IsInteractable()) return;
            Vector2 local;
            RectTransform rt = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, eventData.position, eventData.pressEventCamera, out local)) return;
            Step(local.x < rt.rect.center.x ? -1 : 1);
        }

        public void Step(int steps)
        {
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
            valueText.text = (level > 0 ? "<" : " ") + " " + level + " " + (level < 10 ? ">" : " ");
        }
    }
}
