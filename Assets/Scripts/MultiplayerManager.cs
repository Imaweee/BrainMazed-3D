using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MultiplayerManager : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private Transform playersRoot;
    [SerializeField] private GameObject[] playerPrefabs = new GameObject[4];
    [SerializeField] private Color[] playerColors =
    {
        new Color32(229, 57, 53, 255),
        new Color32(30, 136, 229, 255),
        new Color32(67, 160, 71, 255),
        new Color32(253, 216, 53, 255)
    };

    [Header("Testing (0 = use the main menu choice)")]
    [SerializeField, Range(0, 4)] private int testPlayerCount;

    private readonly List<PlayerTileTracker> players = new List<PlayerTileTracker>();

    public IReadOnlyList<PlayerTileTracker> Players => players;

    private void Awake()
    {
        if (playersRoot == null)
        {
            GameObject root = GameObject.Find("Players");
            if (root != null) playersRoot = root.transform;
        }

        int playerLayer = LayerMask.NameToLayer("Player");
        if (playerLayer >= 0)
            Physics.IgnoreLayerCollision(playerLayer, playerLayer, true);

        SpawnPlayers();
    }

    private void SpawnPlayers()
    {
        int count = testPlayerCount > 0 ? testPlayerCount : GameSettings.PlayerCount;
        count = Mathf.Clamp(count, 1, 4);

        Tile startTile = FindStartTile();
        if (startTile == null)
        {
            Debug.LogError("MultiplayerManager: no tile has the Tile Type Start.", this);
            return;
        }

        for (int i = 0; i < count; i++)
        {
            if (playerPrefabs == null || playerPrefabs.Length <= i || playerPrefabs[i] == null)
            {
                Debug.LogError("MultiplayerManager: Player Prefabs slot " + i +
                    " is empty.", this);
                continue;
            }

            int slot = count > 1 ? i : -1;
            Vector3 position = startTile.GetStandPoint(slot) + Vector3.up * 0.05f;

            GameObject instance = Instantiate(
                playerPrefabs[i], position, Quaternion.identity, playersRoot);
            instance.name = "Player " + (i + 1);

            PlayerData data = instance.GetComponent<PlayerData>();
            PlayerTileTracker tracker = instance.GetComponent<PlayerTileTracker>();

            string missing = FindMissingComponents(instance);
            if (missing.Length > 0)
            {
                Debug.LogError("MultiplayerManager: the prefab '" + playerPrefabs[i].name +
                    "' is missing: " + missing + ". Open the prefab and add them.", this);
                Destroy(instance);
                continue;
            }

            Color color = i < playerColors.Length ? playerColors[i] : Color.white;
            data.SetIdentity("Player " + (i + 1), color);
            tracker.SetSlot(slot);
            players.Add(tracker);
        }

        Debug.Log("MultiplayerManager: spawned " + players.Count + " player(s).");
    }

    private static string FindMissingComponents(GameObject instance)
    {
        List<string> missing = new List<string>();

        if (instance.GetComponent<Rigidbody>() == null) missing.Add("Rigidbody");
        if (instance.GetComponent<CapsuleCollider>() == null) missing.Add("Capsule Collider");
        if (instance.GetComponent<PlayerMovement>() == null) missing.Add("Player Movement");
        if (instance.GetComponent<PlayerTileTracker>() == null) missing.Add("Player Tile Tracker");
        if (instance.GetComponent<PlayerData>() == null) missing.Add("Player Data");
        if (instance.GetComponent<PlayerFallHandler>() == null) missing.Add("Player Fall Handler");

        return string.Join(", ", missing);
    }

    private static Tile FindStartTile()
    {
        foreach (Tile tile in FindObjectsByType<Tile>(FindObjectsSortMode.None))
        {
            if (tile.Type == TileType.Start) return tile;
        }

        return null;
    }
}