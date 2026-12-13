using System.Collections.Generic;
using UnityEngine;

public class SpecialTileDoctor : MonoBehaviour
{
    private struct PlannedTile
    {
        public readonly string name;
        public readonly TileType type;
        public readonly string material;

        public PlannedTile(string name, TileType type, string material)
        {
            this.name = name;
            this.type = type;
            this.material = material;
        }
    }

    private static readonly PlannedTile[] Plan =
    {
        new PlannedTile("Tile_01", TileType.Start, "Mat_Start"),
        new PlannedTile("Tile_03", TileType.Question, "Mat_Glow_Question"),
        new PlannedTile("Tile_04", TileType.Treasure, "Mat_Glow_Treasure"),
        new PlannedTile("Tile_06", TileType.Question, "Mat_Glow_Question"),
        new PlannedTile("Tile_07", TileType.Trap, "Mat_Glow_Trap"),
        new PlannedTile("Tile_09", TileType.Mystery, "Mat_Glow_Mystery"),
        new PlannedTile("Tile_10", TileType.Question, "Mat_Glow_Question"),
        new PlannedTile("Tile_12", TileType.Challenge, "Mat_Glow_Challenge"),
        new PlannedTile("Tile_13", TileType.Treasure, "Mat_Glow_Treasure"),
        new PlannedTile("Tile_15", TileType.Question, "Mat_Glow_Question"),
        new PlannedTile("Tile_16", TileType.Trap, "Mat_Glow_Trap"),
        new PlannedTile("Tile_18", TileType.Mystery, "Mat_Glow_Mystery"),
        new PlannedTile("Tile_19", TileType.Finish, "Mat_Finish")
    };

    private void Start()
    {
        List<string> problems = new List<string>();

        CheckTiles(problems);
        CheckManagers(problems);

        if (problems.Count == 0)
        {
            Debug.Log("SpecialTileDoctor: all checks passed.");
            return;
        }

        foreach (string problem in problems)
            Debug.LogWarning("SpecialTileDoctor: " + problem);

        Debug.LogError("SpecialTileDoctor found " + problems.Count +
            " problem(s). Read the yellow warnings above this line.");
    }

    private void CheckTiles(List<string> problems)
    {
        GameObject root = GameObject.Find("Tiles");
        if (root == null)
        {
            problems.Add("Could not find the 'Tiles' object (Board > Tiles).");
            return;
        }

        Dictionary<string, Tile> byName = new Dictionary<string, Tile>();

        foreach (Transform child in root.transform)
        {
            Tile tile = child.GetComponent<Tile>();
            if (tile == null) continue;

            if (byName.ContainsKey(child.name))
                problems.Add("Two tiles are named '" + child.name +
                    "'. Delete the extra one.");

            byName[child.name] = tile;
        }

        HashSet<string> plannedNames = new HashSet<string>();

        foreach (PlannedTile entry in Plan)
        {
            plannedNames.Add(entry.name);

            if (!byName.TryGetValue(entry.name, out Tile tile))
            {
                problems.Add("Missing tile '" + entry.name +
                    "'. Drag the right variant into Board > Tiles and name it exactly " +
                    entry.name + ".");
                continue;
            }

            if (tile.Type != entry.type)
                problems.Add(entry.name + ": Tile Type is " + tile.Type +
                    " but should be " + entry.type + ".");

            Renderer rend = tile.GetComponent<Renderer>();
            string materialName = rend != null && rend.sharedMaterial != null
                ? rend.sharedMaterial.name
                : "none";

            if (materialName != entry.material)
                problems.Add(entry.name + ": the material is " + materialName +
                    " but should be " + entry.material + ".");
        }

        foreach (KeyValuePair<string, Tile> pair in byName)
        {
            if (plannedNames.Contains(pair.Key)) continue;

            if (pair.Value.Type != TileType.Normal)
                problems.Add(pair.Key + " has the type " + pair.Value.Type +
                    " but should be Normal.");
        }

        TileManager manager = FindFirstObjectByType<TileManager>();
        if (manager == null)
        {
            problems.Add("There is no TileManager in the scene.");
        }
        else
        {
            bool missingEntry = false;
            foreach (Tile tile in manager.Tiles)
            {
                if (tile == null) missingEntry = true;
            }

            if (missingEntry || manager.Tiles.Count != byName.Count)
                problems.Add("The TileManager list is out of date (it has " +
                    manager.Tiles.Count + " entries, there are " + byName.Count +
                    " tiles). On TileManager use the dots menu: Collect Tiles, then " +
                    "Auto Link Neighbors, then save the scene.");
        }

        foreach (KeyValuePair<string, Tile> pair in byName)
        {
            bool brokenLink = false;
            foreach (Tile neighbor in pair.Value.Neighbors)
            {
                if (neighbor == null) brokenLink = true;
            }

            if (brokenLink)
                problems.Add(pair.Key + " is linked to a tile that no longer exists. " +
                    "Run Collect Tiles and Auto Link Neighbors on the TileManager.");
            else if (pair.Value.Neighbors.Count == 0)
                problems.Add(pair.Key + " has no neighbors. Run Auto Link Neighbors.");
        }
    }

    private void CheckManagers(List<string> problems)
    {
        if (FindFirstObjectByType<GameManager>() == null)
            problems.Add("There is no GameManager in the scene.");

        if (FindFirstObjectByType<TileEventManager>() == null)
            problems.Add("There is no TileEventManager in the scene.");

        MessageDisplay message = FindFirstObjectByType<MessageDisplay>();
        if (message == null)
            problems.Add("There is no MessageDisplay in the scene (GameCanvas > " +
                "EventMessageText).");
        else if (!message.HasText)
            problems.Add("The MessageDisplay is not on an object with a TextMeshPro text.");
    }
}