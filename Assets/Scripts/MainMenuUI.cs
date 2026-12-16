using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels (found by name if left empty)")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject playModePanel;
    [SerializeField] private GameObject playerCountPanel;
    [SerializeField] private GameObject instructionsPanel;
    [SerializeField] private SettingsPanel settingsPanel;

    [Header("Scenes")]
    [SerializeField] private string gameSceneName = "Game";

    [Header("Button layout")]
    [SerializeField] private Vector2 buttonSize = new Vector2(600f, 90f);
    [SerializeField] private float buttonSpacing = 120f;
    [SerializeField] private float groupCenterY = -80f;

    private void Awake()
    {
        if (mainPanel == null) mainPanel = FindChild("MainPanel");
        if (playModePanel == null) playModePanel = FindChild("PlayModePanel");
        if (playerCountPanel == null) playerCountPanel = FindChild("PlayerCountPanel");
        if (instructionsPanel == null) instructionsPanel = FindChild("InstructionsPanel");
        if (settingsPanel == null) settingsPanel = GetComponentInChildren<SettingsPanel>(true);

        if (mainPanel == null)
            Debug.LogError("MainMenuUI: could not find 'MainPanel' " +
                "(direct child of MenuCanvas).", this);
        if (playModePanel == null)
            Debug.LogError("MainMenuUI: could not find 'PlayModePanel' " +
                "(direct child of MenuCanvas).", this);

        StretchPanel(mainPanel);
        StretchPanel(playModePanel);
        StretchPanel(playerCountPanel);

        ArrangeButtons("ButtonsGroup");
        ArrangeButtons("PlayModeButtons");
        ArrangeButtons("PlayerCountButtons");

        WireButton("PlayButton", OnPlayClicked);
        WireButton("InstructionsButton", OnInstructionsClicked);
        WireButton("SettingsButton", OnSettingsClicked);
        WireButton("ExitButton", OnExitClicked);
        WireButton("SinglePlayerButton", OnSinglePlayerClicked);
        WireButton("MultiplayerButton", OnMultiplayerClicked);
        WireButton("PlayModeBackButton", ShowMain);
        WireButton("TwoPlayersButton", () => StartMultiplayer(2));
        WireButton("ThreePlayersButton", () => StartMultiplayer(3));
        WireButton("FourPlayersButton", () => StartMultiplayer(4));
        WireButton("PlayerCountBackButton", ShowPlayMode);
        WireButton("InstructionsBackButton", ShowMain);
    }

    private void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        ShowMain();
    }

    // ---- Button actions ----

    public void OnPlayClicked()
    {
        if (playModePanel == null)
        {
            Debug.LogError("MainMenuUI: 'PlayModePanel' is missing. Starting a " +
                "single player game instead.", this);
            OnSinglePlayerClicked();
            return;
        }

        ShowPlayMode();
    }

    public void OnSinglePlayerClicked()
    {
        GameSettings.PlayerCount = 1;
        LoadGame();
    }

    public void OnMultiplayerClicked()
    {
        SetActive(mainPanel, false);
        SetActive(playModePanel, false);
        SetActive(playerCountPanel, true);
        SetActive(instructionsPanel, false);
    }

    public void OnInstructionsClicked()
    {
        SetActive(mainPanel, false);
        SetActive(playModePanel, false);
        SetActive(playerCountPanel, false);
        SetActive(instructionsPanel, true);
    }

    public void OnSettingsClicked()
    {
        if (settingsPanel != null) settingsPanel.Show();
    }

    public void OnExitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void StartMultiplayer(int playerCount)
    {
        GameSettings.PlayerCount = Mathf.Clamp(playerCount, 2, 4);
        LoadGame();
    }

    // ---- Panels ----

    private void ShowMain()
    {
        SetActive(mainPanel, true);
        SetActive(playModePanel, false);
        SetActive(playerCountPanel, false);
        SetActive(instructionsPanel, false);
        if (settingsPanel != null) settingsPanel.Hide();
    }

    private void ShowPlayMode()
    {
        SetActive(mainPanel, false);
        SetActive(playModePanel, true);
        SetActive(playerCountPanel, false);
        SetActive(instructionsPanel, false);
    }

    private void LoadGame()
    {
        Debug.Log("MainMenuUI: starting a game with " + GameSettings.PlayerCount +
            " player(s).");
        SceneManager.LoadScene(gameSceneName);
    }

    // ---- Layout ----

    private void StretchPanel(GameObject panel)
    {
        if (panel == null) return;

        RectTransform rect = panel.GetComponent<RectTransform>();
        if (rect == null) return;

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
    }

    private void ArrangeButtons(string containerName)
    {
        RectTransform container = FindRect(containerName);
        if (container == null)
        {
            Debug.LogWarning("MainMenuUI: could not find the group '" + containerName +
                "'.", this);
            return;
        }

        LayoutGroup layoutGroup = container.GetComponent<LayoutGroup>();
        if (layoutGroup != null) layoutGroup.enabled = false;

        container.gameObject.SetActive(true);
        container.anchorMin = new Vector2(0.5f, 0.5f);
        container.anchorMax = new Vector2(0.5f, 0.5f);
        container.pivot = new Vector2(0.5f, 0.5f);
        container.anchoredPosition = new Vector2(0f, groupCenterY);
        container.sizeDelta = new Vector2(buttonSize.x, 600f);
        container.localScale = Vector3.one;

        List<RectTransform> buttons = new List<RectTransform>();
        foreach (Transform child in container)
        {
            RectTransform rect = child as RectTransform;
            if (rect != null && child.GetComponent<Button>() != null) buttons.Add(rect);
        }

        float top = (buttons.Count - 1) * buttonSpacing * 0.5f;

        for (int i = 0; i < buttons.Count; i++)
        {
            RectTransform rect = buttons[i];
            rect.gameObject.SetActive(true);
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = buttonSize;
            rect.anchoredPosition = new Vector2(0f, top - i * buttonSpacing);
            rect.localScale = Vector3.one;
            rect.localRotation = Quaternion.identity;
        }

        Debug.Log("MainMenuUI: arranged " + buttons.Count + " button(s) in '" +
            containerName + "'.");
    }

    // ---- Helpers ----

    private void WireButton(string buttonName, UnityAction action)
    {
        foreach (Button button in GetComponentsInChildren<Button>(true))
        {
            if (button.name != buttonName) continue;

            // Switch off Inspector events so only this script runs.
            int count = button.onClick.GetPersistentEventCount();
            for (int i = 0; i < count; i++)
                button.onClick.SetPersistentListenerState(i, UnityEventCallState.Off);

            button.onClick.AddListener(action);
            return;
        }

        Debug.LogWarning("MainMenuUI: could not find the button '" + buttonName + "'.", this);
    }

    private RectTransform FindRect(string objectName)
    {
        foreach (RectTransform rect in GetComponentsInChildren<RectTransform>(true))
        {
            if (rect.name == objectName) return rect;
        }

        return null;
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