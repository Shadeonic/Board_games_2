using UnityEngine;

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

    ChessBoard board = new ChessBoard();
    GameObject[,] pieceObjects = new GameObject[8, 8];   // which GameObject stands on which square

    void Start()
    {
        BuildTiles();
        board.SetupStart();
        SpawnPieces();
        Debug.Log(board.Print());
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

    // Creates the GameObject for one piece (also used later for promotion)
    GameObject SpawnPiece(Piece p, int x, int y)
    {
        GameObject obj = (p.type == PieceType.King) ? SpawnKing(p, x, y) : SpawnNormalPiece(p, x, y);
        obj.name = p.color + "_" + p.type;   // White_Knight
        return obj;
    }

    GameObject SpawnNormalPiece(Piece p, int x, int y)
    {
        GameObject prefab = GetPrefab(p);
        Vector3 pos = SquareToWorld(x, y) + Vector3.up * pieceHeight;
        GameObject obj = Instantiate(prefab, pos, prefab.transform.rotation, transform);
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
        Vector3 pos = SquareToWorld(x, y) + Vector3.up * kingHeight;
        GameObject obj = Instantiate(prefab, pos, prefab.transform.rotation, transform);
        obj.transform.localScale = prefab.transform.localScale * kingScale;

        // the Circus movement script must not run in chess
        PlayerPiece circusScript = obj.GetComponent<PlayerPiece>();
        if (circusScript != null) circusScript.enabled = false;

        // name label above the head
        NameScript nameScript = obj.GetComponent<NameScript>();
        if (nameScript != null)
        {
            nameScript.SetPlayerName(p.color == PieceColor.White
                ? PlayerPrefs.GetString("PlayerName", "Player")
                : "Bot");
        }

        return obj;
    }

    GameObject GetPrefab(Piece p)
    {
        int index = (int)p.type - 1;   // Pawn = 1 in the enum → index 0 in the array
        return p.color == PieceColor.White ? whitePrefabs[index] : blackPrefabs[index];
    }
}