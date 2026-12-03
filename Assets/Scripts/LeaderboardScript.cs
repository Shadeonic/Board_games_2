using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardScript : MonoBehaviour
{
    public Transform content;           // where rows go (under the RANK/NAME/TIME header)
    public LeaderboardRow rowPrefab;
    public TMP_InputField searchInput;
    public Button findButton;
    public TMP_Text emptyText;          // optional: "No results"

    List<LeaderboardEntry> entries;

    void Start()
    {
        entries = LeaderboardData.Load();

        findButton.onClick.AddListener(Search);
        searchInput.onSubmit.AddListener(_ => Search());   // Enter also searches

        Show("");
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
            row.Set(i + 1, entries[i].name, entries[i].time);
            shown++;
        }

        if (emptyText != null)
            emptyText.gameObject.SetActive(shown == 0);
    }
}