using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class QuizUI : MonoBehaviour
{
    [Header("Panel (found automatically by name if left empty)")]
    [SerializeField] private GameObject panelRoot;

    [Header("Texts")]
    [SerializeField] private TMP_Text categoryText;
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private TMP_Text pointsText;

    [Header("Buttons")]
    [SerializeField] private Button[] answerButtons = new Button[4];
    [SerializeField] private Button continueButton;

    [Header("Colors")]
    [SerializeField] private Color normalColor = new Color32(59, 75, 122, 255);
    [SerializeField] private Color correctColor = new Color32(46, 160, 67, 255);
    [SerializeField] private Color wrongColor = new Color32(200, 55, 55, 255);
    [SerializeField] private Color normalTitleColor = new Color32(255, 210, 63, 255);
    [SerializeField] private Color challengeTitleColor = new Color32(255, 122, 0, 255);

    public event System.Action<int> AnswerSelected;   // slot 0-3
    public event System.Action ContinueClicked;

    private TMP_Text[] answerLabels;
    private bool answersLocked;
    private bool isReady;

    public bool IsReady => isReady;
    public GameObject PanelRoot => panelRoot;

    private void Awake()
    {
        AutoFindMissingReferences();

        string problem = FindProblem();
        if (problem != null)
        {
            Debug.LogError("QuizUI: " + problem, this);
            return;
        }

        if (pointsText == null)
            Debug.LogWarning("QuizUI: no PointsText found (QuizPanel > QuestionBox > " +
                "PointsText). Points will not be shown in the quiz panel.", this);

        answerLabels = new TMP_Text[4];
        for (int i = 0; i < 4; i++)
        {
            answerLabels[i] = answerButtons[i].GetComponentInChildren<TMP_Text>(true);
            if (answerLabels[i] == null)
            {
                Debug.LogError("QuizUI: " + answerButtons[i].name +
                    " has no TextMeshPro text inside it.", this);
                return;
            }

            int slot = i;
            answerButtons[i].onClick.AddListener(() => OnAnswerButtonClicked(slot));
        }

        continueButton.onClick.AddListener(OnContinueButtonClicked);
        panelRoot.SetActive(false);
        isReady = true;
    }

    public bool Show(string categoryName, bool isChallenge, string question,
        string[] answers)
    {
        if (!isReady)
        {
            Debug.LogError("QuizUI: cannot show the question because the setup is " +
                "incomplete. Read the first red 'QuizUI:' message in the Console.", this);
            return false;
        }

        panelRoot.SetActive(true);
        answersLocked = false;

        categoryText.text = isChallenge ? categoryName + "  -  CHALLENGE" : categoryName;
        categoryText.color = isChallenge ? challengeTitleColor : normalTitleColor;
        questionText.text = question;
        feedbackText.text = "";
        continueButton.gameObject.SetActive(false);

        if (pointsText != null) pointsText.gameObject.SetActive(false);

        for (int i = 0; i < 4; i++)
        {
            answerLabels[i].text = answers[i];
            answerButtons[i].image.color = normalColor;
        }

        ClearSelection();
        return true;
    }

    public void ShowResult(bool correct, int chosenSlot, int correctSlot,
        string correctAnswerText)
    {
        if (!isReady) return;

        answersLocked = true;

        answerButtons[correctSlot].image.color = correctColor;
        if (!correct) answerButtons[chosenSlot].image.color = wrongColor;

        feedbackText.text = correct
            ? "Correct!"
            : "Wrong! The correct answer is: " + correctAnswerText;
        feedbackText.color = correct ? correctColor : wrongColor;

        continueButton.gameObject.SetActive(true);
    }

    // Called by the ScoreManager right after the answer is scored.
    public void ShowPoints(int points, int streak)
    {
        if (!isReady || pointsText == null) return;

        pointsText.text = "+" + points + (points == 1 ? " point" : " points") +
            "\nStreak: " + streak;
        pointsText.color = points > 0 ? correctColor : wrongColor;
        pointsText.gameObject.SetActive(true);
    }

    public void Hide()
    {
        if (!isReady) return;

        panelRoot.SetActive(false);
        ClearSelection();
    }

    private void OnAnswerButtonClicked(int slot)
    {
        if (answersLocked) return;
        answersLocked = true;
        AnswerSelected?.Invoke(slot);
    }

    private void OnContinueButtonClicked()
    {
        ContinueClicked?.Invoke();
    }

    private void ClearSelection()
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    // Looks for the objects by the names we gave them in the tutorial.
    private void AutoFindMissingReferences()
    {
        if (panelRoot == null)
        {
            Transform panel = transform.Find("QuizPanel");
            if (panel != null) panelRoot = panel.gameObject;
        }

        if (panelRoot == null) return;

        Transform box = panelRoot.transform.Find("QuestionBox");
        if (box == null) return;

        if (categoryText == null) categoryText = FindText(box, "CategoryText");
        if (questionText == null) questionText = FindText(box, "QuestionText");
        if (feedbackText == null) feedbackText = FindText(box, "FeedbackText");
        if (pointsText == null) pointsText = FindText(box, "PointsText");
        if (continueButton == null) continueButton = FindButton(box, "ContinueButton");

        if (answerButtons == null || answerButtons.Length != 4)
            answerButtons = new Button[4];

        string[] names =
        {
            "AnswerButton_A", "AnswerButton_B", "AnswerButton_C", "AnswerButton_D"
        };

        for (int i = 0; i < 4; i++)
        {
            if (answerButtons[i] == null)
                answerButtons[i] = FindButton(box, "AnswersGroup/" + names[i]);
        }
    }

    private string FindProblem()
    {
        if (panelRoot == null)
            return "could not find the QuizPanel object. It must be a child of the " +
                "object that has the Quiz UI component (GameCanvas) and be named " +
                "exactly 'QuizPanel'.";
        if (categoryText == null)
            return "Category Text is missing (QuizPanel > QuestionBox > CategoryText).";
        if (questionText == null)
            return "Question Text is missing (QuizPanel > QuestionBox > QuestionText).";
        if (feedbackText == null)
            return "Feedback Text is missing (QuizPanel > QuestionBox > FeedbackText).";
        if (continueButton == null)
            return "Continue Button is missing (QuizPanel > QuestionBox > ContinueButton).";

        for (int i = 0; i < 4; i++)
        {
            if (answerButtons[i] == null)
                return "Answer Button " + ((char)('A' + i)).ToString() +
                    " is missing (QuestionBox > AnswersGroup > AnswerButton_" +
                    ((char)('A' + i)).ToString() + ").";
        }

        return null;
    }

    private static TMP_Text FindText(Transform parent, string path)
    {
        Transform t = parent.Find(path);
        return t != null ? t.GetComponent<TMP_Text>() : null;
    }

    private static Button FindButton(Transform parent, string path)
    {
        Transform t = parent.Find(path);
        return t != null ? t.GetComponent<Button>() : null;
    }
}