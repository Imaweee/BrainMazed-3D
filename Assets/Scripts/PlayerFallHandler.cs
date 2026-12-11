using System.Collections;
using UnityEngine;

public class PlayerFallHandler : MonoBehaviour
{
    [Header("References (filled automatically if left empty)")]
    [SerializeField] private PlayerData playerData;
    [SerializeField] private PlayerTileTracker tileTracker;
    [SerializeField] private PlayerMovement movement;

    [Header("Respawn")]
    [SerializeField] private float respawnDelay = 0.6f;
    [SerializeField] private float respawnHeightOffset = 0.05f;

    [Header("Backup detection")]
    [SerializeField] private float fallYLimit = -6f;

    [Header("State (read-only at runtime)")]
    [SerializeField] private bool isRespawning;

    public bool IsRespawning => isRespawning;

    public event System.Action OnFell;
    public event System.Action OnRespawned;

    private void Awake()
    {
        if (playerData == null) playerData = GetComponent<PlayerData>();
        if (tileTracker == null) tileTracker = GetComponent<PlayerTileTracker>();
        if (movement == null) movement = GetComponent<PlayerMovement>();

        if (playerData == null || tileTracker == null || movement == null)
        {
            Debug.LogError("PlayerFallHandler: Player Data, Player Tile Tracker and " +
                "Player Movement must all be on the same object as this script.", this);
        }
    }

    private void Update()
    {
        // Backup: if the player passes the fall zone, still count the fall.
        if (!isRespawning && transform.position.y < fallYLimit)
        {
            Debug.LogWarning("PlayerFallHandler: backup fall detection was used. " +
                "Check the FallZone.", this);
            HandleFall();
        }
    }

    public void HandleFall()
    {
        // Ignore repeat triggers while a fall is already being handled.
        if (isRespawning) return;
        if (playerData == null || tileTracker == null || movement == null) return;

        StartCoroutine(FallRoutine());
    }

    private IEnumerator FallRoutine()
    {
        isRespawning = true;

        // One penalty per fall: -1 point, streak reset, fall counted.
        playerData.ApplyFallPenalty();
        movement.CanMove = false;
        OnFell?.Invoke();
        Debug.Log(playerData.PlayerName + " fell. Penalty applied.");

        yield return new WaitForSeconds(respawnDelay);

        // The tracker keeps the last tile the player stood on: our safe tile.
        Tile safeTile = tileTracker.CurrentTile;
        if (safeTile != null)
        {
            movement.TeleportTo(
                safeTile.StandPoint + Vector3.up * respawnHeightOffset);
        }
        else
        {
            Debug.LogError("PlayerFallHandler: no safe tile known to respawn on.");
        }

        // Give control back only if the movement phase is still running.
        movement.CanMove = tileTracker.IsMoving;

        isRespawning = false;
        OnRespawned?.Invoke();
    }
}