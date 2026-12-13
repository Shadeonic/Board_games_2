using TMPro;
using UnityEngine;

public class LeaderboardRow : MonoBehaviour
{
    public TMP_Text rankText, nameText, pointsText, timeText;
    public Color lossColor = new Color(0.6f, 0.6f, 0.6f);   // losses are shown in grey

    public void Set(int rank, LeaderboardEntry e)
    {
        string name = e.name;

        // chess rows also show the result and difficulty, e.g. "Marks (Win, Hard)"
        if (e.GameName == "Chess")
            name += "  (" + e.result + ", " + e.difficulty + ")";

        if (rankText != null) rankText.text = rank.ToString();
        if (nameText != null)
        {
            nameText.text = name;
            nameText.color = e.won ? Color.white : lossColor;
        }
        if (pointsText != null) pointsText.text = e.points.ToString();
        if (timeText != null) timeText.text = LeaderboardData.FormatTime(e.time);
    }
}