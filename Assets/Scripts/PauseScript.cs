using UnityEngine;

public class PauseScript : MonoBehaviour
{
    public GameObject pausePanel;

    void Start()
    {
        SetPaused(false);
    }

    void Update()
    {
        // Escape only works when Settings/Leaderboard isn't open on top
        if (Input.GetKeyDown(KeyCode.Escape) && !SceneChangerScript.openedFromGame)
            pause();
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