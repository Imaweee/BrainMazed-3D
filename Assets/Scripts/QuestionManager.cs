using System.Collections.Generic;
using UnityEngine;

public class QuestionManager : MonoBehaviour
{
    [Header("References (Quiz UI is found automatically if left empty)")]
    [SerializeField] private QuestionDatabase database;
    [SerializeField] private QuizUI quizUI;

    [Header("State (read-only at runtime)")]
    [SerializeField] private bool isAsking;

    private readonly HashSet<QuestionData> usedQuestions = new HashSet<QuestionData>();

    private QuestionData currentQuestion;
    private int correctSlot;
    private bool answered;

    public event System.Action<QuestionData> OnQuestionShown;
    public event System.Action<bool, QuestionData> OnAnswered;   // correct?, question
    public event System.Action OnQuestionClosed;

    public bool IsAsking => isAsking;
    public bool HasDatabase => database != null;
    public bool HasQuizUI => quizUI != null;
    public int QuestionCount => database != null ? database.Questions.Count : 0;

    private void Awake()
    {
        if (quizUI == null)
            quizUI = FindFirstObjectByType<QuizUI>(FindObjectsInactive.Include);
    }

    private void OnEnable()
    {
        if (quizUI == null) return;
        quizUI.AnswerSelected += HandleAnswerSelected;
        quizUI.ContinueClicked += HandleContinue;
    }

    private void OnDisable()
    {
        if (quizUI == null) return;
        quizUI.AnswerSelected -= HandleAnswerSelected;
        quizUI.ContinueClicked -= HandleContinue;
    }

    private void Start()
    {
        if (database == null)
        {
            Debug.LogError("QuestionManager: the Database slot is empty. Drag " +
                "Assets/Questions/QuestionDatabase into it.", this);
            return;
        }

        for (int i = 0; i < database.Questions.Count; i++)
        {
            if (!IsValid(database.Questions[i]))
                Debug.LogWarning("QuestionManager: question #" + (i + 1) +
                    " is incomplete and will be skipped.");
        }

        Debug.Log("QuestionManager: " + database.Questions.Count + " questions loaded.");
    }

    public void AskQuestion(QuestionDifficulty difficulty)
    {
        if (isAsking) return;

        QuestionData question = PickQuestion(difficulty);

        // No challenge questions? Fall back to a normal one.
        if (question == null && difficulty == QuestionDifficulty.Challenge)
            question = PickQuestion(QuestionDifficulty.Normal);

        if (question == null)
        {
            Debug.LogError(database == null
                ? "QuestionManager: the Database slot is empty."
                : "QuestionManager: the database has no valid questions. Select " +
                  "the QuestionDatabase asset, use the component menu > Load Sample " +
                  "Questions, then File > Save Project.");
            OnQuestionClosed?.Invoke();   // never freeze the game
            return;
        }

        if (quizUI == null)
        {
            Debug.LogError("QuestionManager: no QuizUI found. Add the Quiz UI " +
                "component to GameCanvas.");
            OnQuestionClosed?.Invoke();
            return;
        }

        isAsking = true;
        answered = false;
        currentQuestion = question;

        int[] order = ShuffledOrder(question.correctAnswerIndex, out correctSlot);

        string[] shownAnswers = new string[4];
        for (int slot = 0; slot < 4; slot++)
            shownAnswers[slot] = question.answers[order[slot]];

        bool shown = quizUI.Show(
            QuestionCategoryNames.GetName(question.category),
            question.difficulty == QuestionDifficulty.Challenge,
            question.questionText,
            shownAnswers);

        if (!shown)
        {
            isAsking = false;
            OnQuestionClosed?.Invoke();
            return;
        }

        Debug.Log("QuestionManager: showing a " + question.difficulty +
            " question: " + question.questionText);
        OnQuestionShown?.Invoke(question);
    }

    private void HandleAnswerSelected(int chosenSlot)
    {
        if (!isAsking || answered) return;
        answered = true;

        bool correct = chosenSlot == correctSlot;
        string correctText = currentQuestion.answers[currentQuestion.correctAnswerIndex];

        quizUI.ShowResult(correct, chosenSlot, correctSlot, correctText);

        Debug.Log("QuestionManager: answer was " + (correct ? "CORRECT" : "WRONG") + ".");
        OnAnswered?.Invoke(correct, currentQuestion);
    }

    private void HandleContinue()
    {
        if (!isAsking || !answered) return;

        quizUI.Hide();
        isAsking = false;
        OnQuestionClosed?.Invoke();
    }

    // Returns the display order (slot -> index in the question's answers)
    // and tells us which slot now holds the correct answer.
    private static int[] ShuffledOrder(int correctIndex, out int slotOfCorrect)
    {
        int[] order = { 0, 1, 2, 3 };

        for (int i = order.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = order[i];
            order[i] = order[j];
            order[j] = temp;
        }

        slotOfCorrect = 0;
        for (int slot = 0; slot < order.Length; slot++)
        {
            if (order[slot] == correctIndex) slotOfCorrect = slot;
        }

        return order;
    }

    private QuestionData PickQuestion(QuestionDifficulty difficulty)
    {
        if (database == null) return null;

        List<QuestionData> candidates = GetCandidates(difficulty);

        if (candidates.Count == 0)
        {
            // Every question of this difficulty was used: start over.
            usedQuestions.RemoveWhere(q => q.difficulty == difficulty);
            candidates = GetCandidates(difficulty);
        }

        if (candidates.Count == 0) return null;

        QuestionData picked = candidates[Random.Range(0, candidates.Count)];
        usedQuestions.Add(picked);
        return picked;
    }

    private List<QuestionData> GetCandidates(QuestionDifficulty difficulty)
    {
        List<QuestionData> result = new List<QuestionData>();

        foreach (QuestionData q in database.Questions)
        {
            if (!IsValid(q)) continue;
            if (q.difficulty != difficulty) continue;
            if (usedQuestions.Contains(q)) continue;
            result.Add(q);
        }

        return result;
    }

    private static bool IsValid(QuestionData q)
    {
        if (q == null || string.IsNullOrWhiteSpace(q.questionText)) return false;
        if (q.answers == null || q.answers.Length < 4) return false;
        if (q.correctAnswerIndex < 0 || q.correctAnswerIndex > 3) return false;

        for (int i = 0; i < 4; i++)
        {
            if (string.IsNullOrWhiteSpace(q.answers[i])) return false;
        }

        return true;
    }

    // Test helpers: right-click the component header (the dots) while playing.
    [ContextMenu("Debug: Ask Normal Question")]
    private void DebugAskNormal()
    {
        AskQuestion(QuestionDifficulty.Normal);
    }

    [ContextMenu("Debug: Ask Challenge Question")]
    private void DebugAskChallenge()
    {
        AskQuestion(QuestionDifficulty.Challenge);
    }
}