using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class PauseScript : MonoBehaviour
{
    public GameObject pausePanel;
    void Start()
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
}
