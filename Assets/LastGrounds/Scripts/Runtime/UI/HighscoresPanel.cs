using UnityEngine;
using UnityEngine.UI;

namespace LastGrounds
{
    /// <summary>
    /// Menu screen with the top 10 of every mode: &lt; and &gt; switch the mode, CLEAR (pressed
    /// twice to confirm) empties the one on screen.
    /// </summary>
    public class HighscoresPanel : MonoBehaviour
    {
        [SerializeField] GameModeData[] modes = new GameModeData[0];
        [SerializeField] Text modeLabel;
        [SerializeField] Text namesColumn;
        [SerializeField] Text scoresColumn;
        [SerializeField] Text clearLabel;
        [SerializeField, Min(0.5f)] float clearConfirmTime = 3f;

        int index;
        float clearArmedUntil = -1f;
        string clearIdleText;

        GameModeData Current { get { return modes.Length > 0 ? modes[Mathf.Clamp(index, 0, modes.Length - 1)] : null; } }

        void OnEnable()
        {
            if (clearLabel != null && clearIdleText == null) clearIdleText = clearLabel.text;
            // Open on the mode that was played last, if any.
            GameModeData last = GameSession.CurrentMode;
            for (int i = 0; i < modes.Length; i++)
                if (last != null && modes[i] != null && modes[i].id == last.id) index = i;
            clearArmedUntil = -1f;
            Refresh();
        }

        void Update()
        {
            if (clearLabel != null && Time.unscaledTime >= clearArmedUntil && clearLabel.text != clearIdleText)
                clearLabel.text = clearIdleText;
            if (GameInput.PreviousWeapon()) Previous();
            else if (GameInput.NextWeapon()) Next();
        }

        public void Next()
        {
            if (modes.Length == 0) return;
            index = (index + 1) % modes.Length;
            clearArmedUntil = -1f;
            Refresh();
        }

        public void Previous()
        {
            if (modes.Length == 0) return;
            index = (index - 1 + modes.Length) % modes.Length;
            clearArmedUntil = -1f;
            Refresh();
        }

        public void Clear()
        {
            GameModeData mode = Current;
            if (mode == null) return;
            if (Time.unscaledTime >= clearArmedUntil)
            {
                clearArmedUntil = Time.unscaledTime + clearConfirmTime;
                if (clearLabel != null) clearLabel.text = "SURE?";
                return;
            }
            clearArmedUntil = -1f;
            if (clearLabel != null) clearLabel.text = clearIdleText;
            Leaderboard.Clear(mode.id);
            Refresh();
        }

        void Refresh()
        {
            GameModeData mode = Current;
            if (modeLabel != null) modeLabel.text = mode != null ? mode.displayName : string.Empty;
            if (namesColumn == null || scoresColumn == null) return;
            string names, scores;
            Leaderboard.Format(mode != null ? Leaderboard.Load(mode.id) : null, -1, Color.white, out names, out scores);
            namesColumn.text = names;
            scoresColumn.text = scores;
        }
    }
}
