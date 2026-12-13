using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class TileManager : MonoBehaviour
{
    [Header("Setup (found automatically if left empty)")]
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
        EnsureTileList();
        EnsureLinks();

        StartTile = tiles.Find(t => t.Type == TileType.Start);
        FinishTile = tiles.Find(t => t.Type == TileType.Finish);

        if (StartTile == null)
            Debug.LogWarning("TileManager: no tile is set to Start (Tile_01).");
        if (FinishTile == null)
            Debug.LogWarning("TileManager: no tile is set to Finish (Tile_19).");
    }

    public int GetTileNumber(Tile tile)
    {
        return tiles.IndexOf(tile) + 1;
    }

    // ---- Runtime safety net: rebuild anything that was not saved ----

    private void EnsureTileList()
    {
        if (tilesRoot == null)
        {
            GameObject found = GameObject.Find("Tiles");
            if (found != null) tilesRoot = found.transform;
        }

        tiles.RemoveAll(t => t == null);

        if (tilesRoot == null)
        {
            Debug.LogError("TileManager: could not find the 'Tiles' object " +
                "(Board > Tiles). Assign it to Tiles Root.", this);
            return;
        }

        int actual = tilesRoot.GetComponentsInChildren<Tile>(true).Length;
        if (tiles.Count != actual)
        {
            Debug.LogWarning("TileManager: the saved tile list had " + tiles.Count +
                " entries but there are " + actual + " tiles. The list was rebuilt " +
                "for this session. To save it: stop the game, use the dots menu on " +
                "this component > 'Collect And Link', then save the scene.", this);
            FillTileList();
        }
    }

    private void EnsureLinks()
    {
        if (!HasMissingLinks()) return;

        Debug.LogWarning("TileManager: the saved tile links were missing or out of " +
            "date. They were rebuilt for this session. To save them: stop the game, " +
            "use the dots menu on this component > 'Collect And Link', then save " +
            "the scene.", this);
        LinkNeighbors();
    }

    private bool HasMissingLinks()
    {
        foreach (Tile tile in tiles)
        {
            if (tile.Neighbors.Count == 0) return true;

            foreach (Tile neighbor in tile.Neighbors)
            {
                if (neighbor == null) return true;
            }
        }

        return false;
    }

    // ---- Core work ----

    private void FillTileList()
    {
        tiles.Clear();
        tiles.AddRange(tilesRoot.GetComponentsInChildren<Tile>(true));
        tiles.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
    }

    private void LinkNeighbors()
    {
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
        Vector3 pa = a.StandPoint;
        Vector3 pb = b.StandPoint;

        float horizontal = Vector2.Distance(
            new Vector2(pa.x, pa.z), new Vector2(pb.x, pb.z));
        float height = Mathf.Abs(pa.y - pb.y);

        return horizontal <= maxLinkDistance && height <= maxHeightDifference;
    }

    // ---- Editor menu (use the dots menu on this component) ----

    [ContextMenu("Collect And Link (game must be stopped)")]
    private void CollectAndLink()
    {
        if (!CanEditNow()) return;

        CollectTilesSaved();
        if (tiles.Count > 0) LinkNeighborsSaved();
    }

    [ContextMenu("Collect Tiles")]
    private void CollectTiles()
    {
        if (!CanEditNow()) return;
        CollectTilesSaved();
    }

    [ContextMenu("Auto Link Neighbors")]
    private void AutoLinkNeighbors()
    {
        if (!CanEditNow()) return;

        if (tiles.Count == 0)
        {
            Debug.LogError("TileManager: run 'Collect Tiles' first.", this);
            return;
        }

        LinkNeighborsSaved();
    }

    private bool CanEditNow()
    {
        if (Application.isPlaying)
        {
            Debug.LogError("TileManager: stop the game first (press the Play button " +
                "again), then use this menu. Changes made while the game runs are " +
                "lost when it stops.", this);
            return false;
        }

        if (tilesRoot == null)
        {
            GameObject found = GameObject.Find("Tiles");
            if (found != null) tilesRoot = found.transform;
        }

        if (tilesRoot == null)
        {
            Debug.LogError("TileManager: assign Board > Tiles to Tiles Root first.", this);
            return false;
        }

        return true;
    }

    private void CollectTilesSaved()
    {
#if UNITY_EDITOR
        Undo.RecordObject(this, "Collect Tiles");
#endif
        FillTileList();
#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
        Debug.Log("TileManager: collected " + tiles.Count + " tiles.", this);
    }

    private void LinkNeighborsSaved()
    {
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
        EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
        Debug.Log("TileManager: linked " + tiles.Count + " tiles. Now save the scene " +
            "(Ctrl/Cmd+S).", this);
    }
}