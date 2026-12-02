using UnityEngine;
using UnityEngine.EventSystems;

public class OverlaySceneFix : MonoBehaviour
{
    void Awake()
    {
        if (!SceneChangerScript.openedFromGame) return;

        foreach (AudioListener l in FindObjectsByType<AudioListener>(FindObjectsSortMode.None))
            if (l.gameObject.scene == gameObject.scene) l.enabled = false;

        foreach (EventSystem e in FindObjectsByType<EventSystem>(FindObjectsSortMode.None))
            if (e.gameObject.scene == gameObject.scene) e.gameObject.SetActive(false);
    }
}