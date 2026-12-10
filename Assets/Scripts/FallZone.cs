using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class FallZone : MonoBehaviour
{
    // Runs when the component is first added: make the collider a trigger.
    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerFallHandler handler = other.GetComponentInParent<PlayerFallHandler>();
        if (handler != null) handler.HandleFall();
    }

    // Draws a translucent red slab in the Scene view so you can see the zone.
    private void OnDrawGizmos()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (box == null) return;

        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.3f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(box.center, box.size);
    }
}