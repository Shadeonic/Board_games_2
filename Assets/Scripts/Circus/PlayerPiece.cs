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
    public Vector3 standDirection;   // which side of the tile (set by GameManager)
    public float centerRadius = 2f;  // set by GameManager
    public float tileRadius = 0.4f;  // set by GameManager
    public string displayName;
    private Animator anim;
    public GameObject shield, blockIcon, dizzyIcon, slipIcon, deathIcon;
    private GameManager gm;
    private bool isMoving;
    public int badTiles;
    public bool spriteFacesRight = true;
    private SpriteRenderer bodySprite;

    void Awake()
    {
        anim = GetComponentInChildren<Animator>();

        if (shield == null) shield = FindChildByName("shield");
        if (blockIcon == null) blockIcon = FindChildByName("block");
        if (dizzyIcon == null) dizzyIcon = FindChildByName("dizzy");
        if (slipIcon == null) slipIcon = FindChildByName("slip");
        if (deathIcon == null) deathIcon = FindChildByName("skull");
        bodySprite = GetComponent<SpriteRenderer>(); // the character's own sprite, not the icons
    }

    void Start()
    {
        gm = FindFirstObjectByType<GameManager>();
        if (board == null)
            board = FindFirstObjectByType<BoardManager>();

            ClearTurnIcons();
            ShowIcon(blockIcon, false);
            ShowIcon(deathIcon, false);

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

        // face the walking direction (flip the sprite left/right on screen)
        Vector3 dir = end - start;
        if (bodySprite != null && Camera.main != null)
        {
            float screenX = Camera.main.transform.InverseTransformDirection(dir).x;
            if (Mathf.Abs(screenX) > 0.01f)
                bodySprite.flipX = spriteFacesRight ? screenX < 0 : screenX > 0;
        }

        float t = 0f;

        while (t < 1f)
        {
            t = Mathf.Min(t + Time.deltaTime * moveSpeed, 1f);
            Vector3 pos = Vector3.Lerp(start, end, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * hopHeight;   // hop arc
            transform.position = pos;
            yield return null;   // wait one frame
        }
        if (gm != null) gm.PlayStep();
    }

    Vector3 TilePos(int index)
    {
        float r = (index == 0) ? centerRadius : tileRadius;
        return board.tiles[index].transform.position + Vector3.up * heightOffset + standDirection * r;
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

    GameObject FindChildByName(string childName)
    {
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
            if (t.name.ToLower() == childName) return t.gameObject;
        return null;
    }

    // which icon belongs to which tile
    public GameObject GetIcon(TileType type)
    {
        switch (type)
        {
            case TileType.Skip: return blockIcon;
            case TileType.Nausea: return dizzyIcon;
            case TileType.Slippery: return slipIcon;
            case TileType.Death: return deathIcon;
            default: return null;
        }
    }

    public void ShowIcon(GameObject icon, bool on)
    {
        if (icon != null) icon.SetActive(on);
    }

    public void SetShield(bool on)
    {
        ShowIcon(shield, on);
    }

    // all given icons blink a few times, then disappear = "break"
    public IEnumerator BreakIcons(params GameObject[] icons)
    {
        for (int i = 0; i < 6; i++)
        {
            bool visible = (i % 2 == 1);
            foreach (GameObject icon in icons) ShowIcon(icon, visible);
            yield return new WaitForSeconds(0.1f);
        }
        foreach (GameObject icon in icons) ShowIcon(icon, false);
    }

    // called when his next turn's dice lands
    public void ClearTurnIcons()
    {
        SetShield(false);
        ShowIcon(dizzyIcon, false);
        ShowIcon(slipIcon, false);
    }
}