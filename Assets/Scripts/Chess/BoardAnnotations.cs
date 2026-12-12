using System.Collections.Generic;
using UnityEngine;

// Planning marks like on Lichess:
//   right-click a square            → mark it (again → unmark)
//   right-click and drag to a square → arrow (again → remove)
//   left-click or any move          → everything disappears
public class BoardAnnotations : MonoBehaviour
{
    public ChessGame game;

    [Header("Marks")]
    public GameObject markPrefab;   // a flat square, e.g. the Highlight prefab
    public Color markColor = new Color(0.1f, 0.6f, 1f, 0.6f);

    [Header("Arrows")]
    public Material arrowMaterial;  // e.g. Sprite-Unlit-Default (leave empty = found automatically)
    public Color arrowColor = new Color(1f, 0.6f, 0f, 0.85f);
    public float arrowWidth = 0.18f;
    public float headLength = 0.4f;
    public float headWidth = 0.45f;
    public float height = 0.03f;    // just above the tiles and highlights

    Dictionary<Vector2Int, GameObject> marks = new Dictionary<Vector2Int, GameObject>();
    Dictionary<(Vector2Int, Vector2Int), GameObject> arrows = new Dictionary<(Vector2Int, Vector2Int), GameObject>();

    bool dragging;
    Vector2Int dragStart;
    Material fallbackMaterial;

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (Input.GetMouseButtonDown(0))   // left click clears
        {
            ClearAll();
            return;
        }

        if (Input.GetMouseButtonDown(1) && game.TryGetSquareUnderMouse(out Vector2Int start))
        {
            dragging = true;
            dragStart = start;
        }

        if (Input.GetMouseButtonUp(1) && dragging)
        {
            dragging = false;
            if (!game.TryGetSquareUnderMouse(out Vector2Int end)) return;

            if (end == dragStart) ToggleMark(end);        // released on the same square → mark
            else ToggleArrow(dragStart, end);             // released elsewhere → arrow
        }
    }

    public void ClearAll()
    {
        foreach (GameObject m in marks.Values) Destroy(m);
        foreach (GameObject a in arrows.Values) Destroy(a);
        marks.Clear();
        arrows.Clear();
    }

    // ---------- Marks ----------

    void ToggleMark(Vector2Int square)
    {
        if (marks.TryGetValue(square, out GameObject existing))
        {
            Destroy(existing);
            marks.Remove(square);
            return;
        }

        Vector3 pos = game.SquareToWorld(square.x, square.y) + Vector3.up * height;
        GameObject mark = Instantiate(markPrefab, pos, markPrefab.transform.rotation, transform);
        mark.GetComponent<SpriteRenderer>().color = markColor;
        marks[square] = mark;
    }

    // ---------- Arrows ----------

    void ToggleArrow(Vector2Int from, Vector2Int to)
    {
        var key = (from, to);
        if (arrows.TryGetValue(key, out GameObject existing))
        {
            Destroy(existing);
            arrows.Remove(key);
            return;
        }

        arrows[key] = CreateArrow(from, to);
    }

    // An arrow = two flat lines: a straight shaft + a head whose width shrinks to 0 (a triangle)
    GameObject CreateArrow(Vector2Int from, Vector2Int to)
    {
        Vector3 a = game.SquareToWorld(from.x, from.y) + Vector3.up * height;
        Vector3 b = game.SquareToWorld(to.x, to.y) + Vector3.up * height;
        Vector3 dir = (b - a).normalized;

        Vector3 shaftStart = a + dir * 0.25f * game.tileSize;   // start a bit away from the centre
        Vector3 headStart = b - dir * headLength;

        GameObject arrow = new GameObject("Arrow");
        arrow.transform.SetParent(transform);
        arrow.transform.rotation = Quaternion.Euler(90f, 0f, 0f);   // makes the lines lie flat on the board

        MakeLine(arrow, "Shaft", shaftStart, headStart, arrowWidth, arrowWidth);
        MakeLine(arrow, "Head", headStart, b, headWidth, 0f);
        return arrow;
    }

    void MakeLine(GameObject parent, string name, Vector3 start, Vector3 end, float startWidth, float endWidth)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);

        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);
        lr.startWidth = startWidth;
        lr.endWidth = endWidth;
        lr.alignment = LineAlignment.TransformZ;   // face the parent's direction = flat
        lr.material = GetMaterial();
        lr.startColor = arrowColor;
        lr.endColor = arrowColor;
    }

    Material GetMaterial()
    {
        if (arrowMaterial != null) return arrowMaterial;
        if (fallbackMaterial == null) fallbackMaterial = new Material(Shader.Find("Sprites/Default"));
        return fallbackMaterial;
    }
}
