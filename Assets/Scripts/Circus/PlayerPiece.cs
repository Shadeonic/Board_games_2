using System.Collections;
using UnityEngine;

public class PlayerPiece : MonoBehaviour
{
    public BoardManager board;
    public int currentIndex = 0;
    public float moveSpeed = 1f;      // soļi sekunde
    public float hopHeight = 0.5f;    // 
    public float heightOffset = 1f; // uz tile, ne ieksa vai zem
    public bool isBot;
    public bool skipNextTurn;
    public Vector3 standOffset; // lai nestav viens otra
    public string displayName;
    private Animator anim;

    private bool isMoving;

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        if (board == null)
            board = FindFirstObjectByType<BoardManager>();

        transform.position = TilePos(0);
    }

    // Other scripts (dice, GameManager) call this to make the player walk
    public void Walk(int steps)
    {
        if (!isMoving)
            StartCoroutine(Move(steps));
    }

    // +steps = forward, -steps = back
    public IEnumerator Move(int steps)
    {
        isMoving = true;
        if (anim != null)
        {
            anim.SetBool("Idle", false);
            anim.SetBool("Walk", true);
        }
        int dir = steps > 0 ? 1 : -1;

        for (int i = 0; i < Mathf.Abs(steps); i++)
        {
            int next = currentIndex + dir;
            if (next < 0 || next >= board.tiles.Count) break;   // board edge

            yield return StartCoroutine(StepTo(next));
            currentIndex = next;
        }

        if (anim != null)
        {
            anim.SetBool("Walk", false);
            anim.SetBool("Idle", true);
        }
        isMoving = false;
        Debug.Log(name + " landed on tile " + currentIndex + " (" + board.tiles[currentIndex].type + ")");
    }

    // One hop from current position to one tile
    IEnumerator StepTo(int index)
    {
        Vector3 start = transform.position;
        Vector3 end = TilePos(index);
        float t = 0f;

        while (t < 1f)
        {
            t = Mathf.Min(t + Time.deltaTime * moveSpeed, 1f);
            Vector3 pos = Vector3.Lerp(start, end, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * hopHeight;   // hop arc
            transform.position = pos;
            yield return null;   // wait one frame
        }
    }

    Vector3 TilePos(int index)
    {
        return board.tiles[index].transform.position + Vector3.up * heightOffset + standOffset;
    }

    public void TeleportTo(int index)
    {
        currentIndex = index;
        transform.position = TilePos(index);
    }

    public void PlayHurt()
    {
        if (anim != null) anim.SetTrigger("Hurt");
    }
}