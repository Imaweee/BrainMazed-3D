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

    [Header("Detection")]
    [SerializeField] private float fallYLimit = -6f;
    [SerializeField] private float airborneSpeed = -2.5f;

    [Header("State (read-only at runtime)")]
    [SerializeField] private bool isRespawning;

    private Rigidbody body;
    private FallPose pose;

    public bool IsRespawning => isRespawning;

    public event System.Action OnFell;
    public event System.Action OnRespawned;

    private void Awake()
    {
        if (playerData == null) playerData = GetComponent<PlayerData>();
        if (tileTracker == null) tileTracker = GetComponent<PlayerTileTracker>();
        if (movement == null) movement = GetComponent<PlayerMovement>();

        body = GetComponent<Rigidbody>();

        pose = GetComponent<FallPose>();
        if (pose == null) pose = gameObject.AddComponent<FallPose>();

        if (playerData == null || tileTracker == null || movement == null)
        {
            Debug.LogError("PlayerFallHandler: Player Data, Player Tile Tracker and " +
                "Player Movement must all be on the same object as this script.", this);
        }
    }

    private void Update()
    {
        if (isRespawning) return;

        bool dropping = body != null && body.linearVelocity.y < airborneSpeed;
        if (pose != null && pose.IsFalling != dropping)
        {
            pose.SetFalling(dropping);
        }

        if (transform.position.y < fallYLimit)
        {
            Debug.LogWarning("PlayerFallHandler: backup fall detection was used. " +
                "Check the FallZone.", this);
            HandleFall();
        }
    }

    public void HandleFall()
    {
        if (isRespawning) return;
        if (playerData == null || tileTracker == null || movement == null) return;

        StartCoroutine(FallRoutine());
    }

    private IEnumerator FallRoutine()
    {
        isRespawning = true;

        playerData.ApplyFallPenalty();
        movement.CanMove = false;
        if (pose != null) pose.SetFalling(true);
        OnFell?.Invoke();
        Debug.Log(playerData.PlayerName + " fell. Penalty applied.");

        yield return new WaitForSeconds(respawnDelay);

        Tile safeTile = tileTracker.CurrentTile;
        if (safeTile != null)
        {
            Vector3 respawnPos = tileTracker.GetStandPosition(safeTile) + Vector3.up * respawnHeightOffset;
            movement.TeleportTo(respawnPos);
        }
        else
        {
            Debug.LogError("PlayerFallHandler: no safe tile known to respawn on.");
        }

        if (pose != null) pose.SetFalling(false);
        movement.CanMove = tileTracker.IsMoving;

        isRespawning = false;
        OnRespawned?.Invoke();
    }
}