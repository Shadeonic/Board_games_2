using TMPro;
using UnityEngine;

public class LeaderboardRow : MonoBehaviour
{
    public TMP_Text rankText, nameText, pointsText, timeText;

    public void Set(int rank, LeaderboardEntry e)
    {
        rankText.text = rank.ToString();
        nameText.text = e.name;
        pointsText.text = e.points.ToString();
        timeText.text = LeaderboardData.FormatTime(e.time);
    }
}