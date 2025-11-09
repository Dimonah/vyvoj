using UnityEngine;

[RequireComponent(typeof(Collider))]
public class LevelGoal : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance?.OnLevelComplete();
        }
    }
}
