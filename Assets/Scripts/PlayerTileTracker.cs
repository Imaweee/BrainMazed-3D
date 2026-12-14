using System.Collections.Generic;
using UnityEngine;

public class PlayerTileTracker : MonoBehaviour
{
    [Header("References (found automatically if left empty)")]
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
    [SerializeField] private int slot = -1;

    private readonly List<Tile> path = new List<Tile>();
    private Tile finishedTile;

    public event System.Action<Tile> OnTileEntered;
    public event System.Action<int, int> OnMovesChanged;
    public event System.Action<Tile> OnMovementFinished;

    public Tile CurrentTile => currentTile;
    public int MovementAllowance => movementAllowance;
    public int RemainingMoves => remainingMoves;
    public int TilesMoved => tilesMoved;
    public bool IsMoving => isMoving;

    private void Awake()
    {
        if (movement == null) movement = GetComponent<PlayerMovement>();
    }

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

    public void SetSlot(int newSlot)
    {
        slot = newSlot;
    }

    public Vector3 GetStandPosition(Tile tile)
    {
        return tile.GetStandPoint(slot);
    }

    public void BeginMovement(int allowance)
    {
        if (isMoving) return;

        Tile detected = DetectTile();
        if (detected != null) currentTile = detected;

        if (currentTile == null)
        {
            Debug.LogError("PlayerTileTracker: " + name + " is not standing on a tile.");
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
        if (!isMoving)
        {
            currentTile = newTile;
            return;
        }

        if (path.Count >= 2 && newTile == path[path.Count - 2])
        {
            path.RemoveAt(path.Count - 1);
            currentTile = newTile;
            remainingMoves++;
            tilesMoved--;
            OnMovesChanged?.Invoke(remainingMoves, movementAllowance);
            return;
        }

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

        Debug.LogWarning("PlayerTileTracker: illegal move to " + newTile.name +
            ". Returning to " + currentTile.name + ".");
        movement.TeleportTo(GetStandPosition(currentTile) + Vector3.up * 0.05f);
    }

    private void FinishMovement()
    {
        isMoving = false;
        finishedTile = currentTile;

        movement.CanMove = false;

        movement.GlideFinished += HandleGlideFinished;
        movement.GlideTo(GetStandPosition(finishedTile));
    }

    private void HandleGlideFinished()
    {
        movement.GlideFinished -= HandleGlideFinished;
        OnMovementFinished?.Invoke(finishedTile);
    }
}