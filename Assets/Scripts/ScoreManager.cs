using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("References (found automatically if left empty)")]
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private QuestionManager questionManager;
    [SerializeField] private QuizUI quizUI;

    [Header("Testing")]
    [Tooltip("Prints the correct answer in the Console when a question appears. " +
             "Untick before you release the game.")]
    [SerializeField] private bool logCorrectAnswerHint = true;

    [Header("Last answer (read-only at runtime)")]
    [SerializeField] private int lastPointsEarned;

    public int LastPointsEarned => lastPointsEarned;

    // player, answered correctly?, points earned
    public event System.Action<PlayerData, bool, int> OnAnswerScored;

    private void Awake()
    {
        if (turnManager == null)
            turnManager = FindFirstObjectByType<TurnManager>();
        if (questionManager == null)
            questionManager = FindFirstObjectByType<QuestionManager>();
        if (quizUI == null)
            quizUI = FindFirstObjectByType<QuizUI>(FindObjectsInactive.Include);
    }

    private void OnEnable()
    {
        if (questionManager == null) return;
        questionManager.OnAnswered += HandleAnswered;
        questionManager.OnQuestionShown += HandleQuestionShown;
    }

    private void OnDisable()
    {
        if (questionManager == null) return;
        questionManager.OnAnswered -= HandleAnswered;
        questionManager.OnQuestionShown -= HandleQuestionShown;
    }

    private void Start()
    {
        if (questionManager == null)
            Debug.LogError("ScoreManager: there is no QuestionManager in the scene.", this);
        if (turnManager == null)
            Debug.LogError("ScoreManager: there is no TurnManager in the scene.", this);
    }

    private void HandleQuestionShown(QuestionData question)
    {
        if (!logCorrectAnswerHint) return;

        Debug.Log("ScoreManager [test hint]: the correct answer is '" +
            question.answers[question.correctAnswerIndex] + "'.");
    }

    private void HandleAnswered(bool correct, QuestionData question)
    {
        PlayerData player = turnManager != null ? turnManager.ActivePlayerData : null;

        if (player == null)
        {
            Debug.LogError("ScoreManager: the active player has no Player Data " +
                "component, so the answer cannot be scored.", this);
            return;
        }

        int points = 0;

        if (correct) points = player.RegisterCorrectAnswer();
        else player.RegisterWrongAnswer();

        lastPointsEarned = points;

        Debug.Log("ScoreManager: " + player.PlayerName + " answered " +
            (correct ? "correctly" : "wrongly") + " and earned " + points +
            " point(s). Score " + player.Score + ", streak " + player.CurrentStreak + ".");

        if (quizUI != null) quizUI.ShowPoints(points, player.CurrentStreak);

        OnAnswerScored?.Invoke(player, correct, points);
    }
}