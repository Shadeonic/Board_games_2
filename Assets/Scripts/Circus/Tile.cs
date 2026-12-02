using UnityEngine;

public enum TileType { Safe, Nausea, Slippery, Skip, Mystery, Death, Finish }

public class Tile : MonoBehaviour
{
    public TileType type;
    private Renderer rend;

    void Awake()
    {
        rend = GetComponent<Renderer>();
    }

    public void SetType(TileType newType, Material mat)
    {
        type = newType;
        rend.sharedMaterial = mat;
    }
}