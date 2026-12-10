using TMPro;
using UnityEngine;

public class StatsDisplay : MonoBehaviour
{
    [SerializeField] private PlayerData playerData;
    [SerializeField] private TMP_Text statsText;

    private void OnEnable()
    {
        if (playerData == null) return;
        playerData.OnStatsChanged += Refresh;
    }

    private void OnDisable()
    {
        if (playerData == null) return;
        playerData.OnStatsChanged -= Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    private void Refresh()
    {
        statsText.text = playerData.PlayerName +
            "   Score: " + playerData.Score +
            "   Streak: " + playerData.CurrentStreak +
            "   Falls: " + playerData.TotalFalls;
    }
}