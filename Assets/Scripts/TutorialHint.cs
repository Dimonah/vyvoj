using UnityEngine;

public class TutorialHint : MonoBehaviour
{
    public string message;
    public float duration = 3f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            UIManager ui = FindObjectOfType<UIManager>();
            if (ui != null)
            {
                ui.ShowHint(message, duration);
            }
            Destroy(gameObject);
        }
    }
}
