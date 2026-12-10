using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public const int FallPenalty = 1;

    [Header("Identity")]
    [SerializeField] private string playerName = "Player 1";

    [Header("Statistics (read-only at runtime)")]
    [SerializeField] private int score;
    [SerializeField] private int currentStreak;
    [SerializeField] private int highestStreak;
    [SerializeField] private int totalCorrect;
    [SerializeField] private int totalWrong;
    [SerializeField] private int totalFalls;

    public event System.Action OnStatsChanged;

    public string PlayerName => playerName;
    public int Score => score;
    public int CurrentStreak => currentStreak;
    public int HighestStreak => highestStreak;
    public int TotalCorrect => totalCorrect;
    public int TotalWrong => totalWrong;
    public int TotalFalls => totalFalls;

    // Falling: -1 point, the streak resets, and the fall is counted.
    public void ApplyFallPenalty()
    {
        score -= FallPenalty;
        currentStreak = 0;
        totalFalls++;
        NotifyChanged();
    }

    // Test helper so we can check that a fall resets the streak.
    [ContextMenu("Debug: Set Streak To 3")]
    private void DebugSetStreak()
    {
        currentStreak = 3;
        highestStreak = Mathf.Max(highestStreak, currentStreak);
        NotifyChanged();
    }

    private void NotifyChanged()
    {
        OnStatsChanged?.Invoke();
    }
}