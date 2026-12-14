using System.Collections.Generic;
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
    [SerializeField] private QuestionManager questionManager;
    [SerializeField] private TileEventManager tileEventManager;
    [SerializeField] private GameManager gameManager;

    [Header("State (read-only at runtime)")]
    [SerializeField] private TurnState state = TurnState.WaitingForRoll;
    [SerializeField] private int activeIndex;
    [SerializeField] private int turnNumber;

    private readonly List<PlayerTileTracker> players = new List<PlayerTileTracker>();
    private PlayerTileTracker activePlayer;

    public event System.Action<PlayerTileTracker> OnActivePlayerChanged;

    public TurnState State => state;
    public bool HasQuestionManager => questionManager != null;
    public PlayerTileTracker ActivePlayer => activePlayer;
    public IReadOnlyList<PlayerTileTracker> Players => players;
    public int TurnNumber => turnNumber;

    public int Round
    {
        get
        {
            if (players.Count == 0) return 1;
            return (Mathf.Max(turnNumber, 1) - 1) / players.Count + 1;
        }
    }

    public PlayerData ActivePlayerData
    {
        get
        {
            return activePlayer != null ? activePlayer.GetComponent<PlayerData>() : null;
        }
    }

    private void Awake()
    {
        if (diceManager == null) diceManager = FindFirstObjectByType<DiceManager>();
        if (questionManager == null) questionManager = FindFirstObjectByType<QuestionManager>();
        if (tileEventManager == null) tileEventManager = FindFirstObjectByType<TileEventManager>();
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();

        MultiplayerManager multiplayer = FindFirstObjectByType<MultiplayerManager>();
        if (multiplayer != null) players.AddRange(multiplayer.Players);

        if (players.Count == 0)
        {
            PlayerTileTracker[] found =
                FindObjectsByType<PlayerTileTracker>(FindObjectsSortMode.None);
            System.Array.Sort(found, (a, b) => string.CompareOrdinal(a.name, b.name));
            players.AddRange(found);
        }

        if (players.Count > 0) activePlayer = players[0];
    }

    private void OnEnable()
    {
        if (diceManager != null)
        {
            diceManager.OnRollStarted += HandleRollStarted;
            diceManager.OnDiceRolled += HandleDiceRolled;
        }

        foreach (PlayerTileTracker player in players)
            player.OnMovementFinished += HandleMovementFinished;

        if (questionManager != null)
            questionManager.OnQuestionClosed += HandleQuestionClosed;
    }

    private void OnDisable()
    {
        if (diceManager != null)
        {
            diceManager.OnRollStarted -= HandleRollStarted;
            diceManager.OnDiceRolled -= HandleDiceRolled;
        }

        foreach (PlayerTileTracker player in players)
        {
            if (player != null) player.OnMovementFinished -= HandleMovementFinished;
        }

        if (questionManager != null)
            questionManager.OnQuestionClosed -= HandleQuestionClosed;
    }

    private void Start()
    {
        if (diceManager == null)
            Debug.LogError("TurnManager: there is no DiceManager in the scene.", this);
        if (questionManager == null)
            Debug.LogError("TurnManager: there is no QuestionManager in the scene.", this);
        if (tileEventManager == null)
            Debug.LogError("TurnManager: there is no TileEventManager in the scene.", this);
        if (gameManager == null)
            Debug.LogError("TurnManager: there is no GameManager in the scene.", this);

        if (players.Count == 0)
        {
            Debug.LogError("TurnManager: there are no players. Check the " +
                "MultiplayerManager and the Console.", this);
            return;
        }

        BeginTurn();
    }

    private void BeginTurn()
    {
        if (state == TurnState.GameOver) return;

        turnNumber++;
        state = TurnState.WaitingForRoll;
        diceManager.CanRoll = true;

        Debug.Log("TurnManager: round " + Round + ", " + activePlayer.name + "'s turn.");
        OnActivePlayerChanged?.Invoke(activePlayer);
    }

    private void EndTurn()
    {
        if (state == TurnState.GameOver || players.Count == 0) return;

        activeIndex = (activeIndex + 1) % players.Count;
        activePlayer = players[activeIndex];
        BeginTurn();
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
        Debug.Log("TurnManager: " + activePlayer.name + " stopped on " + finalTile.name +
            " (" + finalTile.Type + ").");
        ResolveTile(finalTile);
    }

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
                EndTurn();
                break;
        }
    }

    private void ResolveSpecialTile(Tile tile)
    {
        if (tileEventManager == null)
        {
            EndTurn();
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
                EndTurn();
                break;
        }
    }

    private void AskQuestion(QuestionDifficulty difficulty)
    {
        if (questionManager == null)
        {
            EndTurn();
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
        if (state != TurnState.AnsweringQuestion) return;
        EndTurn();
    }
}