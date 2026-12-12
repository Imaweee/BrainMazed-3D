using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public enum TurnState
    {
        WaitingForRoll,
        Rolling,
        Moving,
        ResolvingTile,
        AnsweringQuestion
    }

    [Header("References (Question Manager is found automatically if left empty)")]
    [SerializeField] private DiceManager diceManager;
    [SerializeField] private PlayerTileTracker activePlayer;
    [SerializeField] private QuestionManager questionManager;

    [Header("State (read-only at runtime)")]
    [SerializeField] private TurnState state = TurnState.WaitingForRoll;

    public TurnState State => state;
    public bool HasQuestionManager => questionManager != null;

    private void Awake()
    {
        if (questionManager == null)
            questionManager = FindFirstObjectByType<QuestionManager>();
    }

    private void OnEnable()
    {
        diceManager.OnRollStarted += HandleRollStarted;
        diceManager.OnDiceRolled += HandleDiceRolled;
        activePlayer.OnMovementFinished += HandleMovementFinished;

        if (questionManager != null)
            questionManager.OnQuestionClosed += HandleQuestionClosed;
    }

    private void OnDisable()
    {
        diceManager.OnRollStarted -= HandleRollStarted;
        diceManager.OnDiceRolled -= HandleDiceRolled;
        activePlayer.OnMovementFinished -= HandleMovementFinished;

        if (questionManager != null)
            questionManager.OnQuestionClosed -= HandleQuestionClosed;
    }

    private void Start()
    {
        if (questionManager == null)
            Debug.LogError("TurnManager: there is no QuestionManager in the scene.", this);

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
        Debug.Log("TurnManager: stopped on " + finalTile.name +
            " - its Tile Type is " + finalTile.Type + ".");
        ResolveTile(finalTile);
    }

    // Runs only after movement has finished and the player stopped on a tile.
    private void ResolveTile(Tile tile)
    {
        switch (tile.Type)
        {
            case TileType.Question:
                AskQuestion(QuestionDifficulty.Normal);
                break;

            case TileType.Challenge:
                AskQuestion(QuestionDifficulty.Challenge);
                break;

            default:
                // Phase 11 adds Treasure, Trap, Mystery and Finish.
                StartTurn();
                break;
        }
    }

    private void AskQuestion(QuestionDifficulty difficulty)
    {
        if (questionManager == null)
        {
            StartTurn();
            return;
        }

        state = TurnState.AnsweringQuestion;
        questionManager.AskQuestion(difficulty);
    }

    private void HandleQuestionClosed()
    {
        // Ignore questions that were not started by the turn (test keys).
        if (state != TurnState.AnsweringQuestion) return;
        StartTurn();
    }
}