using UnityEngine;

public class CameraTargetSwitcher : MonoBehaviour
{
    [SerializeField] private CameraController cameraController;
    [SerializeField] private TurnManager turnManager;

    private void Awake()
    {
        if (cameraController == null) cameraController = GetComponent<CameraController>();
        if (turnManager == null) turnManager = FindFirstObjectByType<TurnManager>();
    }

    private void OnEnable()
    {
        if (turnManager != null) turnManager.OnActivePlayerChanged += HandleActivePlayerChanged;
    }

    private void OnDisable()
    {
        if (turnManager != null) turnManager.OnActivePlayerChanged -= HandleActivePlayerChanged;
    }

    private void HandleActivePlayerChanged(PlayerTileTracker player)
    {
        if (cameraController == null || player == null) return;
        if (cameraController.Target != player.transform)
            cameraController.SetTarget(player.transform);
    }
}