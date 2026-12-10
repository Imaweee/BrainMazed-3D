using System.Collections;
using UnityEngine;

public class PlayerFallHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerData playerData;
    [SerializeField] private PlayerTileTracker tileTracker;
    [SerializeField] private PlayerMovement movement;

    [Header("Respawn")]
    [SerializeField] private float respawnDelay = 0.6f;
    [SerializeField] private float respawnHeightOffset = 0.05f;

    [Header("State (read-only at runtime)")]
    [SerializeField] private bool isRespawning;

    public bool IsRespawning => isRespawning;

    public event System.Action OnFell;
    public event System.Action OnRespawned;

    public void HandleFall()
    {
        // Ignore repeat triggers while a fall is already being handled.
        if (isRespawning) return;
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