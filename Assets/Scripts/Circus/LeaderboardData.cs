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
    public int points;
    public int badTiles;
    public bool won;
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

    public static void Add(string playerName, float time, int badTiles, bool won)
    {
        List<LeaderboardEntry> list = Load();
        list.Add(new LeaderboardEntry
        {
            name = playerName,
            time = time,
            badTiles = badTiles,
            won = won,
            points = CalculatePoints(time, badTiles, won),
            date = DateTime.Now.ToString("yyyy-MM-dd")
        });

        list.Sort((a, b) => b.points.CompareTo(a.points));   // most points first

        LeaderboardFile f = new LeaderboardFile { entries = list };
        File.WriteAllText(FilePath, JsonUtility.ToJson(f, true));
    }

    public static string FormatTime(float seconds)   // 125 → "02:05"
    {
        int total = Mathf.FloorToInt(seconds);
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }

    public static int CalculatePoints(float seconds, int badTiles, bool won)
    {
        int points = 1000;
        if (won) points += 500;
        points -= Mathf.FloorToInt(seconds);   // −1 per second
        points -= badTiles * 50;               // −50 per bad tile
        return Mathf.Max(0, points);
    }
}