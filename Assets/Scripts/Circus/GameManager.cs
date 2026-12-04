using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public BoardManager board;
    public DiceRollScript dice;
    public TMP_Text statusText; // the text at the top of the screen
    public CameraFollow cameraFollow; // the main camera
    public float botThinkTime = 1f;
    public float messageTime = 1.2f; // how long effect messages stay
    public float centerRadius = 2.5f; // spread on the big start tile
    public float tileRadius = 0.5f; // spread on normal tiles
    public AudioSource sfx;
    public AudioClip shieldUpSound, shieldBreakSound, debuffSound;

    List<PlayerPiece> players = new List<PlayerPiece>();
    int currentTurn = 0;
    int lastRoll;

    public GameObject endPanel; // hidden at start
    public TMP_Text endTitleText; // "YOU WIN!" / "YOU LOSE"
    public TMP_Text endInfoText; // time, or who won
    public AudioClip winSound, loseSound;

    public AudioClip diceResultSound;
    public AudioClip[] stepSounds;

    float startTime;

    public void StartGame(List<PlayerPiece> spawnedPlayers)
    {
        players = spawnedPlayers;

        for (int i = 0; i < players.Count; i++)
        {
            float angle = i * Mathf.PI * 2f / players.Count;
            players[i].standDirection = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
            players[i].centerRadius = centerRadius;
            players[i].tileRadius = tileRadius;
        }

        startTime = Time.time;
        if (endPanel != null) endPanel.SetActive(false);

        StartCoroutine(GameLoop());
    }

    void ShowStatus(string message)
    {
        if (statusText != null) statusText.text = message;
        Debug.Log(message);
    }

    IEnumerator GameLoop()
    {
        yield return null;

        while (true)
        {
            PlayerPiece p = players[currentTurn];

            if (cameraFollow != null)
                cameraFollow.target = p.transform;

            if (p.skipNextTurn)
            {
                ShowStatus(p.displayName + " is STUCK and skips this turn");
                p.skipNextTurn = false;
                yield return new WaitForSeconds(messageTime);
                p.ShowIcon(p.blockIcon, false);
            }
            else
            {
                yield return StartCoroutine(RollFor(p, p.displayName + "'s turn"));
                ShowStatus(p.displayName + " rolled " + lastRoll);
                yield return StartCoroutine(p.Move(lastRoll));

                if (!IsWinner(p))
                    yield return StartCoroutine(ResolveTile(p, board.tiles[p.currentIndex].type));

                if (IsWinner(p))
                    {
                        yield return StartCoroutine(EndGame(p));
                        yield break;
                    }
            }

            currentTurn = (currentTurn + 1) % players.Count;
            yield return new WaitForSeconds(0.5f);
        }
    }

    bool IsWinner(PlayerPiece p)
    {
        return board.tiles[p.currentIndex].type == TileType.Finish;
    }

    IEnumerator EndGame(PlayerPiece winner)
    {
        float gameTime = Time.time - startTime;

        ShowStatus(winner.displayName + " reached the finish!");
        yield return new WaitForSeconds(1f);

        // find YOU among the players (the winner might be a bot)
        PlayerPiece human = players.Find(pl => !pl.isBot);
        bool won = !winner.isBot;

        if (human != null)
        {
            int points = LeaderboardData.CalculatePoints(gameTime, human.badTiles, won);
            LeaderboardData.Add(human.displayName, gameTime, human.badTiles, won);

            endTitleText.text = won ? "YOU WIN!" : "YOU LOSE";
            endInfoText.text =
                (won ? "" : winner.displayName + " won the game\n") +
                "Time: " + LeaderboardData.FormatTime(gameTime) +
                "\nBad tiles: " + human.badTiles +
                "\nPoints: " + points;
        }

        PlaySound(won ? winSound : loseSound);
        endPanel.SetActive(true);
    }

    // message = what to show while waiting for this roll
    IEnumerator RollFor(PlayerPiece p, string message)
    {
        float maxRollTime = 6f;   // longer than this = dice is stuck

        while (true)
        {
            dice.ResetDice();

            if (cameraFollow != null)
                cameraFollow.target = dice.transform;

            if (p.isBot)
            {
                ShowStatus(message);
                yield return new WaitForSeconds(botThinkTime);
                dice.RollFromCode();
            }
            else
            {
                ShowStatus(message + "\nClick the dice!");
                dice.canRoll = true;
            }

            yield return new WaitUntil(() => dice.firstThrow);
            dice.canRoll = false;
            yield return new WaitForSeconds(0.5f);

            // wait for landing, but stop if reset was pressed or it takes too long
            float t = 0f;
            while (!dice.isLanded && dice.firstThrow && t < maxRollTime)
            {
                t += Time.deltaTime;
                yield return null;
            }

            if (dice.isLanded) break;   // landed normally → go on

            ShowStatus("The dice got stuck, roll again!");
            yield return new WaitForSeconds(1f);
        }

        if (!int.TryParse(dice.diceFaceNumb, out lastRoll))
        {
            Debug.LogWarning("Bad dice value: '" + dice.diceFaceNumb + "', using 1");
            lastRoll = 1;
        }
        PlaySound(diceResultSound);

        yield return new WaitForSeconds(0.7f);   // time to see the result

        if (cameraFollow != null)
            cameraFollow.target = p.transform;   // back to the player for walking
    }

    IEnumerator ResolveTile(PlayerPiece p, TileType type)
    {
        switch (type)
        {
            case TileType.Safe:
                ShowStatus(p.displayName + " is safe");
                yield return new WaitForSeconds(messageTime);
                break;

            case TileType.Nausea:
                p.badTiles++;
                p.ShowIcon(p.dizzyIcon, true);
                PlaySound(debuffSound);
                yield return StartCoroutine(RollFor(p, "NAUSEA! " + p.displayName + " rolls again and goes BACK"));
                ShowStatus(p.displayName + " goes back " + lastRoll);
                p.SetShield(true);
                PlaySound(shieldUpSound);
                yield return StartCoroutine(p.Move(-lastRoll));
                yield return StartCoroutine(EndEffect(p, p.dizzyIcon));
                break;

            case TileType.Slippery:
                p.ShowIcon(p.slipIcon, true);
                PlaySound(debuffSound);
                yield return StartCoroutine(RollFor(p, "SLIPPERY! " + p.displayName + " rolls again and slides FORWARD"));
                ShowStatus(p.displayName + " slides " + lastRoll);
                p.SetShield(true);
                PlaySound(shieldUpSound);
                yield return StartCoroutine(p.Move(lastRoll));
                yield return StartCoroutine(EndEffect(p, p.slipIcon));
                break;

            case TileType.Skip:
                p.badTiles++;
                ShowStatus("BLOCKED! " + p.displayName + " skips the next turn");
                p.ShowIcon(p.blockIcon, true);
                p.PlayHurt();
                PlaySound(debuffSound);
                p.skipNextTurn = true;
                yield return new WaitForSeconds(messageTime);
                break;

            case TileType.Mystery:
                ShowStatus("??? MYSTERY TILE ???");
                yield return new WaitForSeconds(messageTime);
                TileType[] options = { TileType.Safe, TileType.Nausea, TileType.Slippery, TileType.Skip };
                TileType picked = options[Random.Range(0, options.Length)];
                yield return StartCoroutine(ResolveTile(p, picked));
                break;

            case TileType.Death:
                p.badTiles++;
                ShowStatus("DEATH! " + p.displayName + " falls into the black hole!");
                p.ShowIcon(p.deathIcon, true);
                p.PlayHurt();
                PlaySound(debuffSound);
                yield return new WaitForSeconds(messageTime);
                p.TeleportTo(0);
                p.ShowIcon(p.deathIcon, false);
                break;
        }
    }

    // end of a Nausea/Slippery move: block whatever we landed on, then everything breaks
    IEnumerator EndEffect(PlayerPiece p, GameObject effectIcon)
    {
        TileType landed = board.tiles[p.currentIndex].type;
        GameObject hitIcon = null;

        if (landed != TileType.Safe && landed != TileType.Finish)
        {
            hitIcon = p.GetIcon(landed);
            ShowStatus("SHIELD! " + p.displayName + " blocks " + landed);
            p.ShowIcon(hitIcon, true);   // the new effect "hits"
            PlaySound(debuffSound);
            yield return new WaitForSeconds(0.5f);
        }

        PlaySound(shieldBreakSound);
        yield return StartCoroutine(p.BreakIcons(p.shield, effectIcon, hitIcon));
        yield return new WaitForSeconds(0.3f);
    }

    void PlaySound(AudioClip clip)
    {
        if (sfx != null && clip != null) sfx.PlayOneShot(clip);
    }

    public void PlayStep()
    {
        if (stepSounds.Length > 0)
            PlaySound(stepSounds[Random.Range(0, stepSounds.Length)]);
    }
}