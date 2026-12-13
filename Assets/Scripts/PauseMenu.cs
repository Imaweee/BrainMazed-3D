using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("References (found automatically if left empty)")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private SettingsPanel settingsPanel;

    [Header("Scenes")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private GameManager gameManager;
    private QuestionManager questionManager;
    private DiceManager diceManager;
    private bool isPaused;

    public bool IsPaused => isPaused;

    private void Awake()
    {
        if (pausePanel == null)
        {
            Transform panel = transform.Find("PausePanel");
            if (panel != null) pausePanel = panel.gameObject;
        }

        if (settingsPanel == null)
            settingsPanel = GetComponentInChildren<SettingsPanel>(true);

        gameManager = FindFirstObjectByType<GameManager>();
        questionManager = FindFirstObjectByType<QuestionManager>();
        diceManager = FindFirstObjectByType<DiceManager>();

        if (pausePanel == null)
            Debug.LogError("PauseMenu: could not find 'PausePanel' " +
                "(it must be a direct child of GameCanvas).", this);
        else
            pausePanel.SetActive(false);

        if (settingsPanel != null) settingsPanel.Hide();

        // A scene always starts running, also after Restart or Main Menu.
        ResumeTime();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame) return;

        // Esc closes the settings window first.
        if (settingsPanel != null && settingsPanel.IsOpen)
        {
            settingsPanel.Hide();
            return;
        }

        if (isPaused)
        {
            Resume();
            return;
        }

        bool blocked = (gameManager != null && gameManager.IsFinished) ||
                       (questionManager != null && questionManager.IsAsking);

        if (!blocked) Pause();
    }

    // ---- Button events (connected in the Inspector) ----

    public void Pause()
    {
        if (isPaused || pausePanel == null) return;

        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        AudioListener.pause = true;

        // Stop the Space key from rolling the dice while paused.
        if (diceManager != null) diceManager.enabled = false;
    }

    public void Resume()
    {
        if (!isPaused) return;

        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        ResumeTime();

        if (diceManager != null) diceManager.enabled = true;
    }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.Show();
    }

    public void Restart()
    {
        ResumeTime();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        ResumeTime();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private static void ResumeTime()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}