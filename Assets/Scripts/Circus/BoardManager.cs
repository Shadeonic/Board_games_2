using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    [System.Serializable]
    public class TileVisual
    {
        public TileType type;
        public Material material;
    }

    public List<Tile> tiles;
    public TileVisual[] visuals;
    public Transform tilesParent;

    void Awake()
    {
        tiles = new List<Tile>(tilesParent.GetComponentsInChildren<Tile>());
    }

    void Start()
    {
        RandomizeBoard();
    }

    void RandomizeBoard()
    {
        // Tipi
        List<TileType> bag = new List<TileType>();
        AddToBag(bag, TileType.Safe, 6);
        AddToBag(bag, TileType.Nausea, 5);
        AddToBag(bag, TileType.Slippery, 5);
        AddToBag(bag, TileType.Skip, 5);
        AddToBag(bag, TileType.Mystery, 5);
        AddToBag(bag, TileType.Death, 2);

        if (bag.Count != tiles.Count - 2)
        {
            Debug.LogError("Bag has " + bag.Count + " but board needs " + (tiles.Count - 2) + " random tiles!");
            return;
        }

        // 2. Maisa
        Shuffle(bag);

        // 3. Cents vienmēr safe
        tiles[0].SetType(TileType.Safe, GetMaterial(TileType.Safe));
        for (int i = 1; i < tiles.Count-1; i++)
        {
            tiles[i].SetType(bag[i - 1], GetMaterial(bag[i - 1]));
        }
        int last = tiles.Count - 1;
        tiles[last].SetType(TileType.Finish, GetMaterial(TileType.Finish));
    }

    void AddToBag(List<TileType> bag, TileType type, int count)
    {
        for (int i = 0; i < count; i++) bag.Add(type);
    }

    void Shuffle(List<TileType> list)   // Fisher–Yates
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);   // int max is exclusive, so +1
            TileType temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }

    Material GetMaterial(TileType type)
    {
        foreach (TileVisual v in visuals)
            if (v.type == type) return v.material;

        Debug.LogWarning("No material for " + type);
        return null;
    }

    void OnDrawGizmos()
    {
        if (tilesParent == null) return;
        Tile[] t = tilesParent.GetComponentsInChildren<Tile>();

        Gizmos.color = Color.cyan;
        for (int i = 0; i < t.Length; i++)
        {
    #if UNITY_EDITOR
            UnityEditor.Handles.Label(t[i].transform.position + Vector3.up, i.ToString());
    #endif
            if (i + 1 < t.Length)
                Gizmos.DrawLine(t[i].transform.position + Vector3.up * 0.5f,
                                t[i + 1].transform.position + Vector3.up * 0.5f);
        }
    }
}