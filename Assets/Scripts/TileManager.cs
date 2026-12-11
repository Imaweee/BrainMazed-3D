using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class TileManager : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private Transform tilesRoot;
    [SerializeField] private List<Tile> tiles = new List<Tile>();

    [Header("Auto-link rules")]
    [SerializeField] private float maxLinkDistance = 2.3f;
    [SerializeField] private float maxHeightDifference = 0.6f;

    public IReadOnlyList<Tile> Tiles => tiles;
    public Tile StartTile { get; private set; }
    public Tile FinishTile { get; private set; }

    private void Awake()
    {
        tiles.RemoveAll(t => t == null);

        StartTile = tiles.Find(t => t != null && t.Type == TileType.Start);
        FinishTile = tiles.Find(t => t != null && t.Type == TileType.Finish);

        if (StartTile == null)
            Debug.LogWarning("TileManager: no tile is set to Start.");
        if (FinishTile == null)
            Debug.LogWarning("TileManager: no tile is set to Finish.");

        bool anyLinked = tiles.Exists(t => t != null && t.Neighbors.Count > 0);
        if (!anyLinked && tiles.Count > 0)
        {
            Debug.LogWarning("TileManager: no saved tile links. Linking for this " +
                "session only. Run 'Auto Link Neighbors' from the component menu " +
                "and save the scene.");
            LinkNeighbors();
        }
    }

    public int GetTileNumber(Tile tile)
    {
        return tiles.IndexOf(tile) + 1;
    }

    [ContextMenu("Collect Tiles")]
    private void CollectTiles()
    {
        if (tilesRoot == null)
        {
            Debug.LogError("TileManager: assign Tiles Root first.");
            return;
        }

#if UNITY_EDITOR
        Undo.RecordObject(this, "Collect Tiles");
#endif
        tiles.Clear();
        tiles.AddRange(tilesRoot.GetComponentsInChildren<Tile>(true));
        tiles.RemoveAll(t => t == null);
        tiles.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
#endif
        Debug.Log("TileManager: collected " + tiles.Count + " tiles.");
    }

    [ContextMenu("Auto Link Neighbors")]
    private void AutoLinkNeighbors()
    {
        tiles.RemoveAll(t => t == null);

        if (tiles.Count == 0)
        {
            Debug.LogError("TileManager: run 'Collect Tiles' first.");
            return;
        }

#if UNITY_EDITOR
        foreach (Tile tile in tiles)
            Undo.RecordObject(tile, "Auto Link Neighbors");
#endif
        LinkNeighbors();
#if UNITY_EDITOR
        foreach (Tile tile in tiles)
        {
            EditorUtility.SetDirty(tile);
            PrefabUtility.RecordPrefabInstancePropertyModifications(tile);
        }
#endif
        Debug.Log("TileManager: linked " + tiles.Count + " tiles.");
    }

    private void LinkNeighbors()
    {
        tiles.RemoveAll(t => t == null);

        for (int i = 0; i < tiles.Count; i++)
        {
            List<Tile> found = new List<Tile>();

            for (int j = 0; j < tiles.Count; j++)
            {
                if (i == j) continue;
                if (AreAdjacent(tiles[i], tiles[j])) found.Add(tiles[j]);
            }

            tiles[i].SetNeighbors(found);
        }
    }

    private bool AreAdjacent(Tile a, Tile b)
    {
        if (a == null || b == null) return false;

        Vector3 pa = a.StandPoint;
        Vector3 pb = b.StandPoint;

        float horizontal = Vector2.Distance(
            new Vector2(pa.x, pa.z), new Vector2(pb.x, pb.z));
        float height = Mathf.Abs(pa.y - pb.y);

        return horizontal <= maxLinkDistance && height <= maxHeightDifference;
    }
}