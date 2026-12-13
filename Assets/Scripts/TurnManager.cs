using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public enum TurnState
    {
        WaitingForRoll,
        Rolling,
        Moving,
        ResolvingTile,
        AnsweringQuestion,
        GameOver
    }

    [Header("References (found automatically if left empty)")]
    [SerializeField] private DiceManager diceManager;
    [SerializeField] private PlayerTileTracker activePlayer;
    [SerializeField] private QuestionManager questionManager;
    [SerializeField] private TileEventManager tileEventManager;
    [SerializeField] private GameManager gameManager;

    [Header("State (read-only at runtime)")]
    [SerializeField] private TurnState state = TurnState.WaitingForRoll;

    public TurnState State => state;
    public bool HasQuestionManager => questionManager != null;

    // Whose turn it is. Phase 14 switches this between players.
    public PlayerTileTracker ActivePlayer => activePlayer;

    public PlayerData ActivePlayerData
    {
        get
        {
            return activePlayer != null ? activePlayer.GetComponent<PlayerData>() : null;
        }
    }

    private void Awake()
    {
        if (questionManager == null)
            questionManager = FindFirstObjectByType<QuestionManager>();
        if (tileEventManager == null)
            tileEventManager = FindFirstObjectByType<TileEventManager>();
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();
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
        if (tileEventManager == null)
            Debug.LogError("TurnManager: there is no TileEventManager in the scene. " +
                "Treasure, Trap and Mystery tiles will do nothing.", this);
        if (gameManager == null)
            Debug.LogError("TurnManager: there is no GameManager in the scene.", this);

        StartTurn();
    }

    private void StartTurn()
    {
        if (state == TurnState.GameOver) return;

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

            case TileType.Treasure:
            case TileType.Trap:
            case TileType.Mystery:
                ResolveSpecialTile(tile);
                break;

            case TileType.Finish:
                FinishGame();
                break;

            default:
                StartTurn();
                break;
        }
    }

    private void ResolveSpecialTile(Tile tile)
    {
        if (tileEventManager == null)
        {
            StartTurn();
            return;
        }

        tileEventManager.Resolve(tile, activePlayer, HandleTileEventFinished);
    }

    private void HandleTileEventFinished(TileEventOutcome outcome)
    {
        switch (outcome)
        {
            case TileEventOutcome.AskQuestion:
                AskQuestion(QuestionDifficulty.Normal);
                break;

            case TileEventOutcome.ReachedFinish:
                FinishGame();
                break;

            default:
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

    private void FinishGame()
    {
        state = TurnState.GameOver;
        diceManager.CanRoll = false;

        PlayerData finisher = ActivePlayerData;
        if (gameManager != null && finisher != null)
            gameManager.FinishGame(finisher);
        else
            Debug.LogError("TurnManager: cannot finish the game. Check the " +
                "GameManager and the player's Player Data.", this);
    }

    private void HandleQuestionClosed()
    {
        // Ignore questions that were not started by the turn (test keys).
        if (state != TurnState.AnsweringQuestion) return;
        StartTurn();
    }
}