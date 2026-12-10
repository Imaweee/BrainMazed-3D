using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public enum TurnState
    {
        WaitingForRoll,
        Rolling,
        Moving,
        ResolvingTile
    }

    [Header("References")]
    [SerializeField] private DiceManager diceManager;
    [SerializeField] private PlayerTileTracker activePlayer;

    [Header("State (read-only at runtime)")]
    [SerializeField] private TurnState state = TurnState.WaitingForRoll;

    public TurnState State => state;

    private void OnEnable()
    {
        diceManager.OnRollStarted += HandleRollStarted;
        diceManager.OnDiceRolled += HandleDiceRolled;
        activePlayer.OnMovementFinished += HandleMovementFinished;
    }

    private void OnDisable()
    {
        diceManager.OnRollStarted -= HandleRollStarted;
        diceManager.OnDiceRolled -= HandleDiceRolled;
        activePlayer.OnMovementFinished -= HandleMovementFinished;
    }

    private void Start()
    {
        StartTurn();
    }

    private void StartTurn()
    {
        state = TurnState.WaitingForRoll;
        diceManager.CanRoll = true;
    }

    private void HandleRollStarted()
    {
        state = TurnState.Rolling;
        diceManager.CanRoll = false;
    }

    private void HandleDiceRolled(int value)
    {
        state = TurnState.Moving;
        activePlayer.BeginMovement(value);
    }

    private void HandleMovementFinished(Tile finalTile)
    {
        state = TurnState.ResolvingTile;
        ResolveTile(finalTile);
        StartTurn();
    }

    private void ResolveTile(Tile tile)
    {
        // Phases 9 and 11 replace this with real tile events.
        Debug.Log("Turn finished on " + tile.name + " (" + tile.Type + ")");
    }
}