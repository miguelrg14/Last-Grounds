using UnityEngine;
using UnityEngine.EventSystems;

namespace LastGrounds
{
    /// <summary>
    /// Hit area of one arrow of an <see cref="OptionStepper"/>: clicking or tapping it steps the value
    /// down ("&lt;", direction -1) or up ("&gt;", direction +1). Needs a raycast-target Graphic on the same object.
    /// </summary>
    public class OptionStepperArrow : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] OptionStepper stepper;
        [SerializeField] int direction = 1;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (stepper != null) stepper.Step(direction);
        }
    }
}
