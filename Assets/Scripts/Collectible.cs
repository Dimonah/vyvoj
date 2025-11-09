using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int value = 1;
    public AudioClip collectSfx;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // update UI / score
            UIManager ui = FindObjectOfType<UIManager>();
            ui?.AddScore(value);
            if (collectSfx != null) AudioSource.PlayClipAtPoint(collectSfx, transform.position);
            Destroy(gameObject);
        }
    }
}
