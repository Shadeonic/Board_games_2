using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System;

public class SceneChangerScript : MonoBehaviour
{
    public SaveLoadScript saveLoadScript;
    public FadeScript fadeScript;

    public void CloseGame()
    {
        StartCoroutine(Delay("quit", -1, "", -1));
    }

    public IEnumerator Delay(string action, int charIndex, string playerName, int playerCount)
    {
        Time.timeScale = 1f;
        if (string.Equals(action, "quit", StringComparison.OrdinalIgnoreCase)) {
            yield return new WaitForSeconds(0.5f);
            PlayerPrefs.DeleteAll();

            // if (UnityEditor.EditorApplication.isPlaying)
            //    UnityEditor.EditorApplication.isPlaying = false;
            // else
            // {
                yield return fadeScript.FadeOut(0.1f);
                Application.Quit();
            // }
        } else if (string.Equals(action, "play", StringComparison.OrdinalIgnoreCase))
        {
            yield return fadeScript.FadeOut(0.1f);
            saveLoadScript.SavePlayerData(charIndex, playerName, playerCount);
            SceneManager.LoadScene(2, LoadSceneMode.Single);
        } else if (string.Equals(action, "chess", StringComparison.OrdinalIgnoreCase))
        {
            yield return fadeScript.FadeOut(0.1f);
            saveLoadScript.SavePlayerData(charIndex, playerName, playerCount);
            SceneManager.LoadScene(4, LoadSceneMode.Single);
        }
        else if (string.Equals(action, "menu", StringComparison.OrdinalIgnoreCase))
        {
            yield return fadeScript.FadeOut(0.1f);
            SceneManager.LoadScene(0, LoadSceneMode.Single);
        } else if (string.Equals(action, "settings", StringComparison.OrdinalIgnoreCase))
        {
            yield return fadeScript.FadeOut(0.1f);
            SceneManager.LoadScene(1, LoadSceneMode.Single);
        }
        else if (string.Equals(action, "leaderboard", StringComparison.OrdinalIgnoreCase))
        {
            yield return fadeScript.FadeOut(0.1f);
            SceneManager.LoadScene(3, LoadSceneMode.Single);
        } else if (string.Equals(action, "restart", StringComparison.OrdinalIgnoreCase))
        {
            yield return fadeScript.FadeOut(0.1f);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single);
        }
    }

    public void ToMainMenu()
    {
        StartCoroutine(Delay("menu", -1, "", -1));
    }

    public void ToSettings()
    {
        StartCoroutine(Delay("settings", -1, "", -1));
    }

    public void ToLeaderboard()
    {
        StartCoroutine(Delay("leaderboard", -1, "", -1));
    }

    public static bool openedFromGame = false;

    // Pause menu buttons call these
    public void OpenSettingsOverGame()
    {
        openedFromGame = true;
        SceneManager.LoadScene(1, LoadSceneMode.Additive);
    }

    public void OpenLeaderboardOverGame()
    {
        openedFromGame = true;
        SceneManager.LoadScene(3, LoadSceneMode.Additive);
    }

    // The <-- arrow in Settings AND Leaderboard calls this
    public void Back()
    {
        if (openedFromGame)
            StartCoroutine(CloseOverlay());
        else
            ToMainMenu();
    }

    IEnumerator CloseOverlay()
    {
        yield return fadeScript.FadeOut(0.05f);   // Settings fades to black

        // find the FadeScript that belongs to the GAME scene (not this one)
        FadeScript gameFade = null;
        foreach (FadeScript f in FindObjectsByType<FadeScript>(FindObjectsSortMode.None))
            if (f.gameObject.scene != gameObject.scene) gameFade = f;

        if (gameFade != null)
            gameFade.StartCoroutine(gameFade.FadeIn(0.03f));   // game fades back in

        openedFromGame = false;
        SceneManager.UnloadSceneAsync(gameObject.scene);
    }

    public void RestartGame()
    {
        StartCoroutine(Delay("restart", -1, "", -1));
    }
}


// Fonā jāpievieno animēti mākoņi, kas lidinās apkārt
/* Jāizstrādā jauna aina priekš Settings ar:
 * 1) Iespēju mainīt mūzikas skaļumu
 * 2) Iespēju mainīt skaņas efektu skaļumu
 * 3) Pārslēgt manuāli dziesmu
 * 4) Mainīt spēles rezulūciju
 * 5) Mainīt spēles kvalitāti
 * 6) Viena paša izdomāta funkcionalitāte
 * 7) Poga, kas atgriež uz galveno izvēlni
 */