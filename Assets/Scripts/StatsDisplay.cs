using TMPro;
using UnityEngine;

public class StatsDisplay : MonoBehaviour
{
    [Header("References (filled automatically if left empty)")]
    [SerializeField] private PlayerData playerData;
    [SerializeField] private TMP_Text statsText;

    private void Awake()
    {
        if (statsText == null) statsText = GetComponent<TMP_Text>();

        // The reference must be the player in the scene, not a prefab asset.
        if (playerData == null || !playerData.gameObject.scene.IsValid())
            playerData = FindFirstObjectByType<PlayerData>();

        if (playerData == null || statsText == null)
        {
            Debug.LogError("StatsDisplay: needs a PlayerData in the scene and a " +
                "TextMeshPro text on this object.", this);
        }
    }

    private void OnEnable()
    {
        if (playerData != null) playerData.OnStatsChanged += Refresh;
    }

    private void OnDisable()
    {
        if (playerData != null) playerData.OnStatsChanged -= Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (playerData == null || statsText == null) return;

        statsText.text = playerData.PlayerName +
            "   Score: " + playerData.Score +
            "   Streak: " + playerData.CurrentStreak +
            "\nCorrect: " + playerData.TotalCorrect +
            "   Wrong: " + playerData.TotalWrong +
            "   Falls: " + playerData.TotalFalls +
            "   Best streak: " + playerData.HighestStreak;
    }
}