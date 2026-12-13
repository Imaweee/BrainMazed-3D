using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public const int FirstCorrectPoints = 1;
    public const int StreakCorrectPoints = 2;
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

    // Correct answer: +1 if the streak is 0, otherwise +2. Returns the points.
    public int RegisterCorrectAnswer()
    {
        int points = currentStreak == 0 ? FirstCorrectPoints : StreakCorrectPoints;

        score += points;
        currentStreak++;
        highestStreak = Mathf.Max(highestStreak, currentStreak);
        totalCorrect++;

        NotifyChanged();
        return points;
    }

    // Wrong answer: 0 points, the streak resets.
    public void RegisterWrongAnswer()
    {
        currentStreak = 0;
        totalWrong++;
        NotifyChanged();
    }

    // Falling: -1 point, the streak resets, and the fall is counted.
    public void ApplyFallPenalty()
    {
        score -= FallPenalty;
        currentStreak = 0;
        totalFalls++;
        NotifyChanged();
    }

    // Bonus or penalty from tiles. Positive adds points, negative removes them.
    // The streak is not changed.
    public void AddPoints(int points)
    {
        score += points;
        NotifyChanged();
    }

    // Test helpers: use the dots menu on this component while playing.
    [ContextMenu("Debug: Set Streak To 3")]
    private void DebugSetStreak()
    {
        currentStreak = 3;
        highestStreak = Mathf.Max(highestStreak, currentStreak);
        NotifyChanged();
    }

    [ContextMenu("Debug: Reset Stats")]
    private void DebugResetStats()
    {
        score = 0;
        currentStreak = 0;
        highestStreak = 0;
        totalCorrect = 0;
        totalWrong = 0;
        totalFalls = 0;
        NotifyChanged();
    }

    private void NotifyChanged()
    {
        OnStatsChanged?.Invoke();
    }
}