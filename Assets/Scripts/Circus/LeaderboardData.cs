using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class LeaderboardEntry
{
    public string name;
    public float time;    // seconds
    public string date;
}

[Serializable]
public class LeaderboardFile
{
    public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
}

public static class LeaderboardData
{
    static string FilePath => Path.Combine(Application.persistentDataPath, "leaderboard.json");

    public static List<LeaderboardEntry> Load()
    {
        if (!File.Exists(FilePath)) return new List<LeaderboardEntry>();

        try
        {
            LeaderboardFile f = JsonUtility.FromJson<LeaderboardFile>(File.ReadAllText(FilePath));
            return (f != null && f.entries != null) ? f.entries : new List<LeaderboardEntry>();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Leaderboard file is broken: " + e.Message);
            return new List<LeaderboardEntry>();
        }
    }

    public static void Add(string playerName, float time)
    {
        List<LeaderboardEntry> list = Load();
        list.Add(new LeaderboardEntry
        {
            name = playerName,
            time = time,
            date = DateTime.Now.ToString("yyyy-MM-dd")
        });

        list.Sort((a, b) => a.time.CompareTo(b.time));   // fastest first

        LeaderboardFile f = new LeaderboardFile { entries = list };
        File.WriteAllText(FilePath, JsonUtility.ToJson(f, true));
        Debug.Log("Leaderboard saved to " + FilePath);
    }

    public static string FormatTime(float seconds)   // 125 → "02:05"
    {
        int total = Mathf.FloorToInt(seconds);
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }
}