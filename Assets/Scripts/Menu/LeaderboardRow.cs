using TMPro;
using UnityEngine;

public class LeaderboardRow : MonoBehaviour
{
    public TMP_Text rankText, nameText, pointsText, timeText;

    public void Set(int rank, LeaderboardEntry e)
    {
        if (rankText != null) rankText.text = rank.ToString();
        if (nameText != null) nameText.text = e.name;
        if (pointsText != null) pointsText.text = e.points.ToString();
        if (timeText != null) timeText.text = LeaderboardData.FormatTime(e.time);
    }
}