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

    [Header("State")]
    [SerializeField] private bool canMove = true;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private Rigidbody rb;
    private Vector2 moveInput;

    public bool CanMove
    {
        get => canMove;
        set => canMove = value;
    }

    public Vector2 MoveInput => moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        if (moveAction != null) moveAction.action.Enable();
    }

    private void Update()
    {
        if (canMove && moveAction != null)
            moveInput = Vector2.ClampMagnitude(
                moveAction.action.ReadValue<Vector2>(), 1f);
        else
            moveInput = Vector2.zero;

        RotateModel();
        UpdateAnimator();
    }

    private void FixedUpdate()
    {
        Vector3 target = new Vector3(moveInput.x, 0f, moveInput.y) * moveSpeed;
        Vector3 current = rb.linearVelocity;
        Vector3 horizontal = new Vector3(current.x, 0f, current.z);

        horizontal = Vector3.MoveTowards(
            horizontal, target, acceleration * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector3(horizontal.x, current.y, horizontal.z);
    }

    private void RotateModel()
    {
        if (model == null || moveInput.sqrMagnitude < 0.01f) return;

        Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);
        Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
        model.rotation = Quaternion.RotateTowards(
            model.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;
        animator.SetFloat(SpeedHash, moveInput.magnitude, 0.1f, Time.deltaTime);
    }
}