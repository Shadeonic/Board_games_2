using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ChessGame : MonoBehaviour
{
    [Header("Board")]
    public GameObject tilePrefab;
    public Color lightColor = new Color(0.93f, 0.86f, 0.72f);
    public Color darkColor = new Color(0.55f, 0.38f, 0.25f);
    public float tileSize = 1f;

    [Header("Pieces (order: Pawn, Knight, Bishop, Rook, Queen, King)")]
    public GameObject[] whitePrefabs = new GameObject[6];   // King slot can stay empty: kings are characters
    public GameObject[] blackPrefabs = new GameObject[6];
    public float pieceScale = 0.3f;    // size of all pieces
    public float pieceHeight = 0f;     // how high above the tile the pieces stand
    public float whiteKnightTurn = -90f;
    public float blackKnightTurn = 90f;

    [Header("Kings (SAME prefabs in the SAME order as playerPrefabs in the Circus PlayerScript)")]
    public GameObject[] characterPrefabs;
    public float kingScale = 1f;
    public float kingHeight = 0f;

    [Header("Selecting and moving")]
    public GameObject highlightPrefab;   // flat white square, like the tile
    public Color selectedColor = new Color(1f, 0.9f, 0.2f, 0.6f);
    public Color moveColor = new Color(0.3f, 0.9f, 0.3f, 0.5f);
    public Color captureColor = new Color(0.95f, 0.25f, 0.25f, 0.6f);
    public float moveTime = 0.35f;        // seconds per move
    public float knightJumpHeight = 0.8f;

    [Header("Promotion")]
    public GameObject promotionPanel;     // UI panel with 4 buttons (Queen, Rook, Bishop, Knight)

    [Header("Game state")]
    public TMPro.TMP_Text statusText;     // optional: "White's turn", "CHECK!" ...
    public Color checkColor = new Color(1f, 0f, 0f, 0.7f);

    ChessBoard board = new ChessBoard();
    GameObject[,] pieceObjects = new GameObject[8, 8];   // which GameObject stands on which square

    bool hasSelection;
    List<Move> selectedMoves = new List<Move>();
    List<GameObject> highlights = new List<GameObject>();
    bool isAnimating;
    bool gameOver;
    GameObject checkHighlight;            // red square under a king in check
    PieceType chosenPromotion;            // set by the promotion buttons

    // same order in all three: Queen, Rook, Bishop, Knight
    public UnityEngine.UI.Image[] promotionButtonImages = new UnityEngine.UI.Image[4];
    public Sprite[] whitePromotionIcons = new Sprite[4];
    public Sprite[] blackPromotionIcons = new Sprite[4];

    void Start()
    {
        BuildTiles();
        board.SetupStart();
        SpawnPieces();
        Debug.Log(board.Print());
        if (promotionPanel != null) promotionPanel.SetActive(false);
        ShowStatus("White's turn");
    }

    void Update()
    {
        if (gameOver || Time.timeScale == 0f || isAnimating) return;   // finished, paused or a piece is moving
        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;   // clicked on UI

        if (TryGetClickedSquare(out Vector2Int square))
            HandleClick(square);
        else
            ClearSelection();   // clicked outside the board
    }

    // ---------- Board ----------

    void BuildTiles()
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                GameObject tile = Instantiate(tilePrefab, SquareToWorld(x, y), tilePrefab.transform.rotation, transform);
                tile.name = "Tile_" + (char)('a' + x) + (y + 1);   // Tile_e4
                bool dark = (x + y) % 2 == 0;                     // a1 is dark
                tile.GetComponent<SpriteRenderer>().color = dark ? darkColor : lightColor;
            }
        }
    }

    // The only place that turns a board square into a scene position
    public Vector3 SquareToWorld(int x, int y)
    {
        return transform.position + new Vector3(x * tileSize, 0f, y * tileSize);
    }

    // Where a piece stands on a square (kings and pieces can have different heights)
    Vector3 PiecePosition(Piece p, int x, int y)
    {
        float height = p.type == PieceType.King ? kingHeight : pieceHeight;
        return SquareToWorld(x, y) + Vector3.up * height;
    }

    // ---------- Pieces ----------

    void SpawnPieces()
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Piece p = board.squares[x, y];
                if (p.IsEmpty) continue;   // no piece here → next square

                pieceObjects[x, y] = SpawnPiece(p, x, y);
            }
        }
    }

    // Creates the GameObject for one piece (also used for promotion)
    GameObject SpawnPiece(Piece p, int x, int y)
    {
        GameObject obj = (p.type == PieceType.King) ? SpawnKing(p, x, y) : SpawnNormalPiece(p, x, y);
        obj.name = p.color + "_" + p.type;   // White_Knight
        return obj;
    }

    GameObject SpawnNormalPiece(Piece p, int x, int y)
    {
        GameObject prefab = GetPrefab(p);
        GameObject obj = Instantiate(prefab, PiecePosition(p, x, y), prefab.transform.rotation, transform);
        obj.transform.localScale = prefab.transform.localScale * pieceScale;

        // knights look at each other instead of to the side
        if (p.type == PieceType.Knight)
        {
            float turn = p.color == PieceColor.White ? whiteKnightTurn : blackKnightTurn;
            obj.transform.Rotate(0f, turn, 0f, Space.World);
        }

        return obj;
    }

    GameObject SpawnKing(Piece p, int x, int y)
    {
        if (characterPrefabs == null || characterPrefabs.Length == 0)
        {
            Debug.LogError("ChessGame: Character Prefabs is empty, using the normal king model.");
            return SpawnNormalPiece(p, x, y);
        }

        int playerIndex = Mathf.Clamp(PlayerPrefs.GetInt("SelectedCharacter", 0), 0, characterPrefabs.Length - 1);
        int index = playerIndex;

        // the bot gets a random character that isn't yours
        if (p.color == PieceColor.Black && characterPrefabs.Length > 1)
        {
            while (index == playerIndex)
                index = Random.Range(0, characterPrefabs.Length);
        }

        GameObject prefab = characterPrefabs[index];
        GameObject obj = Instantiate(prefab, PiecePosition(p, x, y), prefab.transform.rotation, transform);
        obj.transform.localScale = prefab.transform.localScale * kingScale;

        // the Circus movement script must not run in chess
        PlayerPiece circusScript = obj.GetComponent<PlayerPiece>();
        if (circusScript != null) circusScript.enabled = false;

        // hide the name label above the head
        foreach (TMPro.TMP_Text label in obj.GetComponentsInChildren<TMPro.TMP_Text>(true))
            label.gameObject.SetActive(false);

        return obj;
    }

    GameObject GetPrefab(Piece p)
    {
        int index = (int)p.type - 1;   // Pawn = 1 in the enum → index 0 in the array
        return p.color == PieceColor.White ? whitePrefabs[index] : blackPrefabs[index];
    }

    // ---------- Clicking ----------

    // Which square is under the mouse? Uses an invisible flat plane at board height (no colliders needed)
    bool TryGetClickedSquare(out Vector2Int square)
    {
        square = default;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane boardPlane = new Plane(Vector3.up, transform.position);
        if (!boardPlane.Raycast(ray, out float distance)) return false;

        Vector3 local = ray.GetPoint(distance) - transform.position;
        square = new Vector2Int(Mathf.RoundToInt(local.x / tileSize), Mathf.RoundToInt(local.z / tileSize));
        return ChessBoard.InBounds(square.x, square.y);
    }

    void HandleClick(Vector2Int square)
    {
        // 1) a piece is selected and the clicked square is one of its moves → move
        if (hasSelection)
        {
            foreach (Move m in selectedMoves)
            {
                if (m.to == square)
                {
                    ClearSelection();
                    if (m.promotion != PieceType.None)
                        StartCoroutine(ChoosePromotionThenMove(m));   // ask which piece first
                    else
                        StartCoroutine(PlayMove(m));
                    return;
                }
            }
        }

        // 2) clicked one of your own pieces → select it
        Piece clicked = board.squares[square.x, square.y];
        if (!clicked.IsEmpty && clicked.color == board.turn)
            Select(square);
        else
            ClearSelection();   // 3) anything else → deselect
    }

    void Select(Vector2Int square)
    {
        ClearSelection();

        hasSelection = true;
        selectedMoves = board.GetLegalMovesForPiece(square.x, square.y);   // only moves that don't leave your king in check

        AddHighlight(square, selectedColor);
        foreach (Move m in selectedMoves)
            AddHighlight(m.to, m.captured.IsEmpty ? moveColor : captureColor);
    }

    void AddHighlight(Vector2Int square, Color color)
    {
        highlights.Add(CreateHighlight(square, color));
    }

    GameObject CreateHighlight(Vector2Int square, Color color)
    {
        Vector3 pos = SquareToWorld(square.x, square.y) + Vector3.up * 0.01f;   // just above the tile
        GameObject h = Instantiate(highlightPrefab, pos, highlightPrefab.transform.rotation, transform);
        h.GetComponent<SpriteRenderer>().color = color;
        return h;
    }

    void ClearSelection()
    {
        hasSelection = false;
        selectedMoves = new List<Move>();

        foreach (GameObject h in highlights) Destroy(h);
        highlights.Clear();
    }

    // ---------- Moving ----------

    IEnumerator PlayMove(Move m)
    {
        isAnimating = true;

        // en passant: the captured pawn is NEXT to the target square, not on it
        Vector2Int capturedSquare = m.isEnPassant ? new Vector2Int(m.to.x, m.from.y) : m.to;

        GameObject moving = pieceObjects[m.from.x, m.from.y];
        GameObject captured = pieceObjects[capturedSquare.x, capturedSquare.y];
        Piece piece = board.squares[m.from.x, m.from.y];

        // castling: the rook moves too
        GameObject rook = null;
        Vector2Int rookFrom = Vector2Int.zero, rookTo = Vector2Int.zero;
        if (m.isCastle)
        {
            bool kingside = m.to.x == 6;
            rookFrom = new Vector2Int(kingside ? 7 : 0, m.from.y);
            rookTo = new Vector2Int(kingside ? 5 : 3, m.from.y);
            rook = pieceObjects[rookFrom.x, rookFrom.y];
        }

        if (checkHighlight != null) Destroy(checkHighlight);

        // 1) data first
        board.MakeMove(m);

        // 2) keep the visual twin in sync
        pieceObjects[capturedSquare.x, capturedSquare.y] = null;
        pieceObjects[m.from.x, m.from.y] = null;
        pieceObjects[m.to.x, m.to.y] = moving;
        if (rook != null)
        {
            pieceObjects[rookFrom.x, rookFrom.y] = null;
            pieceObjects[rookTo.x, rookTo.y] = rook;
        }

        // 3) animate: slide, the knight jumps in an arc
        float arc = piece.type == PieceType.Knight ? knightJumpHeight : 0f;
        yield return StartCoroutine(AnimatePiece(moving, PiecePosition(piece, m.to.x, m.to.y), arc));

        if (rook != null)   // the rook jumps over the king
        {
            Piece rookPiece = board.squares[rookTo.x, rookTo.y];
            yield return StartCoroutine(AnimatePiece(rook, PiecePosition(rookPiece, rookTo.x, rookTo.y), knightJumpHeight));
        }

        if (captured != null) Destroy(captured);

        // 4) promotion: the pawn's object is replaced by the new piece
        if (m.promotion != PieceType.None)
        {
            Destroy(moving);
            pieceObjects[m.to.x, m.to.y] = SpawnPiece(board.squares[m.to.x, m.to.y], m.to.x, m.to.y);
        }

        isAnimating = false;
        AfterMove();
    }

    // Moves one piece to "end". Character kings play their Walk animation on the way.
    IEnumerator AnimatePiece(GameObject obj, Vector3 end, float arc)
    {
        Animator anim = obj.GetComponentInChildren<Animator>();   // only the character kings have one
        if (anim != null)
        {
            anim.SetBool("Idle", false);
            anim.SetBool("Walk", true);
        }

        Vector3 start = obj.transform.position;
        float t = 0f;

        while (t < 1f)
        {
            t = Mathf.Min(t + Time.deltaTime / moveTime, 1f);
            Vector3 pos = Vector3.Lerp(start, end, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * arc;
            obj.transform.position = pos;
            yield return null;
        }

        if (anim != null)
        {
            anim.SetBool("Walk", false);
            anim.SetBool("Idle", true);
        }
    }

    // ---------- Promotion ----------

    IEnumerator ChoosePromotionThenMove(Move m)
    {
        isAnimating = true;   // no board clicks while choosing

        if (promotionPanel != null)
        {
            chosenPromotion = PieceType.None;

            // show the pictures in the color of the pawn that promotes
            PieceColor color = board.squares[m.from.x, m.from.y].color;
            Sprite[] icons = color == PieceColor.White ? whitePromotionIcons : blackPromotionIcons;
            for (int i = 0; i < promotionButtonImages.Length; i++)
                if (promotionButtonImages[i] != null && icons[i] != null)
                    promotionButtonImages[i].sprite = icons[i];

            promotionPanel.SetActive(true);
            yield return new WaitUntil(() => chosenPromotion != PieceType.None);
            promotionPanel.SetActive(false);
            m.promotion = chosenPromotion;
        }
        // no panel assigned → stays Queen

        yield return StartCoroutine(PlayMove(m));
    }

    // The promotion buttons call this. 2 = Knight, 3 = Bishop, 4 = Rook, 5 = Queen (numbers from the PieceType enum)
    public void ChoosePromotion(int pieceType)
    {
        chosenPromotion = (PieceType)pieceType;
    }

    // ---------- Check / checkmate ----------

    void AfterMove()
    {
        GameState state = board.GetState();   // state of the player who moves next
        string side = board.turn == PieceColor.White ? "White" : "Black";
        string other = board.turn == PieceColor.White ? "Black" : "White";

        switch (state)
        {
            case GameState.Check:
                ShowStatus(side + " is in CHECK!");
                MarkKingInCheck();
                break;

            case GameState.Checkmate:
                ShowStatus("CHECKMATE! " + other + " wins!");
                MarkKingInCheck();
                gameOver = true;
                break;

            case GameState.Stalemate:
                ShowStatus("STALEMATE! It's a draw.");
                gameOver = true;
                break;

            default:
                ShowStatus(side + "'s turn");
                break;
        }
    }

    // Red square under the king + the character plays its Hurt animation
    void MarkKingInCheck()
    {
        Vector2Int king = board.FindKing(board.turn);
        checkHighlight = CreateHighlight(king, checkColor);   // not in "highlights", so deselecting keeps it

        GameObject kingObj = pieceObjects[king.x, king.y];
        Animator anim = kingObj != null ? kingObj.GetComponentInChildren<Animator>() : null;
        if (anim != null) anim.SetTrigger("Hurt");
    }

    void ShowStatus(string message)
    {
        if (statusText != null) statusText.text = message;
        Debug.Log(message);
    }
}