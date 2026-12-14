using System.Collections;
using System.Collections.Generic;
using System.Text;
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
    private TMP_Text leaderboardText;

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
        leaderboardText = FindText("ResultLeaderboardText");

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

        List<PlayerData> ranking =
            new List<PlayerData>(FindObjectsByType<PlayerData>(FindObjectsSortMode.None));

        ranking.Sort((a, b) =>
        {
            int byScore = b.Score.CompareTo(a.Score);
            if (byScore != 0) return byScore;
            if (a == finisher) return -1;
            if (b == finisher) return 1;
            return string.CompareOrdinal(a.PlayerName, b.PlayerName);
        });

        PlayerData winner = ranking[0];
        bool multiplayer = ranking.Count > 1;

        SetText(winnerText, multiplayer
            ? Colored(winner) + " wins!"
            : "Congratulations, " + winner.PlayerName + "!");
        SetText(scoreText, "Final score: " + winner.Score);
        SetText(correctText, "Correct answers: " + winner.TotalCorrect);
        SetText(wrongText, "Wrong answers: " + winner.TotalWrong);
        SetText(fallsText, "Falls: " + winner.TotalFalls);
        SetText(streakText, "Highest streak: " + winner.HighestStreak);
        SetText(timeText, "Completion time: " + GameManager.FormatTime(gameManager.ElapsedTime));

        if (leaderboardText != null)
        {
            leaderboardText.gameObject.SetActive(multiplayer);

            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < ranking.Count; i++)
            {
                PlayerData p = ranking[i];
                if (i > 0) builder.Append('\n');

                builder.Append(i + 1).Append(". ").Append(Colored(p))
                    .Append("   ").Append(p.Score).Append(" pts   ")
                    .Append(p.TotalCorrect).Append(" correct   ")
                    .Append(p.TotalWrong).Append(" wrong   ")
                    .Append(p.TotalFalls).Append(" falls");
            }

            leaderboardText.text = builder.ToString();
        }

        resultsPanel.SetActive(true);
    }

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

    private static string Colored(PlayerData player)
    {
        return "<color=#" + ColorUtility.ToHtmlStringRGB(player.PlayerColor) + ">" +
            player.PlayerName + "</color>";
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