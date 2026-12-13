using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Security.Cryptography;
using System.Text;

// Hidden developer panel: Ctrl + Shift + F12 opens/closes it.
// There is no button for it anywhere, so normal players won't find it.
public class AdminPanel : MonoBehaviour
{
    public GameObject panel;        // the panel itself (hidden at start)
    public ChessGame game;

    [Header("Controls (optional, leave empty if you don't use one)")]
    public Slider skillSlider;      // 0–20
    public Slider depthSlider;      // 1–20
    public Slider moveTimeSlider;   // milliseconds
    public TMP_Text infoText;
    [Tooltip("SHA-256 hash of the admin password (lowercase hex)")]
    public string passwordHash = "";

    static bool unlocked;                            // stays unlocked until the game closes
    StringBuilder typed = new StringBuilder();

    void Start()
    {
        panel.SetActive(false);

        SetupSlider(skillSlider, 0, 20, v => game.botSkill = (int)v);
        SetupSlider(depthSlider, 1, 20, v => game.botDepth = (int)v);
        SetupSlider(moveTimeSlider, 50, 3000, v => game.botMoveTimeMs = (int)v);
    }

    void Update()
    {
        ReadPassword();

        bool ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
        bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        // the combo only works after the password was entered
        if (unlocked && ctrl && shift && Input.GetKeyDown(KeyCode.F12))
            Toggle();
    }

    // Collects typed letters. Enter = check them against the hash.
    void ReadPassword()
    {
        foreach (char c in Input.inputString)
        {
            if (c == '\b')                       // Backspace
            {
                if (typed.Length > 0) typed.Length--;
            }
            else if (c == '\n' || c == '\r')     // Enter
            {
                if (Sha256(typed.ToString()) == passwordHash.Trim().ToLower())
                    unlocked = true;
                typed.Clear();                   // start fresh after every Enter
            }
            else
            {
                typed.Append(c);
                if (typed.Length > 64) typed.Remove(0, typed.Length - 64);   // don't grow forever
            }
        }
    }

    // Text → SHA-256 → 64 hex characters (same as sha256sum in Git Bash)
    static string Sha256(string text)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes) sb.Append(b.ToString("x2"));   // each byte as 2 hex characters
            return sb.ToString();
        }
    }

    void Toggle()
    {
        bool show = !panel.activeSelf;
        panel.SetActive(show);
        if (show) RefreshUI();
    }

    // ---------- Buttons ----------

    public void WeakestBot()   { SetBot(0, 1, 50); }
    public void NormalBot()    { SetBot(5, 5, 500); }
    public void StrongestBot() { SetBot(20, 20, 2000); }

    public void SetBot(int skill, int depth, int moveTimeMs)
    {
        game.botSkill = skill;
        game.botDepth = depth;
        game.botMoveTimeMs = moveTimeMs;
        RefreshUI();
    }

    // ---------- UI ----------

    void SetupSlider(Slider slider, float min, float max, System.Action<float> onChange)
    {
        if (slider == null) return;
        slider.minValue = min;
        slider.maxValue = max;
        slider.wholeNumbers = true;
        slider.onValueChanged.AddListener(v => { onChange(v); RefreshUI(); });
    }

    void RefreshUI()
    {
        if (skillSlider != null) skillSlider.SetValueWithoutNotify(game.botSkill);
        if (depthSlider != null) depthSlider.SetValueWithoutNotify(game.botDepth);
        if (moveTimeSlider != null) moveTimeSlider.SetValueWithoutNotify(game.botMoveTimeMs);

        if (infoText != null)
            infoText.text = "ADMIN\nSkill: " + game.botSkill +
                            "\nDepth: " + game.botDepth +
                            "\nTime: " + game.botMoveTimeMs + " ms";
    }

    public void RemoveEnemyPieces()
    {
        game.AdminRemoveEnemyPieces();
    }
}
