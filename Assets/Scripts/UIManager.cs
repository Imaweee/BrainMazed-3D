using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("References (found automatically if left empty)")]
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private DiceManager diceManager;
    [SerializeField] private GameManager gameManager;

    private TMP_Text playerNameText;
    private TMP_Text scoreText;
    private TMP_Text streakText;
    private TMP_Text diceText;
    private TMP_Text movesText;
    private TMP_Text timerText;
    private TMP_Text turnText;
    private TMP_Text hintText;

    private void Awake()
    {
        if (turnManager == null) turnManager = FindFirstObjectByType<TurnManager>();
        if (diceManager == null) diceManager = FindFirstObjectByType<DiceManager>();
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();

        playerNameText = FindText("PlayerNameText");
        scoreText = FindText("ScoreText");
        streakText = FindText("StreakText");
        diceText = FindText("DiceText");
        movesText = FindText("MovesText");
        timerText = FindText("TimerText");
        turnText = FindText("TurnText");
        hintText = FindText("HintText");

        ReportMissingTexts();
    }

    private void Update()
    {
        if (turnManager == null) return;

        PlayerData data = turnManager.ActivePlayerData;
        PlayerTileTracker tracker = turnManager.ActivePlayer;
        TurnManager.TurnState state = turnManager.State;

        string playerName = data != null ? data.PlayerName : "-";

        SetText(playerNameText, playerName);
        SetText(scoreText, "Score: " + (data != null ? data.Score : 0));
        SetText(streakText, "Streak: " + (data != null ? data.CurrentStreak : 0));
        SetText(turnText, "Turn: " + playerName);
        SetText(hintText, GetHint(state));
        SetText(diceText, GetDiceText());
        SetText(movesText, GetMovesText(tracker, state));
        SetText(timerText, "Time: " + (gameManager != null
            ? GameManager.FormatTime(gameManager.ElapsedTime)
            : "00:00"));
    }

    private string GetDiceText()
    {
        if (diceManager == null) return "Dice: -";
        if (diceManager.IsRolling) return "Dice: ...";
        return diceManager.LastResult > 0 ? "Dice: " + diceManager.LastResult : "Dice: -";
    }

    private static string GetMovesText(PlayerTileTracker tracker, TurnManager.TurnState state)
    {
        if (tracker == null) return "Moves left: -";

        bool beforeMoving = state == TurnManager.TurnState.WaitingForRoll ||
                            state == TurnManager.TurnState.Rolling;

        if (beforeMoving || tracker.MovementAllowance == 0) return "Moves left: -";

        return "Moves left: " + tracker.RemainingMoves + " / " + tracker.MovementAllowance;
    }

    private static string GetHint(TurnManager.TurnState state)
    {
        switch (state)
        {
            case TurnManager.TurnState.WaitingForRoll: return "Press SPACE to roll the dice";
            case TurnManager.TurnState.Rolling: return "Rolling the dice...";
            case TurnManager.TurnState.Moving: return "Move with WASD or the arrow keys";
            case TurnManager.TurnState.ResolvingTile: return "Tile event...";
            case TurnManager.TurnState.AnsweringQuestion: return "Answer the question!";
            case TurnManager.TurnState.GameOver: return "Game over";
            default: return "";
        }
    }

    private static void SetText(TMP_Text text, string value)
    {
        if (text != null && text.text != value) text.text = value;
    }

    private TMP_Text FindText(string objectName)
    {
        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>(true))
        {
            if (text.name == objectName) return text;
        }

        return null;
    }

    private void ReportMissingTexts()
    {
        List<string> missing = new List<string>();

        if (playerNameText == null) missing.Add("PlayerNameText");
        if (scoreText == null) missing.Add("ScoreText");
        if (streakText == null) missing.Add("StreakText");
        if (diceText == null) missing.Add("DiceText");
        if (movesText == null) missing.Add("MovesText");
        if (timerText == null) missing.Add("TimerText");
        if (turnText == null) missing.Add("TurnText");
        if (hintText == null) missing.Add("HintText");

        if (missing.Count > 0)
            Debug.LogWarning("UIManager: could not find these HUD texts: " +
                string.Join(", ", missing) + ". Their names must match exactly " +
                "and they must be inside GameCanvas.", this);
    }
}