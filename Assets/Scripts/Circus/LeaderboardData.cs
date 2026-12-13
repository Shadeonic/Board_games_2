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

    public string game;         // "Circus" or "Chess" (empty in old saves = Circus)
    public string result;       // Chess: "Win", "Loss", "Draw"
    public int moves;           // Chess: your number of moves
    public string difficulty;   // Chess: "Easy" ... "Deadly"

    public string GameName => string.IsNullOrEmpty(game) ? "Circus" : game;
}

[Serializable]
public class LeaderboardFile
{
    public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
}

public static class LeaderboardData
{
    static string FilePath => Path.Combine(Application.persistentDataPath, "leaderboard.json");
    public static readonly string[] DifficultyNames = { "Easy", "Normal", "Hard", "Expert", "Deadly" };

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
            game = "Circus",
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

    public static void AddChess(string playerName, float time, int moves, string result, int difficulty)
    {
        List<LeaderboardEntry> list = Load();
        list.Add(new LeaderboardEntry
        {
            game = "Chess",
            name = playerName,
            time = time,
            moves = moves,
            result = result,
            won = result == "Win",
            difficulty = DifficultyNames[Mathf.Clamp(difficulty, 0, DifficultyNames.Length - 1)],
            points = CalculateChessPoints(result, difficulty, moves),
            date = DateTime.Now.ToString("yyyy-MM-dd")
        });
        SaveList(list);
    }

    // Chess points: harder bot = more points, faster win = more points
    public static int CalculateChessPoints(string result, int difficulty, int moves)
    {
        float[] multiplier = { 1f, 1.5f, 2f, 3f, 5f };   // Easy … Deadly
        int d = Mathf.Clamp(difficulty, 0, multiplier.Length - 1);

        int basePoints = result == "Win" ? 1000 : result == "Draw" ? 400 : 100;
        int points = Mathf.RoundToInt(basePoints * multiplier[d]);

        if (result == "Win") points -= moves * 5;   // −5 per move: a quick win scores higher
        return Mathf.Max(10, points);              // never 0
    }

    // Only the results of one game
    public static List<LeaderboardEntry> LoadGame(string game)
    {
        return Load().FindAll(e => e.GameName == game);
    }

    // Delete the results of one game, keep the other
    public static void ClearGame(string game)
    {
        List<LeaderboardEntry> list = Load();
        list.RemoveAll(e => e.GameName == game);
        SaveList(list);
    }

    static void SaveList(List<LeaderboardEntry> list)
    {
        list.Sort((a, b) => b.points.CompareTo(a.points));   // most points first
        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(new LeaderboardFile { entries = list }, true));
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not save leaderboard: " + e.Message);
        }
    }
}