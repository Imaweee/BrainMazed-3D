using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private Transform model;
    [SerializeField] private Animator animator;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float acceleration = 25f;
    [SerializeField] private float turnSpeed = 720f;

    [Header("Glide (automatic centering)")]
    [SerializeField] private float glideSpeed = 2.5f;
    [SerializeField] private float glideStopDistance = 0.05f;
    [SerializeField] private float glideTimeout = 2f;

    [Header("Idle pose")]
    [SerializeField] private bool freezeWhenIdle = true;
    [SerializeField] private float idleFreezeDelay = 0.2f;

    [Header("State")]
    [SerializeField] private bool canMove = true;
    [SerializeField] private Vector2 currentInput;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private Rigidbody rb;
    private FallPose fallPose;
    private Vector2 moveInput;
    private bool isGliding;
    private Vector3 glideTarget;
    private float glideTimer;
    private float idleTimer;

    public event System.Action GlideFinished;

    public bool CanMove
    {
        get => canMove;
        set => canMove = value;
    }

    public bool IsGliding => isGliding;
    public Vector2 MoveInput => moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (model == null && animator != null) model = animator.transform;
    }

    private void OnEnable()
    {
        if (moveAction != null) moveAction.action.Enable();
    }

    private void Start()
    {
        if (moveAction == null)
            Debug.LogWarning("PlayerMovement: the Move Action slot is empty. " +
                "Using direct keyboard input instead.", this);
    }

    private void Update()
    {
        if (canMove && !isGliding)
            moveInput = ReadMoveInput();
        else
            moveInput = Vector2.zero;

        currentInput = moveInput;

        Vector3 facing;
        float animationSpeed;

        if (isGliding)
        {
            facing = glideTarget - transform.position;
            facing.y = 0f;
            animationSpeed = facing.magnitude > 0.1f ? 1f : 0f;
        }
        else
        {
            facing = new Vector3(moveInput.x, 0f, moveInput.y);
            animationSpeed = moveInput.magnitude;
        }

        RotateModel(facing);
        UpdateAnimator(animationSpeed);
    }

    private void FixedUpdate()
    {
        Vector3 current = rb.linearVelocity;

        if (isGliding)
        {
            Vector3 toTarget = glideTarget - rb.position;
            toTarget.y = 0f;
            glideTimer += Time.fixedDeltaTime;

            if (toTarget.magnitude <= glideStopDistance || glideTimer >= glideTimeout)
            {
                isGliding = false;
                rb.linearVelocity = new Vector3(0f, current.y, 0f);
                GlideFinished?.Invoke();
                return;
            }

            Vector3 desired = toTarget / Time.fixedDeltaTime;
            if (desired.magnitude > glideSpeed)
                desired = desired.normalized * glideSpeed;

            rb.linearVelocity = new Vector3(desired.x, current.y, desired.z);
            return;
        }

        Vector3 target = new Vector3(moveInput.x, 0f, moveInput.y) * moveSpeed;
        Vector3 horizontal = new Vector3(current.x, 0f, current.z);

        horizontal = Vector3.MoveTowards(
            horizontal, target, acceleration * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector3(horizontal.x, current.y, horizontal.z);
    }

    private Vector2 ReadMoveInput()
    {
        Vector2 value = Vector2.zero;

        if (moveAction != null)
            value = moveAction.action.ReadValue<Vector2>();

        if (value == Vector2.zero && Keyboard.current != null)
        {
            Keyboard keyboard = Keyboard.current;
            float x = 0f;
            float y = 0f;

            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) y -= 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) y += 1f;

            value = new Vector2(x, y);
        }

        return Vector2.ClampMagnitude(value, 1f);
    }

    public void GlideTo(Vector3 worldPoint)
    {
        glideTarget = worldPoint;
        glideTimer = 0f;
        isGliding = true;
        moveInput = Vector2.zero;
    }

    public void TeleportTo(Vector3 worldPosition)
    {
        isGliding = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = worldPosition;
        transform.position = worldPosition;
    }

    private void RotateModel(Vector3 facing)
    {
        if (model == null || facing.sqrMagnitude < 0.01f) return;

        Quaternion targetRotation =
            Quaternion.LookRotation(facing.normalized, Vector3.up);
        model.rotation = Quaternion.RotateTowards(
            model.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }

    private void UpdateAnimator(float speed)
    {
        if (animator == null) return;

        if (!freezeWhenIdle)
        {
            animator.SetFloat(SpeedHash, speed, 0.1f, Time.deltaTime);
            return;
        }

        if (speed > 0.1f)
        {
            idleTimer = 0f;
            if (!animator.enabled) animator.enabled = true;
            animator.SetFloat(SpeedHash, speed, 0.1f, Time.deltaTime);
            return;
        }

        if (!animator.enabled) return;

        animator.SetFloat(SpeedHash, 0f);
        idleTimer += Time.deltaTime;

        if (idleTimer >= idleFreezeDelay) FreezePose();
    }

    // Stops all animation and puts the limbs and body in the rest pose.
    private void FreezePose()
    {
        if (fallPose == null) fallPose = GetComponent<FallPose>();

        if (fallPose != null)
        {
            fallPose.ResetPose();
        }
        else
        {
            animator.Rebind();
            animator.Update(0f);
        }

        animator.enabled = false;

        if (model != null) model.localPosition = Vector3.zero;
    }
}