using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    public bool isActive = true;
    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActive) return;
        if (other.CompareTag("Player"))
        {
            GameManager.Instance?.SetCheckpoint(transform.position + Vector3.up * 0.5f);
            // visual feedback
            // e.g. play animation or particle
            isActive = false; // optional: one-time
        }
    }
}
