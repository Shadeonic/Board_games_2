using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class PauseScript : MonoBehaviour
{
    public GameObject pausePanel;
    void Awake()
    {
        if (pausePanel == null)
        {
            pausePanel = GameObject.Find("pausePanel");
        }
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // pause panel
            pausePanel.SetActive(!pausePanel.activeSelf);
        }
    }

    public void pause()
    {
        pausePanel.SetActive(!pausePanel.activeSelf);
    }
}
