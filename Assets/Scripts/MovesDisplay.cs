using TMPro;
using UnityEngine;

public class MovesDisplay : MonoBehaviour
{
    [SerializeField] private PlayerTileTracker tracker;
    [SerializeField] private TMP_Text movesText;

    private void OnEnable()
    {
        if (tracker == null) return;
        tracker.OnMovesChanged += ShowMoves;
        tracker.OnMovementFinished += ShowFinished;
    }

    private void OnDisable()
    {
        if (tracker == null) return;
        tracker.OnMovesChanged -= ShowMoves;
        tracker.OnMovementFinished -= ShowFinished;
    }

    private void Start()
    {
        movesText.text = "Moves left: 0";
    }

    private void ShowMoves(int remaining, int allowance)
    {
        movesText.text = "Moves left: " + remaining + " / " + allowance;
    }

    private void ShowFinished(Tile tile)
    {
        movesText.text = "Stopped on " + tile.name + ". Press SPACE to roll";
    }
}