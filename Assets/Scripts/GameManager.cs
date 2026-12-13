using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Playing,
        Finished
    }

    [Header("References (found automatically if left empty)")]
    [SerializeField] private MessageDisplay messageDisplay;

    [Header("State (read-only at runtime)")]
    [SerializeField] private GameState state = GameState.Playing;
    [SerializeField] private float elapsedTime;

    public event System.Action<PlayerData> OnGameFinished;

    public GameState State => state;
    public bool IsFinished => state == GameState.Finished;
    public float ElapsedTime => elapsedTime;
    public PlayerData FinishingPlayer { get; private set; }

    private void Awake()
    {
        if (messageDisplay == null)
            messageDisplay = FindFirstObjectByType<MessageDisplay>();
    }

    private void Update()
    {
        if (state == GameState.Playing) elapsedTime += Time.deltaTime;
    }

    public void FinishGame(PlayerData player)
    {
        if (state == GameState.Finished) return;

        state = GameState.Finished;
        FinishingPlayer = player;

        string summary = player.PlayerName + "   Score: " + player.Score +
            "   Time: " + FormatTime(elapsedTime);

        Debug.Log("GameManager: the game is finished. " + summary);

        if (messageDisplay != null)
            messageDisplay.Show("FINISH!\n" + summary, 0f);

        OnGameFinished?.Invoke(player);
    }

    public static string FormatTime(float seconds)
    {
        int total = Mathf.FloorToInt(seconds);
        int minutes = total / 60;
        int secs = total % 60;
        return minutes.ToString("00") + ":" + secs.ToString("00");
    }
}