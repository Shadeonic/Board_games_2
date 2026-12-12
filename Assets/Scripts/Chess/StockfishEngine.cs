using System.Diagnostics;
using System.IO;
using UnityEngine;
using Debug = UnityEngine.Debug;

// Runs stockfish.exe in the background and talks to it with text commands (UCI protocol).
// Put the exe in Assets/StreamingAssets/ (Unity copies that folder into the build as it is).
public class StockfishEngine : MonoBehaviour
{
    public string exeName = "stockfish.exe";

    Process process;
    volatile string bestMove;   // written by the engine's reading thread, read by Unity

    public bool IsRunning => process != null && !process.HasExited;
    public string BestMove => bestMove;   // null while thinking

    public bool StartEngine()
    {
        if (IsRunning) return true;

        string path = Path.Combine(Application.streamingAssetsPath, exeName);
        if (!File.Exists(path))
        {
            Debug.LogError("Stockfish not found at " + path);
            return false;
        }

        try
        {
            process = new Process();
            process.StartInfo.FileName = path;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardInput = true;    // we write commands to it
            process.StartInfo.RedirectStandardOutput = true;   // we read its answers
            process.StartInfo.CreateNoWindow = true;           // no black console window
            process.OutputDataReceived += OnOutput;

            process.Start();
            process.BeginOutputReadLine();   // answers now arrive in OnOutput

            // difficulty 
            Send("setoption name Threads value 1");
            Send("setoption name Hash value 16");

            Send("uci");
            Send("isready");
            Debug.Log("Stockfish started");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Could not start Stockfish: " + e.Message);
            process = null;
            return false;
        }
    }

    // Called for every line Stockfish prints (on a background thread, so only store text here)
    void OnOutput(object sender, DataReceivedEventArgs e)
    {
        if (e.Data == null) return;

        if (e.Data.StartsWith("bestmove"))   // e.g. "bestmove e7e5 ponder g1f3"
        {
            string[] parts = e.Data.Split(' ');
            bestMove = parts.Length > 1 ? parts[1] : "(none)";
        }
    }

    public void Send(string command)
    {
        if (!IsRunning) return;
        process.StandardInput.WriteLine(command);
        process.StandardInput.Flush();
    }

    // 0 = weakest, 20 = full strength
    public void SetSkill(int skill)
    {
        Send("setoption name Skill Level value " + Mathf.Clamp(skill, 0, 20));
    }

    // Start thinking about a position. The answer appears in BestMove later.
    public void StartSearch(string fen, int depth, int moveTimeMs)
    {
        bestMove = null;
        Send("position fen " + fen);
        Send("go depth " + Mathf.Max(1, depth) + " movetime " + Mathf.Max(10, moveTimeMs));   // stops at whichever limit comes first
    }

    void OnDestroy() => StopEngine();
    void OnApplicationQuit() => StopEngine();

    // Always close the engine, or stockfish.exe keeps running after the game closes
    void StopEngine()
    {
        if (process == null) return;

        try
        {
            if (!process.HasExited)
            {
                Send("quit");
                if (!process.WaitForExit(500)) process.Kill();
            }
        }
        catch { /* already closed */ }

        process.Dispose();
        process = null;
    }
}
