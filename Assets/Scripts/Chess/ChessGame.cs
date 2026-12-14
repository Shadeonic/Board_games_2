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
    [Range(0.2f, 1f)] public float kingClickSize = 0.6f;   // how much of the picture is clickable

    [Header("Selecting and moving")]
    public GameObject highlightPrefab;   // flat white square, like the tile
    public Color selectedColor = new Color(1f, 0.9f, 0.2f, 0.6f);
    public Color moveColor = new Color(0.3f, 0.9f, 0.3f, 0.5f);
    public Color captureColor = new Color(0.95f, 0.25f, 0.25f, 0.6f);
    public float moveTime = 0.35f;        // seconds per move
    public float knightJumpHeight = 0.8f;

    [Header("Extras")]
    public BoardAnnotations annotations;   // arrows and marks (optional)

    [Header("Promotion")]
    public GameObject promotionPanel;     // UI panel with 4 buttons (Queen, Rook, Bishop, Knight)

    [Header("Bot (Stockfish)")]
    public StockfishEngine engine;
    public bool playAgainstBot = true;
    public PieceColor botColor = PieceColor.Black;
    [Range(0, 20)] public int botSkill = 5;   // Stockfish Skill Level
    [Range(1, 20)] public int botDepth = 5;   // how many moves ahead it looks
    public int botMoveTimeMs = 500;           // max thinking time
    public float botMinThinkTime = 0.6f;      // so the bot doesn't move instantly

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
    bool engineReady;

    [Header("End of game")]
    public GameObject endPanel;
    public TMPro.TMP_Text endTitleText;
    public TMPro.TMP_Text endInfoText;
    public AudioSource sfx;
    public AudioClip winSound, loseSound, drawSound;

    [Header("Piece sounds")]
    public AudioClip moveSound;
    public AudioClip captureSound;
    public AudioClip castleSound;
    public AudioClip promoteSound;
    public AudioClip checkSound;

    float startTime;
    int whiteMoves;   // your moves (you are White)

    Dictionary<string, int> positionCounts = new Dictionary<string, int>();   // how often each position appeared
    string drawReason = "";

    public CameraViews cameraViews;
    PieceColor playerColor = PieceColor.White;

    void Start()
    {
        startTime = Time.time;
        if (endPanel != null) endPanel.SetActive(false);
        if (promotionPanel != null) promotionPanel.SetActive(false);

        // 1) settings from the menu
        playAgainstBot = PlayerPrefs.GetInt("ChessMode", 0) == 0;

        switch (PlayerPrefs.GetInt("ChessDifficulty", 1))
        {
            case 0:  botSkill = 2;  botDepth = 3;  botMoveTimeMs = 1000; break;   // Easy
            case 2:  botSkill = 9;  botDepth = 8;  botMoveTimeMs = 1000; break;   // Hard
            case 3:  botSkill = 15; botDepth = 15; botMoveTimeMs = 1000; break;   // Expert
            case 4:  botSkill = 20; botDepth = 20; botMoveTimeMs = 1000; break;   // Deadly
            default: botSkill = 5;  botDepth = 5;  botMoveTimeMs = 1000; break;   // Normal
        }

        // 2) which color do you play?
        int colorChoice = PlayerPrefs.GetInt("ChessColor", 0);   // 0 White, 1 Random, 2 Black
        if (!playAgainstBot) colorChoice = 0;                    // 2 players: White sits at the camera
        if (colorChoice == 1) colorChoice = Random.Range(0, 2) == 0 ? 0 : 2;

        playerColor = colorChoice == 2 ? PieceColor.Black : PieceColor.White;
        botColor = ChessBoard.Opponent(playerColor);

        // 3) only now build the board: SpawnKing needs playerColor to give YOU your character
        BuildTiles();
        board.SetupStart();
        RecordPosition();   // the starting position counts as the 1st appearance
        SpawnPieces();
        Debug.Log(board.Print());

        if (cameraViews != null)
            cameraViews.JumpTo(playerColor == PieceColor.White ? 0 : 1);   // your side of the board

        if (playAgainstBot)
            engineReady = engine != null && engine.StartEngine();   // false → bot plays random moves

        ShowStatus("White's turn");

        // if you play Black, the bot (White) makes the first move
        if (IsBotTurn) StartCoroutine(BotTurn());
    }

    bool IsBotTurn => playAgainstBot && board.turn == botColor;

    void Update()
    {
        if (gameOver || Time.timeScale == 0f || isAnimating || IsBotTurn) return;   // finished, paused, moving, or the bot's turn
        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;   // clicked on UI

        if (TryGetSquareUnderMouse(out Vector2Int square))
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
        AddClickCollider(obj);
        return obj;
    }

    // Colliders let the mouse "hit" the piece itself, not only the tile under it
    void AddClickCollider(GameObject obj)
    {
        if (obj.GetComponentInChildren<Collider>() != null) return;   // already has one

        // 3D models: a collider in the exact shape of the model
        foreach (MeshFilter mf in obj.GetComponentsInChildren<MeshFilter>())
            mf.gameObject.AddComponent<MeshCollider>();

        // 2D characters: a box around the VISIBLE part of the picture, made smaller
        foreach (SpriteRenderer sr in obj.GetComponentsInChildren<SpriteRenderer>())
        {
            if (sr.sprite == null) continue;

            // sprite.vertices = outline of the non-transparent pixels
            Vector2 min = sr.sprite.vertices[0], max = sr.sprite.vertices[0];
            foreach (Vector2 v in sr.sprite.vertices)
            {
                min = Vector2.Min(min, v);
                max = Vector2.Max(max, v);
            }

            BoxCollider box = sr.gameObject.AddComponent<BoxCollider>();
            box.center = (min + max) / 2f;
            box.size = new Vector3((max.x - min.x) * kingClickSize, (max.y - min.y) * kingClickSize, 0.2f);
        }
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
        if (p.color != playerColor && characterPrefabs.Length > 1)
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

        // the king is a flat picture: always turn it towards the camera (needed for side views)
        FaceCameraScript face = obj.AddComponent<FaceCameraScript>();
        face.faceCamera = true;
        face.pulse = false;

        return obj;
    }

    GameObject GetPrefab(Piece p)
    {
        int index = (int)p.type - 1;   // Pawn = 1 in the enum → index 0 in the array
        return p.color == PieceColor.White ? whitePrefabs[index] : blackPrefabs[index];
    }

    // ---------- Clicking ----------

    // Which square is under the mouse?
    // 1) if the mouse is on a piece (its collider) → that piece's square
    // 2) otherwise → the square on the floor, using an invisible flat plane at board height
    // Which square is under the mouse?
    public bool TryGetSquareUnderMouse(out Vector2Int square)
    {
        square = default;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        bool hasFloor = TryGetFloorSquare(ray, out Vector2Int floorSquare);
        bool hasPiece = TryGetPieceSquare(ray, out Vector2Int pieceSquare, out bool hitFlatCharacter);

        // A flat character king stands in front of the tile you aimed at:
        // if that tile is useful (a move target or your own piece), the tile wins
        if (hasPiece && hasFloor && hitFlatCharacter && pieceSquare != floorSquare)
        {
            Piece floorPiece = board.squares[floorSquare.x, floorSquare.y];
            bool floorIsOwnPiece = !floorPiece.IsEmpty && floorPiece.color == board.turn;
            bool floorIsTarget = IsSelectedTarget(floorSquare);
            bool pieceIsTarget = IsSelectedTarget(pieceSquare);

            if (!pieceIsTarget && (floorIsTarget || floorIsOwnPiece))
            {
                square = floorSquare;
                return true;
            }
        }

        if (hasPiece) { square = pieceSquare; return true; }
        if (hasFloor) { square = floorSquare; return true; }
        return false;
    }

    // The square on the floor under the mouse (invisible flat plane at board height)
    bool TryGetFloorSquare(Ray ray, out Vector2Int square)
    {
        square = default;
        Plane boardPlane = new Plane(Vector3.up, transform.position);
        if (!boardPlane.Raycast(ray, out float distance)) return false;

        Vector3 local = ray.GetPoint(distance) - transform.position;
        square = new Vector2Int(Mathf.RoundToInt(local.x / tileSize), Mathf.RoundToInt(local.z / tileSize));
        return ChessBoard.InBounds(square.x, square.y);
    }

    // The square of the piece the mouse is on (via its collider)
    bool TryGetPieceSquare(Ray ray, out Vector2Int square, out bool hitFlatCharacter)
    {
        square = default;
        hitFlatCharacter = false;
        if (!Physics.Raycast(ray, out RaycastHit hit, 500f)) return false;

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                GameObject obj = pieceObjects[x, y];
                if (obj != null && hit.transform.IsChildOf(obj.transform))
                {
                    square = new Vector2Int(x, y);
                    hitFlatCharacter = hit.collider.GetComponent<SpriteRenderer>() != null;   // a 2D character
                    return true;
                }
            }
        }
        return false;
    }

    bool IsSelectedTarget(Vector2Int square)
    {
        if (!hasSelection) return false;
        foreach (Move m in selectedMoves)
            if (m.to == square) return true;
        return false;
    }

    void HandleClick(Vector2Int square)
    {
        Piece clicked = board.squares[square.x, square.y];

        // 1) a piece is selected and the clicked square is one of its moves → move
        if (hasSelection)
        {
            foreach (Move m in selectedMoves)
            {
                // castling also works by clicking the rook (king selected → click own rook)
                bool clickedCastleRook = m.isCastle &&
                    square.y == m.to.y && square.x == (m.to.x == 6 ? 7 : 0);

                if (m.to == square || clickedCastleRook)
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
        if (annotations != null) annotations.ClearAll();   // arrows and marks disappear after a move

        // 1) data first
        board.MakeMove(m);
        if (piece.color == playerColor) whiteMoves++;   // your moves (White or Black)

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

        // the sound when the piece lands
        if (m.isCastle) PlaySound(castleSound);
        else if (captured != null) PlaySound(captureSound);
        else PlaySound(moveSound);

        if (captured != null) Destroy(captured);

        // 4) promotion: the pawn's object is replaced by the new piece
        if (m.promotion != PieceType.None)
        {
            Destroy(moving);
            pieceObjects[m.to.x, m.to.y] = SpawnPiece(board.squares[m.to.x, m.to.y], m.to.x, m.to.y);
            PlaySound(promoteSound);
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

        // face the walking direction (same idea as PlayerPiece.StepTo in Circus)
        SpriteRenderer body = obj.GetComponent<SpriteRenderer>();   // the character's own picture
        if (body != null && Camera.main != null)
        {
            PlayerPiece circus = obj.GetComponent<PlayerPiece>();     // disabled, but we can still read its settings
            bool facesRight = circus == null || circus.spriteFacesRight;

            Vector3 dir = end - start;
            float screenX = Camera.main.transform.InverseTransformDirection(dir).x;
            if (Mathf.Abs(screenX) > 0.01f)
                body.flipX = facesRight ? screenX < 0 : screenX > 0;
        }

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
        int repetitions = RecordPosition();

        // draw rules (checkmate and stalemate come first: a mating move wins even on move 50)
        if (state == GameState.Playing || state == GameState.Check)
        {
            if (repetitions >= 3) drawReason = "Threefold repetition";
            else if (board.IsFiftyMoveDraw()) drawReason = "50-move rule";
            else if (board.IsInsufficientMaterial()) drawReason = "Not enough material to checkmate";

            if (drawReason != "") state = GameState.Draw;
        }
        string side = board.turn == PieceColor.White ? "White" : "Black";
        string other = board.turn == PieceColor.White ? "Black" : "White";

        switch (state)
        {
            case GameState.Check:
                ShowStatus(side + " is in CHECK!");
                PlaySound(checkSound);
                MarkKingInCheck();
                break;

            case GameState.Checkmate:
                ShowStatus("CHECKMATE! " + other + " wins!");
                PlaySound(checkSound);
                MarkKingInCheck();
                gameOver = true;
                StartCoroutine(EndGame(state));
                break;

            case GameState.Stalemate:
                ShowStatus("STALEMATE! It's a draw.");
                gameOver = true;
                StartCoroutine(EndGame(state));
                break;

            case GameState.Draw:
                ShowStatus("DRAW! " + drawReason);
                gameOver = true;
                StartCoroutine(EndGame(state));
                break;

            default:
                ShowStatus(side + "'s turn");
                break;
        }

        if (!gameOver && IsBotTurn)
            StartCoroutine(BotTurn());
    }

    // ---------- Bot ----------

    IEnumerator BotTurn()
    {
        isAnimating = true;   // no clicks while the bot thinks
        ShowStatus("Bot is thinking...");
        float started = Time.time;

        Move move = default;
        bool found = false;

        if (engineReady)
        {
            engine.SetSkill(botSkill);
            engine.StartSearch(board.ToFen(), botDepth, botMoveTimeMs);

            float timeout = Time.realtimeSinceStartup + 10f;   // never wait forever
            yield return new WaitUntil(() => engine.BestMove != null || Time.realtimeSinceStartup > timeout);

            found = engine.BestMove != null && board.TryParseUci(engine.BestMove, out move);
            if (!found) Debug.LogWarning("Stockfish gave no usable move: " + engine.BestMove);
        }

        // fallback: Stockfish missing or blocked → random legal move
        if (!found)
        {
            List<Move> all = board.GetAllLegalMoves(board.turn);
            move = all[Random.Range(0, all.Count)];   // there is always one, otherwise the game would be over
        }

        // a short pause so the bot doesn't move instantly
        float wait = botMinThinkTime - (Time.time - started);
        if (wait > 0f) yield return new WaitForSeconds(wait);

        yield return StartCoroutine(PlayMove(move));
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

    IEnumerator EndGame(GameState state)
    {
        yield return new WaitForSeconds(1.2f);   // let everyone see the final move

        float time = Time.time - startTime;     // pause time doesn't count
        string title, result;

        if (state == GameState.Stalemate || state == GameState.Draw)
        {
            title = "DRAW";
            result = "Draw";
        }
        else
        {
            PieceColor winner = ChessBoard.Opponent(board.turn);   // the side to move is the one mated
            if (playAgainstBot)
            {
                bool youWon = winner != botColor;
                title = youWon ? "YOU WIN!" : "YOU LOSE";
                result = youWon ? "Win" : "Loss";
            }
            else
            {
                title = (winner == PieceColor.White ? "WHITE" : "BLACK") + " WINS!";
                result = winner == PieceColor.White ? "Win" : "Loss";
            }
        }

        string info = "Moves: " + whiteMoves + "\nTime: " + LeaderboardData.FormatTime(time);
        if (drawReason != "") info = drawReason + "\n" + info;
        else if (state == GameState.Stalemate) info = "Stalemate\n" + info;

        // only games against the bot go to the leaderboard
        if (playAgainstBot)
        {
            int difficulty = PlayerPrefs.GetInt("ChessDifficulty", 1);
            int points = LeaderboardData.CalculateChessPoints(result, difficulty, whiteMoves);
            LeaderboardData.AddChess(PlayerPrefs.GetString("PlayerName", "Player"), time, whiteMoves, result, difficulty);

            info = "Difficulty: " + LeaderboardData.DifficultyNames[Mathf.Clamp(difficulty, 0, LeaderboardData.DifficultyNames.Length - 1)] + "\n" + info + "\nPoints: " + points;
        }

        if (endTitleText != null) endTitleText.text = title;
        if (endInfoText != null) endInfoText.text = info;

        AudioClip clip = result == "Win" ? winSound : result == "Loss" ? loseSound : drawSound;
        if (sfx != null && clip != null) sfx.PlayOneShot(clip);

        if (endPanel != null) endPanel.SetActive(true);
    }

    // Counts this position and returns how many times it has appeared so far
    int RecordPosition()
    {
        string key = board.PositionKey();
        positionCounts.TryGetValue(key, out int count);
        count++;
        positionCounts[key] = count;
        return count;
    }

    void PlaySound(AudioClip clip)
    {
        if (sfx != null && clip != null) sfx.PlayOneShot(clip);
    }

    // ADMIN: removes the bot's queen, rooks, bishops and knights (king and pawns stay)
    public void AdminRemoveEnemyPieces()
    {
        if (isAnimating || gameOver) return;   // not in the middle of a move

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Piece p = board.squares[x, y];
                if (p.IsEmpty || p.color != botColor) continue;
                if (p.type == PieceType.King || p.type == PieceType.Pawn) continue;

                board.squares[x, y] = new Piece();   // remove from the data
                if (pieceObjects[x, y] != null)
                {
                    Destroy(pieceObjects[x, y]);       // and from the scene
                    pieceObjects[x, y] = null;
                }
            }
        }

        positionCounts.Clear();   // a completely new position: old repetitions no longer count
        RecordPosition();
        ShowStatus("ADMIN: enemy pieces removed");
    }
}