using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class FallZone : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void Awake()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (!box.isTrigger)
        {
            Debug.LogWarning("FallZone: the Box Collider was not a trigger, so it " +
                "acted like an invisible floor. Fixed for this session. Tick " +
                "'Is Trigger' on the collider to save the fix.", this);
            box.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerFallHandler handler = other.GetComponentInParent<PlayerFallHandler>();
        if (handler == null) return;

        Debug.Log("FallZone: " + other.name + " entered the fall zone.");
        handler.HandleFall();
    }

    private void OnDrawGizmos()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (box == null) return;

        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.3f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(box.center, box.size);
    }
}