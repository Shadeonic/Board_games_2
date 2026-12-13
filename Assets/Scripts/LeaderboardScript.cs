using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shows the results of ONE game at a time (Circus or Chess), with search and reset.
public class LeaderboardScript : MonoBehaviour
{
    [Header("List")]
    public Transform content;           // where rows go
    public LeaderboardRow rowPrefab;
    public TMP_Text emptyText;          // optional: "No results"

    [Header("Search")]
    public TMP_InputField searchInput;
    public Button findButton;

    [Header("Game tabs")]
    public Button circusTab;
    public Button chessTab;
    public TMP_Text gameTitleText;      // optional: shows "CIRCUS" / "CHESS"

    [Header("Reset")]
    public Button resetButton;
    public ConfirmDialog dialog;        // optional: asks "Are you sure?"

    string currentGame = "Circus";
    List<LeaderboardEntry> entries = new List<LeaderboardEntry>();

    void Start()
    {
        findButton.onClick.AddListener(Search);
        searchInput.onSubmit.AddListener(_ => Search());   // Enter also searches

        if (circusTab != null) circusTab.onClick.AddListener(() => SwitchGame("Circus"));
        if (chessTab != null) chessTab.onClick.AddListener(() => SwitchGame("Chess"));
        if (resetButton != null) resetButton.onClick.AddListener(OnResetClicked);

        SwitchGame("Circus");
    }

    void SwitchGame(string game)
    {
        currentGame = game;
        entries = LeaderboardData.LoadGame(game);   // only this game's results, already sorted by points

        if (gameTitleText != null) gameTitleText.text = game.ToUpper();

        // the active tab can't be clicked again, so you can see which one is selected
        if (circusTab != null) circusTab.interactable = game != "Circus";
        if (chessTab != null) chessTab.interactable = game != "Chess";

        Show(searchInput.text);
    }

    void Search()
    {
        Show(searchInput.text);
    }

    void Show(string filter)
    {
        foreach (Transform child in content)
            Destroy(child.gameObject);   // remove old rows

        filter = filter.Trim().ToLower();
        int shown = 0;

        for (int i = 0; i < entries.Count; i++)
        {
            if (filter != "" && !entries[i].name.ToLower().Contains(filter))
                continue;   // doesn't match the search, skip

            LeaderboardRow row = Instantiate(rowPrefab, content);
            row.Set(i + 1, entries[i]);   // rank within this game, even when searching
            shown++;
        }

        if (emptyText != null)
            emptyText.gameObject.SetActive(shown == 0);
    }

    // ---------- Reset ----------

    void OnResetClicked()
    {
        if (dialog == null)
        {
            ResetResults();
            return;
        }

        dialog.Ask("Delete all " + currentGame + " results?\nThis cannot be undone.",
                   "Yes", ResetResults,
                   "No", null);
    }

    void ResetResults()
    {
        LeaderboardData.ClearGame(currentGame);   // only this game; the other game's results stay
        entries.Clear();
        searchInput.text = "";
        Show("");
    }
}