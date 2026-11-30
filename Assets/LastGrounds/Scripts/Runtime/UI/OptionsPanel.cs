using UnityEngine;
using UnityEngine.UI;

namespace LastGrounds
{
    /// <summary>Fullscreen toggle (volume rows are <see cref="OptionStepper"/>s).</summary>
    public class OptionsPanel : MonoBehaviour
    {
        [SerializeField] Text fullscreenLabel;

        void OnEnable()
        {
            SetLabel(Screen.fullScreen);
        }

        public void ToggleFullscreen()
        {
            bool target = !Screen.fullScreen;
            GameSettings.Fullscreen = target;
            // Screen.fullScreen only changes at the end of the frame: show the requested state.
            SetLabel(target);
        }

        void SetLabel(bool on)
        {
            if (fullscreenLabel != null) fullscreenLabel.text = "FULLSCREEN " + (on ? "ON" : "OFF");
        }
    }
}
