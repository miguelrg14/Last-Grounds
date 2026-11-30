using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastGrounds
{
    /// <summary>
    /// Game over / victory screen: enter a name, see the mode's top 10, clear it (C or the
    /// CLEAR button, pressed twice to confirm), Esc returns to the menu.
    /// One scene replaces the five MenuGameOverX rooms.
    /// </summary>
    public class GameOverController : MonoBehaviour
    {
        [SerializeField] GameModeData fallbackMode;
        [SerializeField] Text titleText;
        [SerializeField] Text modeText;
        [SerializeField] Text resultText;
        [SerializeField] GameObject entryRoot;
        [SerializeField] InputField nameInput;
        [SerializeField] Text namesColumn;
        [SerializeField] Text scoresColumn;
        [SerializeField] Selectable menuButton;
        [SerializeField] Text clearLabel;
        [SerializeField] Color highlightColor = new Color(0.83f, 0.94f, 0f, 1f);
        [SerializeField, Min(1)] int maxNameLength = 8;
        [SerializeField, Min(0.5f)] float clearConfirmTime = 3f;

        [Header("Audio")]
        [SerializeField] AudioClip defeatMusic;
        [SerializeField] AudioClip defeatSting;
        [SerializeField] AudioClip victoryMusic;

        RunResult result;
        GameModeData mode;
        int highlightRank = -1;
        float clearArmedUntil = -1f;
        string clearIdleText;

        bool EntryOpen { get { return entryRoot != null && entryRoot.activeSelf; } }
        bool ClearArmed { get { return Time.unscaledTime < clearArmedUntil; } }

        void Start()
        {
            Time.timeScale = 1f;
            result = GameSession.LastResult;
            mode = result != null && result.mode != null ? result.mode
                : (GameSession.CurrentMode != null ? GameSession.CurrentMode : fallbackMode);

            bool victory = result != null && result.victory;
            if (titleText != null && victory && mode != null) titleText.text = mode.victoryMessage;
            if (clearLabel != null) clearIdleText = clearLabel.text;

            if (victory) AudioManager.PlayMusic(victoryMusic);
            else
            {
                AudioManager.PlayMusic(defeatMusic);
                if (result != null) AudioManager.PlaySfx(defeatSting);
            }

            if (modeText != null) modeText.text = mode != null ? mode.displayName : string.Empty;
            if (resultText != null)
                resultText.text = result != null ? result.score + " PTS  " + GameSession.FormatTime(result.time) : string.Empty;

            bool canRecord = result != null && !result.recorded && mode != null;
            if (entryRoot != null) entryRoot.SetActive(canRecord);
            if (nameInput != null)
            {
                nameInput.characterLimit = maxNameLength;
                nameInput.text = string.Empty; // every run starts with an empty name
                nameInput.onValidateInput = ValidateChar;
            }

            Refresh();
            UISelection.SelectNextFrame(this, canRecord ? (Selectable)nameInput : menuButton);
        }

        void Update()
        {
            if (clearLabel != null && !ClearArmed && clearLabel.text != clearIdleText) clearLabel.text = clearIdleText;

            bool typing = nameInput != null && nameInput.isFocused;
            if (EntryOpen && GameInput.SubmitPressed())
            {
                SaveEntry();
                return;
            }
            if (typing) return;

            if (GameInput.BackPressed())
            {
                BackToMenu();
                return;
            }
            if (GameInput.ClearPressed()) ClearList();

            UISelection.Ensure(menuButton);
        }

        static char ValidateChar(string text, int index, char c)
        {
            if (char.IsLetterOrDigit(c) || c == ' ' || c == '-' || c == '_') return char.ToUpperInvariant(c);
            return '\0';
        }

        public void SaveEntry()
        {
            if (!EntryOpen || result == null || mode == null) return;

            string playerName = nameInput != null ? nameInput.text.Trim() : string.Empty;
            if (playerName.Length == 0) playerName = "SURVIVOR";

            highlightRank = Leaderboard.Add(mode.id, playerName, result.score, result.time);
            result.recorded = true;
            entryRoot.SetActive(false);
            Refresh();
            UISelection.SelectNextFrame(this, menuButton);
        }

        /// <summary>C key or CLEAR button: the first press asks for confirmation, the second clears.</summary>
        public void ClearList()
        {
            if (mode == null) return;
            if (!ClearArmed)
            {
                clearArmedUntil = Time.unscaledTime + clearConfirmTime;
                if (clearLabel != null) clearLabel.text = "SURE?";
                return;
            }

            clearArmedUntil = -1f;
            if (clearLabel != null) clearLabel.text = clearIdleText;
            Leaderboard.Clear(mode.id);
            highlightRank = -1;
            Refresh();
        }

        public void BackToMenu()
        {
            GameSession.SkipTitle = true;
            SceneManager.LoadScene(SceneNames.Menu);
        }

        void Refresh()
        {
            if (namesColumn == null || scoresColumn == null) return;
            string names, scores;
            Leaderboard.Format(mode != null ? Leaderboard.Load(mode.id) : null, highlightRank, highlightColor, out names, out scores);
            namesColumn.text = names;
            scoresColumn.text = scores;
        }
    }
}
