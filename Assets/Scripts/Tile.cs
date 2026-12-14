using System.Collections.Generic;
using UnityEngine;

public enum TileType
{
    Normal,
    Start,
    Question,
    Treasure,
    Trap,
    Mystery,
    Challenge,
    Finish
}

public class Tile : MonoBehaviour
{
    [Header("Identity")]
    [SerializeField] private TileType tileType = TileType.Normal;

    [Header("Connections")]
    [SerializeField] private List<Tile> neighbors = new List<Tile>();

    public TileType Type => tileType;
    public IReadOnlyList<Tile> Neighbors => neighbors;

    public Vector3 StandPoint => transform.TransformPoint(Vector3.up * 0.5f);

    // slot -1 = tile center, 0 to 3 = the four corners (multiplayer).
    public Vector3 GetStandPoint(int slot)
    {
        Vector3 local = Vector3.up * 0.5f;

        switch (slot)
        {
            case 0: local += new Vector3(-0.2f, 0f, -0.2f); break;
            case 1: local += new Vector3(0.2f, 0f, -0.2f); break;
            case 2: local += new Vector3(-0.2f, 0f, 0.2f); break;
            case 3: local += new Vector3(0.2f, 0f, 0.2f); break;
        }

        return transform.TransformPoint(local);
    }

    public bool IsNeighbor(Tile other)
    {
        return other != null && neighbors.Contains(other);
    }

    public void SetNeighbors(List<Tile> newNeighbors)
    {
        neighbors = newNeighbors;
    }

    private void OnDrawGizmos()
    {
        Vector3 from = StandPoint + Vector3.up * 0.15f;

        if (tileType == TileType.Start)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(from, 0.2f);
        }
        else if (tileType == TileType.Finish)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(from, 0.2f);
        }

        Gizmos.color = Color.yellow;
        for (int i = 0; i < neighbors.Count; i++)
        {
            if (neighbors[i] == null) continue;
            Gizmos.DrawLine(from, neighbors[i].StandPoint + Vector3.up * 0.15f);
        }
    }
}