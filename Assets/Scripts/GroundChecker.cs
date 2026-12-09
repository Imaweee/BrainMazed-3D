using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float radius = 0.2f;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private bool isGrounded;

    public bool IsGrounded => isGrounded;

    private void FixedUpdate()
    {
        isGrounded = Physics.CheckSphere(
            groundCheck.position, radius, groundMask,
            QueryTriggerInteraction.Ignore);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, radius);
    }
}