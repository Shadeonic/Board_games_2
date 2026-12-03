using UnityEngine;
using UnityEngine.UI;

public class PauseScript : MonoBehaviour
{
    public GameObject pausePanel;
    public Image backdrop;
    public float normalAlpha = 210;

    void Start()
    {
        SetPaused(false);
    }

    void Update()
    {
        // Escape only works when Settings/Leaderboard isn't open on top
        if (Input.GetKeyDown(KeyCode.Escape) && !SceneChangerScript.openedFromGame)
            pause();
        
        if (backdrop != null)
            {
                Color c = backdrop.color;
                float alpha = SceneChangerScript.openedFromGame ? 255f : normalAlpha;
                c.a = alpha / 255f;   // in code, alpha goes from 0 to 1, not 0 to 255
                backdrop.color = c;
            }
    }

    public void pause()   // same name as before, so your button still works
    {
        SetPaused(!pausePanel.activeSelf);
    }

    void SetPaused(bool paused)
    {
        pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
    }
}