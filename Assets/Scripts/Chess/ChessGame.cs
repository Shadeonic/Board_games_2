using UnityEngine;

public class ChessGame : MonoBehaviour
{
    public GameObject tilePrefab;      // a square (Sprite or Quad)
    public Color lightColor = new Color(0.93f, 0.86f, 0.72f);
    public Color darkColor = new Color(0.55f, 0.38f, 0.25f);
    public float tileSize = 1f;

    ChessBoard board = new ChessBoard();

    void Start()
    {
        BuildTiles();
        board.SetupStart();
        Debug.Log(board.Print());
    }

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

    public Vector3 SquareToWorld(int x, int y)
    {
        return transform.position + new Vector3(x * tileSize, 0f, y * tileSize);
    }
}