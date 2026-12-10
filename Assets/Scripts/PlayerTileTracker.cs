using System.Collections.Generic;
using UnityEngine;

public class PlayerTileTracker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement movement;

    [Header("Tile Detection")]
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float rayStartHeight = 0.5f;
    [SerializeField] private float rayLength = 1.5f;

    [Header("State (read-only at runtime)")]
    [SerializeField] private Tile currentTile;
    [SerializeField] private int movementAllowance;
    [SerializeField] private int remainingMoves;
    [SerializeField] private int tilesMoved;
    [SerializeField] private bool isMoving;

    private readonly List<Tile> path = new List<Tile>();
    private Tile finishedTile;

    public event System.Action<Tile> OnTileEntered;
    public event System.Action<int, int> OnMovesChanged;   // remaining, allowance
    public event System.Action<Tile> OnMovementFinished;

    public Tile CurrentTile => currentTile;
    public int MovementAllowance => movementAllowance;
    public int RemainingMoves => remainingMoves;
    public int TilesMoved => tilesMoved;
    public bool IsMoving => isMoving;

    private void Start()
    {
        currentTile = DetectTile();
        movement.CanMove = false;
    }

    private void Update()
    {
        Tile detected = DetectTile();
        if (detected == null || detected == currentTile) return;
        HandleTileChange(detected);
    }

    public void BeginMovement(int allowance)
    {
        if (isMoving) return;

        Tile detected = DetectTile();
        if (detected != null) currentTile = detected;

        if (currentTile == null)
        {
            Debug.LogError("PlayerTileTracker: the player is not standing on a tile.");
            return;
        }

        movementAllowance = allowance;
        remainingMoves = allowance;
        tilesMoved = 0;

        path.Clear();
        path.Add(currentTile);

        isMoving = true;
        movement.CanMove = true;
        OnMovesChanged?.Invoke(remainingMoves, movementAllowance);
    }

    private Tile DetectTile()
    {
        Vector3 origin = transform.position + Vector3.up * rayStartHeight;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayLength,
                groundMask, QueryTriggerInteraction.Ignore))
        {
            return hit.collider.GetComponent<Tile>();
        }

        return null;
    }

    private void HandleTileChange(Tile newTile)
    {
        // Not in a movement phase: just keep the current tile up to date.
        if (!isMoving)
        {
            currentTile = newTile;
            return;
        }

        // Stepping back onto the previous tile refunds one move.
        if (path.Count >= 2 && newTile == path[path.Count - 2])
        {
            path.RemoveAt(path.Count - 1);
            currentTile = newTile;
            remainingMoves++;
            tilesMoved--;
            OnMovesChanged?.Invoke(remainingMoves, movementAllowance);
            return;
        }

        // Valid forward step: a connected neighbor, with allowance left.
        if (currentTile != null && currentTile.IsNeighbor(newTile) && remainingMoves > 0)
        {
            path.Add(newTile);
            currentTile = newTile;
            remainingMoves--;
            tilesMoved++;

            OnTileEntered?.Invoke(newTile);
            OnMovesChanged?.Invoke(remainingMoves, movementAllowance);

            if (remainingMoves == 0 || newTile.Type == TileType.Finish)
                FinishMovement();

            return;
        }

        // Anything else is illegal (skipped tile or disconnected path).
        Debug.LogWarning("PlayerTileTracker: illegal move to " + newTile.name +
            ". Returning to " + currentTile.name + ".");
        movement.TeleportTo(currentTile.StandPoint + Vector3.up * 0.05f);
    }

    private void FinishMovement()
    {
        isMoving = false;
        finishedTile = currentTile;

        // Lock input immediately so the player cannot exceed the roll.
        movement.CanMove = false;

        movement.GlideFinished += HandleGlideFinished;
        movement.GlideTo(finishedTile.StandPoint);
    }

    private void HandleGlideFinished()
    {
        movement.GlideFinished -= HandleGlideFinished;
        OnMovementFinished?.Invoke(finishedTile);
    }
}