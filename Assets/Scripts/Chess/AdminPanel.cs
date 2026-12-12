using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

    void Start()
    {
        panel.SetActive(false);

        SetupSlider(skillSlider, 0, 20, v => game.botSkill = (int)v);
        SetupSlider(depthSlider, 1, 20, v => game.botDepth = (int)v);
        SetupSlider(moveTimeSlider, 50, 3000, v => game.botMoveTimeMs = (int)v);
    }

    void Update()
    {
        bool ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
        bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        if (ctrl && shift && Input.GetKeyDown(KeyCode.F12))
            Toggle();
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
}
