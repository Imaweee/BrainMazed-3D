using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum TileEventOutcome
{
    Continue,
    AskQuestion,
    ReachedFinish
}

public class TileEventManager : MonoBehaviour
{
    [Header("References (found automatically if left empty)")]
    [SerializeField] private TileManager tileManager;
    [SerializeField] private MessageDisplay messageDisplay;

    [Header("Treasure")]
    [SerializeField] private int treasurePoints = 3;

    [Header("Trap")]
    [SerializeField] private int trapPenaltyPoints = 1;
    [SerializeField] private int trapPushBackTiles = 2;

    [Header("Mystery")]
    [SerializeField] private int mysteryBonusPoints = 2;
    [SerializeField] private int mysteryPenaltyPoints = 1;
    [SerializeField] private int mysteryMoveTiles = 2;

    [Header("Timing")]
    [SerializeField] private float messageSeconds = 1.8f;

    [Header("State (read-only at runtime)")]
    [SerializeField] private bool isResolving;

       public bool IsResolving => isResolving;

    public event System.Action<TileType, Tile> OnTileEventStarted;

    private void Awake()
    {
        if (tileManager == null) tileManager = FindFirstObjectByType<TileManager>();
        if (messageDisplay == null) messageDisplay = FindFirstObjectByType<MessageDisplay>();
    }

    // Called by the TurnManager after the player stops on a tile.
    public void Resolve(Tile tile, PlayerTileTracker player,
        System.Action<TileEventOutcome> onFinished)
    {
        StartEvent(tile.Type, tile, player, -1, onFinished);
    }

    private void StartEvent(TileType type, Tile tile, PlayerTileTracker player,
        int choice, System.Action<TileEventOutcome> onFinished)
    {
        if (isResolving)
        {
            Debug.LogWarning("TileEventManager: an event is already running.");
            onFinished?.Invoke(TileEventOutcome.Continue);
            return;
        }

        StartCoroutine(EventRoutine(type, tile, player, choice, onFinished));
    }

    private IEnumerator EventRoutine(TileType type, Tile tile, PlayerTileTracker player,
        int choice, System.Action<TileEventOutcome> onFinished)
    {
        isResolving = true;

        PlayerData data = player != null ? player.GetComponent<PlayerData>() : null;
        PlayerMovement movement = player != null ? player.GetComponent<PlayerMovement>() : null;

        TileEventOutcome outcome = TileEventOutcome.Continue;

        if (data == null || movement == null || tileManager == null)
        {
            Debug.LogError("TileEventManager: it needs a Player Data and a Player " +
                "Movement on the player, and a TileManager in the scene.", this);
        }
        else
        {
            int moveSteps = 0;
            string message = "";

            switch (type)
            {
                case TileType.Treasure:
                    data.AddPoints(treasurePoints);
                    message = "TREASURE!\n+" + Points(treasurePoints);
                    break;

                case TileType.Trap:
                    if (choice < 0) choice = Random.Range(0, 2);

                    if (choice == 0)
                    {
                        data.AddPoints(-trapPenaltyPoints);
                        message = "TRAP!\n-" + Points(trapPenaltyPoints);
                    }
                    else
                    {
                        moveSteps = -trapPushBackTiles;
                        message = "TRAP!\nPushed back " + trapPushBackTiles + " tiles";
                    }
                    break;

                case TileType.Mystery:
                    if (choice < 0) choice = Random.Range(0, 5);

                    switch (choice)
                    {
                        case 0:
                            data.AddPoints(mysteryBonusPoints);
                            message = "MYSTERY!\nLucky find: +" + Points(mysteryBonusPoints);
                            break;
                        case 1:
                            data.AddPoints(-mysteryPenaltyPoints);
                            message = "MYSTERY!\nBad luck: -" + Points(mysteryPenaltyPoints);
                            break;
                        case 2:
                            moveSteps = mysteryMoveTiles;
                            message = "MYSTERY!\nSpeed boost: forward " + mysteryMoveTiles + " tiles";
                            break;
                        case 3:
                            moveSteps = -mysteryMoveTiles;
                            message = "MYSTERY!\nSetback: back " + mysteryMoveTiles + " tiles";
                            break;
                        default:
                            outcome = TileEventOutcome.AskQuestion;
                            message = "MYSTERY!\nSurprise quiz!";
                            break;
                    }
                    break;
            }
                        Debug.Log("TileEventManager: " + type + " event. " + message.Replace("\n", " "));
            OnTileEventStarted?.Invoke(type, tile);


            if (messageDisplay != null) messageDisplay.Show(message, 0f);
            yield return new WaitForSeconds(messageSeconds);

            if (moveSteps != 0)
            {
                Tile target = MovePlayer(movement, tile, moveSteps);
                if (target.Type == TileType.Finish) outcome = TileEventOutcome.ReachedFinish;
            }

            if (messageDisplay != null) messageDisplay.Clear();
        }

        isResolving = false;
        onFinished?.Invoke(outcome);
    }

