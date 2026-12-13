using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels (found by name if left empty)")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject playerCountPanel;
    [SerializeField] private GameObject instructionsPanel;
    [SerializeField] private SettingsPanel settingsPanel;

    [Header("Scenes")]
    [SerializeField] private string gameSceneName = "Game";

    private void Awake()
    {
        if (mainPanel == null) mainPanel = FindChild("MainPanel");
        if (playerCountPanel == null) playerCountPanel = FindChild("PlayerCountPanel");
        if (instructionsPanel == null) instructionsPanel = FindChild("InstructionsPanel");
        if (settingsPanel == null) settingsPanel = GetComponentInChildren<SettingsPanel>(true);

        if (mainPanel == null)
            Debug.LogError("MainMenuUI: could not find 'MainPanel' " +
                "(it must be a direct child of MenuCanvas).", this);
    }

    private void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        ShowMain();
    }

    // ---- Button events (connected in the Inspector) ----

    public void OnSinglePlayerClicked()
    {
        GameSettings.PlayerCount = 1;
        LoadGame();
    }

    public void OnMultiplayerClicked()
    {
        SetActive(mainPanel, false);
        SetActive(playerCountPanel, true);
    }

    public void OnStartMultiplayer(int playerCount)
    {
        GameSettings.PlayerCount = Mathf.Clamp(playerCount, 2, 4);
        LoadGame();
    }

    public void OnInstructionsClicked()
    {
        SetActive(mainPanel, false);
        SetActive(instructionsPanel, true);
    }

    public void OnSettingsClicked()
    {
        if (settingsPanel != null) settingsPanel.Show();
    }

    public void OnBackClicked()
    {
        ShowMain();
    }

    public void OnExitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---- Helpers ----

    private void ShowMain()
    {
        SetActive(mainPanel, true);
        SetActive(playerCountPanel, false);
        SetActive(instructionsPanel, false);
        if (settingsPanel != null) settingsPanel.Hide();
    }

    private void LoadGame()
    {
        Debug.Log("MainMenuUI: starting a game with " + GameSettings.PlayerCount +
            " player(s).");
        SceneManager.LoadScene(gameSceneName);
    }

    private GameObject FindChild(string childName)
    {
        Transform child = transform.Find(childName);
        return child != null ? child.gameObject : null;
    }

    private static void SetActive(GameObject target, bool active)
    {
        if (target != null) target.SetActive(active);
    }
}