using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class BoardDoctor : MonoBehaviour
{
    private struct ExpectedTile
    {
        public readonly string name;
        public readonly Vector3 position;
        public readonly float rotationZ;
        public readonly Vector3 scale;

        public ExpectedTile(string name, float x, float y, float z,
            float rotationZ = 0f, float sx = 2f, float sy = 0.5f, float sz = 2f)
        {
            this.name = name;
            position = new Vector3(x, y, z);
            this.rotationZ = rotationZ;
            scale = new Vector3(sx, sy, sz);
        }
    }

    // The board exactly as given in Phase 2.
    private static readonly ExpectedTile[] Layout =
    {
        new ExpectedTile("Tile_01", 0f, -0.25f, 0f),
        new ExpectedTile("Tile_02", 2f, -0.25f, 0f),
        new ExpectedTile("Tile_03", 4f, -0.25f, 0f),
        new ExpectedTile("Tile_04", 6f, -0.25f, 0f),
        new ExpectedTile("Tile_05", 8f, -0.25f, 0f),
        new ExpectedTile("Tile_06", 8f, -0.25f, 2f),
        new ExpectedTile("Tile_07", 8f, -0.25f, 4f),
        new ExpectedTile("Tile_08", 6f, 0f, 4f, -14f),
        new ExpectedTile("Tile_09", 4f, 0.25f, 4f),
        new ExpectedTile("Tile_10", 2f, 0.25f, 4f),
        new ExpectedTile("Tile_11", 0f, 0.25f, 4f),
        new ExpectedTile("Tile_12", 0f, 0.25f, 6f),
        new ExpectedTile("Tile_13", 0f, 0.25f, 8f),
        new ExpectedTile("Tile_14", 2f, 0.5f, 8f, 14f),
        new ExpectedTile("Tile_15", 4f, 0.75f, 8f),
        new ExpectedTile("Tile_16", 6f, 0.75f, 8f),
        new ExpectedTile("Tile_17", 8f, 0.9f, 8f, 0f, 2f, 0.2f, 1.2f),
        new ExpectedTile("Tile_18", 10f, 0.75f, 8f),
        new ExpectedTile("Tile_19", 12f, 0.75f, 8f)
    };

    [Header("Setup (found automatically if left empty)")]
    [SerializeField] private Transform tilesRoot;

    [Header("Check settings")]
    [SerializeField] private float maxHeightStep = 0.15f;
    [SerializeField] private float sampleOffset = 0.2f;
    [SerializeField] private float maxLinkDistance = 2.5f;

    private readonly List<string> problems = new List<string>();
    private readonly List<Tile> tiles = new List<Tile>();
    private float lowestTileBottom = float.MaxValue;

    private void Start()
    {
        Physics.SyncTransforms();

        CheckTiles();
        CheckLayout();
        CheckFallZone();
        CheckPlayers();
        CheckHud();

        if (problems.Count == 0)
        {
            Debug.Log("BoardDoctor: all checks passed.");
            return;
        }

        foreach (string problem in problems)
            Debug.LogWarning("BoardDoctor: " + problem);

        Debug.LogError("BoardDoctor found " + problems.Count +
            " problem(s). Read the yellow warnings above this line.");
    }

    private void CheckTiles()
    {
        if (tilesRoot == null)
        {
            GameObject found = GameObject.Find("Tiles");
            if (found != null) tilesRoot = found.transform;
        }

        if (tilesRoot == null)
        {
            problems.Add("Could not find the 'Tiles' object (Board > Tiles).");
            return;
        }

        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer < 0)
            problems.Add("The layer 'Ground' does not exist (Phase 4, step 1).");

        foreach (Transform child in tilesRoot)
        {
            Tile tile = child.GetComponent<Tile>();
            if (tile == null)
            {
                problems.Add(child.name + " has no Tile component. It is probably " +
                    "not an instance of the tile prefab.");
                continue;
            }

            tiles.Add(tile);
        }

        if (tiles.Count == 0)
        {
            problems.Add("No tiles found under " + tilesRoot.name + ".");
            return;
        }

        Debug.Log("BoardDoctor: found " + tiles.Count + " tiles.");

        List<string> startNames = new List<string>();
        List<string> finishNames = new List<string>();

        foreach (Tile tile in tiles)
        {
            if (groundLayer >= 0 && tile.gameObject.layer != groundLayer)
                problems.Add(tile.name + " is not on the 'Ground' layer.");

            Collider col = tile.GetComponent<Collider>();
            if (col == null)
            {
                problems.Add(tile.name + " has no collider.");
            }
            else
            {
                if (col.isTrigger)
                    problems.Add(tile.name + " has 'Is Trigger' ticked on its collider.");
                lowestTileBottom = Mathf.Min(lowestTileBottom, col.bounds.min.y);
            }

            if (tile.Neighbors.Count == 0)
                problems.Add(tile.name + " has no neighbors. Run Tile Manager > " +
                    "Collect Tiles and Auto Link Neighbors, then save the scene.");

            if (tile.Type == TileType.Start) startNames.Add(tile.name);
            if (tile.Type == TileType.Finish) finishNames.Add(tile.name);
        }

        Debug.Log("BoardDoctor: Start tile = [" + string.Join(", ", startNames) +
            "], Finish tile = [" + string.Join(", ", finishNames) + "].");

        if (startNames.Count != 1)
            problems.Add("Expected exactly 1 Start tile (Tile_01), found " +
                startNames.Count + ". Select Tile_01 and set Tile Type to Start.");

        if (finishNames.Count != 1)
            problems.Add("Expected exactly 1 Finish tile (Tile_19), found " +
                finishNames.Count + " (" + string.Join(", ", finishNames) + ").");

        foreach (Tile tile in tiles)
        {
            foreach (Tile neighbor in tile.Neighbors)
            {
                if (neighbor == null)
                {
                    problems.Add(tile.name + " has an empty entry in its Neighbors list.");
                    continue;
                }

                if (!neighbor.IsNeighbor(tile))
                    problems.Add(tile.name + " links to " + neighbor.name +
                        " but not the other way round.");

                // Check each pair only once.
                if (string.CompareOrdinal(tile.name, neighbor.name) > 0) continue;

                float flatDistance = Vector2.Distance(
                    new Vector2(tile.transform.position.x, tile.transform.position.z),
                    new Vector2(neighbor.transform.position.x, neighbor.transform.position.z));

                if (flatDistance > maxLinkDistance)
                {
                    problems.Add(tile.name + " is linked to " + neighbor.name +
                        " but they are " + flatDistance.ToString("0.0", CultureInfo.InvariantCulture) +
                        " apart. The saved links are out of date or a tile is misplaced. " +
                        "Fix the positions, then run Collect Tiles and Auto Link Neighbors.");
                    continue;
                }

                CheckStep(tile, neighbor);
            }
        }
    }

    private void CheckLayout()
    {
        foreach (ExpectedTile expected in Layout)
        {
            Tile tile = tiles.Find(x => x.name == expected.name);
            if (tile == null)
            {
                problems.Add("Missing tile '" + expected.name + "' under Tiles.");
                continue;
            }

            Transform tr = tile.transform;

            if (Vector3.Distance(tr.position, expected.position) > 0.06f)
            {
                problems.Add(expected.name + ": Position is " + Format(tr.position) +
                    " but should be " + Format(expected.position) + ".");
            }

            float angle = Quaternion.Angle(
                tr.rotation, Quaternion.Euler(0f, 0f, expected.rotationZ));
            if (angle > 1.5f)
            {
                Vector3 euler = tr.eulerAngles;
                Vector3 shown = new Vector3(
                    Mathf.DeltaAngle(0f, euler.x),
                    Mathf.DeltaAngle(0f, euler.y),
                    Mathf.DeltaAngle(0f, euler.z));

                problems.Add(expected.name + ": Rotation is " + Format(shown) +
                    " but should be (0, 0, " +
                    expected.rotationZ.ToString("0.##", CultureInfo.InvariantCulture) + ").");
            }

            if (Vector3.Distance(tr.lossyScale, expected.scale) > 0.02f)
            {
                problems.Add(expected.name + ": Scale is " + Format(tr.lossyScale) +
                    " but should be " + Format(expected.scale) + ".");
            }
        }
    }

    private void CheckStep(Tile a, Tile b)
    {
        Collider colA = a.GetComponent<Collider>();
        Collider colB = b.GetComponent<Collider>();
        if (colA == null || colB == null) return;

        Vector2 flatA = new Vector2(a.transform.position.x, a.transform.position.z);
        Vector2 flatB = new Vector2(b.transform.position.x, b.transform.position.z);

        Vector2 direction = (flatB - flatA).normalized;
        Vector2 middle = (flatA + flatB) * 0.5f;

        float heightA = TopHeightAt(colA, middle - direction * sampleOffset);
        float heightB = TopHeightAt(colB, middle + direction * sampleOffset);

        if (float.IsNaN(heightA) || float.IsNaN(heightB))
        {
            problems.Add("No walkable surface where " + a.name + " meets " + b.name +
                " (a gap or a wrong position).");
            return;
        }

        float step = Mathf.Abs(heightA - heightB);
        if (step > maxHeightStep)
        {
            problems.Add("Height step of " +
                step.ToString("0.00", CultureInfo.InvariantCulture) + " between " +
                a.name + " and " + b.name + ". Check the position and rotation of " +
                "both (a ramp may tilt the wrong way).");
        }
    }

    private static float TopHeightAt(Collider col, Vector2 flatPoint)
    {
        Ray ray = new Ray(new Vector3(flatPoint.x, 100f, flatPoint.y), Vector3.down);
        return col.Raycast(ray, out RaycastHit hit, 200f) ? hit.point.y : float.NaN;
    }

    private void CheckFallZone()
    {
        FallZone zone = FindFirstObjectByType<FallZone>();
        if (zone == null)
        {
            problems.Add("There is no FallZone in the scene. Create it under " +
                "Environment > DangerFloor (Phase 8, step 5) and add the Fall Zone component.");
            return;
        }

        BoxCollider box = zone.GetComponent<BoxCollider>();
        if (!box.isTrigger)
            problems.Add("FallZone: 'Is Trigger' is not ticked on its Box Collider.");

        Bounds bounds = box.bounds;

        if (tiles.Count > 0 && bounds.max.y > lowestTileBottom - 0.5f)
            problems.Add("FallZone is too high. Its top (" +
                bounds.max.y.ToString("0.0", CultureInfo.InvariantCulture) +
                ") must be well below the lowest tile.");

        foreach (Tile tile in tiles)
        {
            Vector3 p = tile.transform.position;
            if (p.x < bounds.min.x || p.x > bounds.max.x ||
                p.z < bounds.min.z || p.z > bounds.max.z)
            {
                problems.Add("FallZone does not reach under " + tile.name +
                    ". Increase its Size.");
            }
        }
    }

    private void CheckPlayers()
    {
        PlayerFallHandler[] handlers =
            FindObjectsByType<PlayerFallHandler>(FindObjectsSortMode.None);

        if (handlers.Length == 0)
        {
            problems.Add("No object in the scene has a Player Fall Handler component.");
            return;
        }

        foreach (PlayerFallHandler handler in handlers)
        {
            string n = handler.name;

            if (handler.GetComponent<PlayerData>() == null)
                problems.Add(n + " has no Player Data component.");
            if (handler.GetComponent<PlayerTileTracker>() == null)
                problems.Add(n + " has no Player Tile Tracker component.");
            if (handler.GetComponent<PlayerMovement>() == null)
                problems.Add(n + " has no Player Movement component.");

            Rigidbody rb = handler.GetComponent<Rigidbody>();
            if (rb == null)
            {
                problems.Add(n + " has no Rigidbody.");
            }
            else
            {
                if (rb.isKinematic)
                    problems.Add(n + ": the Rigidbody has 'Is Kinematic' ticked.");
                if (!rb.useGravity)
                    problems.Add(n + ": the Rigidbody has 'Use Gravity' unticked.");
                if ((rb.constraints & RigidbodyConstraints.FreezePosition) != 0)
                    problems.Add(n + ": a 'Freeze Position' box is ticked on the Rigidbody.");
            }

            Collider rootCollider = handler.GetComponent<Collider>();
            if (rootCollider == null)
            {
                problems.Add(n + " has no collider on the root object. Add a Capsule " +
                    "Collider: Center (0, 0.75, 0), Radius 0.3, Height 1.5, Direction Y-Axis.");
            }
            else
            {
                if (rootCollider.isTrigger)
                    problems.Add(n + ": its collider has 'Is Trigger' ticked.");

                CapsuleCollider capsule = rootCollider as CapsuleCollider;
                if (capsule == null)
                {
                    problems.Add(n + ": the root collider is a " +
                        rootCollider.GetType().Name + ". It should be a Capsule Collider.");
                }
                else if (Vector3.Distance(capsule.center, new Vector3(0f, 0.75f, 0f)) > 0.05f ||
                         Mathf.Abs(capsule.radius - 0.3f) > 0.02f ||
                         Mathf.Abs(capsule.height - 1.5f) > 0.05f ||
                         capsule.direction != 1)
                {
                    problems.Add(n + ": the Capsule Collider values are wrong. Use Center " +
                        "(0, 0.75, 0), Radius 0.3, Height 1.5, Direction Y-Axis.");
                }
            }

            foreach (Collider c in handler.GetComponentsInChildren<Collider>())
            {
                if (c.gameObject == handler.gameObject) continue;

                problems.Add(n + ": the child '" + c.name + "' has a " +
                    c.GetType().Name + ". Remove it (Phase 4, step 3).");
            }
        }
    }

    private void CheckHud()
    {
        if (FindFirstObjectByType<Canvas>() == null)
            problems.Add("There is no Canvas in the scene.");

        if (FindFirstObjectByType<StatsDisplay>() == null)
            problems.Add("No Stats Display component found. Add it to the StatsText " +
                "object (Phase 8, step 7).");
    }

    private static string Format(Vector3 v)
    {
        return "(" + v.x.ToString("0.##", CultureInfo.InvariantCulture) + ", " +
               v.y.ToString("0.##", CultureInfo.InvariantCulture) + ", " +
               v.z.ToString("0.##", CultureInfo.InvariantCulture) + ")";
    }
}