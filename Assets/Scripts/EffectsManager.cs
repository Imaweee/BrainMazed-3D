using System.Collections;
using UnityEngine;

public class EffectsManager : MonoBehaviour
{
    [Header("Burst prefabs (empty slot = no effect)")]
    [SerializeField] private GameObject questionBurst;
    [SerializeField] private GameObject treasureBurst;
    [SerializeField] private GameObject finishBurst;

    [Header("Settings")]
    [SerializeField] private float burstHeight = 0.8f;
    [SerializeField] private int finishBurstCount = 6;
    [SerializeField] private float finishBurstInterval = 0.4f;

    private TurnManager turnManager;
    private QuestionManager questionManager;
    private TileEventManager tileEventManager;
    private GameManager gameManager;

    private void Awake()
    {
        turnManager = FindFirstObjectByType<TurnManager>();
        questionManager = FindFirstObjectByType<QuestionManager>();
        tileEventManager = FindFirstObjectByType<TileEventManager>();
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Start()
    {
        if (questionManager != null) questionManager.OnQuestionShown += HandleQuestionShown;
        if (tileEventManager != null) tileEventManager.OnTileEventStarted += HandleTileEvent;
        if (gameManager != null) gameManager.OnGameFinished += HandleGameFinished;
    }

    private void OnDestroy()
    {
        if (questionManager != null) questionManager.OnQuestionShown -= HandleQuestionShown;
        if (tileEventManager != null) tileEventManager.OnTileEventStarted -= HandleTileEvent;
        if (gameManager != null) gameManager.OnGameFinished -= HandleGameFinished;
    }

    private void HandleQuestionShown(QuestionData question)
    {
        if (turnManager == null || turnManager.ActivePlayer == null) return;
        Spawn(questionBurst, turnManager.ActivePlayer.transform.position);
    }

    private void HandleTileEvent(TileType type, Tile tile)
    {
        if (type != TileType.Treasure || tile == null) return;
        Spawn(treasureBurst, tile.StandPoint);
    }

    private void HandleGameFinished(PlayerData finisher)
    {
        StartCoroutine(Celebrate(finisher.transform));
    }

    private IEnumerator Celebrate(Transform center)
    {
        for (int i = 0; i < finishBurstCount; i++)
        {
            if (center == null) yield break;

            Vector3 offset = new Vector3(
                Random.Range(-1f, 1f), Random.Range(0f, 0.8f), Random.Range(-1f, 1f));

            Spawn(finishBurst, center.position + offset);
            yield return new WaitForSeconds(finishBurstInterval);
        }
    }

    private void Spawn(GameObject prefab, Vector3 position)
    {
        if (prefab == null) return;
        Instantiate(prefab, position + Vector3.up * burstHeight, Quaternion.identity);
    }
}