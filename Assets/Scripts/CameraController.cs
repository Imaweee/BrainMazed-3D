using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Target (found automatically if left empty)")]
    [SerializeField] private Transform target;
    [SerializeField] private float focusHeight = 1f;

    [Header("Follow view")]
    [SerializeField] private Vector3 followOffset = new Vector3(0f, 8f, -5.6f);
    [SerializeField] private float smoothTime = 0.25f;
    [SerializeField] private float rotationSpeed = 6f;

    [Header("Zoom (mouse wheel)")]
    [SerializeField] private float minZoom = 0.6f;
    [SerializeField] private float maxZoom = 1.6f;
    [SerializeField] private float zoomStep = 0.1f;

    [Header("Overview (press C)")]
    [SerializeField] private Vector3 overviewFocus = new Vector3(6f, 0f, 4f);
    [SerializeField] private Vector3 overviewOffset = new Vector3(0f, 18f, -10f);

    [Header("Anti-clipping (empty = Default + Ground layers)")]
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float collisionRadius = 0.3f;
    [SerializeField] private float collisionPadding = 0.2f;
    [SerializeField] private float minDistance = 2f;

    [Header("State (read-only at runtime)")]
    [SerializeField] private bool overviewActive;
    [SerializeField] private float zoom = 1f;

    private Vector3 velocity;
    private Vector3 lastFocus;
    private PlayerFallHandler fallHandler;

    public Transform Target => target;

    private void Start()
    {
        if (obstacleMask.value == 0)
            obstacleMask = LayerMask.GetMask("Default", "Ground");

        if (target == null)
            FindDefaultTarget();
        else
            SetTarget(target);

        if (target == null)
            Debug.LogWarning("CameraController: no target found. Assign one in " +
                "the Inspector or make sure the player has a Player Movement.", this);

        SnapToView();
    }

    private void LateUpdate()
    {
        HandleInput();

        CalculateView(out Vector3 position, out Quaternion rotation);

        transform.position = Vector3.SmoothDamp(
            transform.position, position, ref velocity, smoothTime);

        transform.rotation = Quaternion.Slerp(
            transform.rotation, rotation,
            1f - Mathf.Exp(-rotationSpeed * Time.deltaTime));
    }

    // Used by the TurnManager in multiplayer: follow a different player.
    public void SetTarget(Transform newTarget, bool snap = false)
    {
        target = newTarget;
        fallHandler = target != null
            ? target.GetComponentInParent<PlayerFallHandler>()
            : null;

        if (snap) SnapToView();
    }

    public void SnapToView()
    {
        CalculateView(out Vector3 position, out Quaternion rotation);
        transform.SetPositionAndRotation(position, rotation);
        velocity = Vector3.zero;
    }

    private void HandleInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.cKey.wasPressedThisFrame)
            overviewActive = !overviewActive;

        Mouse mouse = Mouse.current;
        if (mouse != null && !overviewActive)
        {
            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
                zoom = Mathf.Clamp(zoom - Mathf.Sign(scroll) * zoomStep, minZoom, maxZoom);
        }
    }

    private void CalculateView(out Vector3 position, out Quaternion rotation)
    {
        Vector3 offset;

        if (overviewActive)
        {
            offset = overviewOffset;
            position = overviewFocus + offset;
        }
        else
        {
            // Keep the old view while the player falls and respawns.
            bool holdView = fallHandler != null && fallHandler.IsRespawning;
            if (target != null && !holdView)
                lastFocus = target.position + Vector3.up * focusHeight;

            offset = followOffset * zoom;
            position = AvoidClipping(lastFocus, lastFocus + offset);
        }

        rotation = Quaternion.LookRotation(-offset.normalized, Vector3.up);
    }

    // If something solid is between the player and the camera, move the
    // camera closer to the player so it stays in front of it.
    private Vector3 AvoidClipping(Vector3 focus, Vector3 desired)
    {
        Vector3 direction = desired - focus;
        float distance = direction.magnitude;
        if (distance < 0.01f) return desired;

        direction /= distance;

        if (Physics.SphereCast(focus, collisionRadius, direction, out RaycastHit hit,
                distance, obstacleMask, QueryTriggerInteraction.Ignore))
        {
            float safeDistance = Mathf.Max(minDistance, hit.distance - collisionPadding);
            return focus + direction * Mathf.Min(safeDistance, distance);
        }

        return desired;
    }

    private void FindDefaultTarget()
    {
        TurnManager turnManager = FindFirstObjectByType<TurnManager>();
        if (turnManager != null && turnManager.ActivePlayer != null)
        {
            SetTarget(turnManager.ActivePlayer.transform);
            return;
        }

        PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
        if (movement != null) SetTarget(movement.transform);
    }

    // ---- Test helpers: use the dots menu on this component while playing ----

    [ContextMenu("Debug: Fly To Finish Tile")]
    private void DebugFlyToFinish()
    {
        GameObject finish = GameObject.Find("Tile_19");
        if (finish == null)
        {
            Debug.LogError("CameraController: there is no object named Tile_19.");
            return;
        }

        SetTarget(finish.transform);
    }

    [ContextMenu("Debug: Back To Player")]
    private void DebugBackToPlayer()
    {
        FindDefaultTarget();
    }
}