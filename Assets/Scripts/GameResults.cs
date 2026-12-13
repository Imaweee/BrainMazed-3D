using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameResults : MonoBehaviour
{
    [Header("References (found automatically if left empty)")]
    [SerializeField] private GameObject resultsPanel;
    [SerializeField] private GameManager gameManager;

    [Header("Settings")]
    [SerializeField] private float showDelay = 1.5f;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private TMP_Text winnerText;
    private TMP_Text scoreText;
    private TMP_Text correctText;
    private TMP_Text wrongText;
    private TMP_Text fallsText;
    private TMP_Text streakText;
    private TMP_Text timeText;

    private void Awake()
    {
        if (resultsPanel == null)
        {
            Transform panel = transform.Find("ResultsPanel");
            if (panel != null) resultsPanel = panel.gameObject;
        }

        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();

        if (resultsPanel == null)
        {
            Debug.LogError("GameResults: could not find 'ResultsPanel' " +
                "(it must be a direct child of GameCanvas).", this);
            return;
        }

        winnerText = FindText("WinnerText");
        scoreText = FindText("ResultScoreText");
        correctText = FindText("ResultCorrectText");
        wrongText = FindText("ResultWrongText");
        fallsText = FindText("ResultFallsText");
        streakText = FindText("ResultStreakText");
        timeText = FindText("ResultTimeText");

        resultsPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (gameManager != null) gameManager.OnGameFinished += HandleGameFinished;
    }

    private void OnDisable()
    {
        if (gameManager != null) gameManager.OnGameFinished -= HandleGameFinished;
    }

    private void HandleGameFinished(PlayerData finisher)
    {
        StartCoroutine(ShowRoutine(finisher));
    }

    private IEnumerator ShowRoutine(PlayerData finisher)
    {
        yield return new WaitForSeconds(showDelay);

        if (resultsPanel == null) yield break;

        MessageDisplay message = FindFirstObjectByType<MessageDisplay>();
        if (message != null) message.Clear();

        bool singlePlayer = GameSettings.PlayerCount <= 1;

        SetText(winnerText, singlePlayer
            ? "Congratulations, " + finisher.PlayerName + "!"
            : finisher.PlayerName + " wins!");
        SetText(scoreText, "Final score: " + finisher.Score);
        SetText(correctText, "Correct answers: " + finisher.TotalCorrect);
        SetText(wrongText, "Wrong answers: " + finisher.TotalWrong);
        SetText(fallsText, "Falls: " + finisher.TotalFalls);
        SetText(streakText, "Highest streak: " + finisher.HighestStreak);
        SetText(timeText, "Completion time: " + GameManager.FormatTime(gameManager.ElapsedTime));

        resultsPanel.SetActive(true);
    }

    // ---- Button events (connected in the Inspector) ----

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private static void SetText(TMP_Text text, string value)
    {
        if (text != null) text.text = value;
    }

    private TMP_Text FindText(string objectName)
    {
        foreach (TMP_Text text in resultsPanel.GetComponentsInChildren<TMP_Text>(true))
        {
            if (text.name == objectName) return text;
        }

        Debug.LogWarning("GameResults: could not find the text '" + objectName + "'.", this);
        return null;
    }
}