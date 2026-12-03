using TMPro;
using UnityEngine;

public class LeaderboardRow : MonoBehaviour
{
    public TMP_Text rankText, nameText, timeText;

    public void Set(int rank, string playerName, float time)
    {
        rankText.text = rank.ToString();
        nameText.text = playerName;
        timeText.text = LeaderboardData.FormatTime(time);
    }
}