    // Moves the player along the tile order (Tile_01 ... Tile_19).
    private Tile MovePlayer(PlayerMovement movement, Tile from, int steps)
    {
        IReadOnlyList<Tile> tiles = tileManager.Tiles;
        int number = tileManager.GetTileNumber(from);

        if (number <= 0)
        {
            Debug.LogWarning("TileEventManager: " + from.name +
                " is not in the TileManager list. Run Collect Tiles.");
            return from;
        }

        int targetIndex = Mathf.Clamp(number - 1 + steps, 0, tiles.Count - 1);
        Tile target = tiles[targetIndex];

        PlayerTileTracker tracker = movement.GetComponent<PlayerTileTracker>();
        Vector3 point = tracker != null ? tracker.GetStandPosition(target) : target.StandPoint;
        movement.TeleportTo(point + Vector3.up * 0.05f);
        return target;
    }

    private static string Points(int amount)
    {
        return amount + (amount == 1 ? " point" : " points");
    }

    // ---- Test helpers: use the dots menu on this component while playing ----

    [ContextMenu("Debug: Treasure")]
    private void DebugTreasure() { RunDebug(TileType.Treasure, -1); }

    [ContextMenu("Debug: Trap - lose points")]
    private void DebugTrapPoints() { RunDebug(TileType.Trap, 0); }

    [ContextMenu("Debug: Trap - pushed back")]
    private void DebugTrapBack() { RunDebug(TileType.Trap, 1); }

    [ContextMenu("Debug: Mystery - bonus points")]
    private void DebugMysteryBonus() { RunDebug(TileType.Mystery, 0); }

    [ContextMenu("Debug: Mystery - lose points")]
    private void DebugMysteryPenalty() { RunDebug(TileType.Mystery, 1); }

    [ContextMenu("Debug: Mystery - move forward")]
    private void DebugMysteryForward() { RunDebug(TileType.Mystery, 2); }

    [ContextMenu("Debug: Mystery - move back")]
    private void DebugMysteryBack() { RunDebug(TileType.Mystery, 3); }

    [ContextMenu("Debug: Mystery - surprise quiz")]
    private void DebugMysteryQuiz() { RunDebug(TileType.Mystery, 4); }

    private void RunDebug(TileType type, int choice)
    {
        TurnManager turnManager = FindFirstObjectByType<TurnManager>();
        PlayerTileTracker player = turnManager != null ? turnManager.ActivePlayer : null;

        if (player == null || player.CurrentTile == null)
        {
            Debug.LogError("TileEventManager [debug]: the player is not on a tile.");
            return;
        }

        StartEvent(type, player.CurrentTile, player, choice, outcome =>
        {
            Debug.Log("TileEventManager [debug]: outcome = " + outcome);

            if (outcome == TileEventOutcome.AskQuestion)
            {
                QuestionManager questions = FindFirstObjectByType<QuestionManager>();
                if (questions != null) questions.AskQuestion(QuestionDifficulty.Normal);
            }
            else if (outcome == TileEventOutcome.ReachedFinish)
            {
                GameManager game = FindFirstObjectByType<GameManager>();
                PlayerData data = player.GetComponent<PlayerData>();
                if (game != null && data != null) game.FinishGame(data);
            }
        });
    }
}