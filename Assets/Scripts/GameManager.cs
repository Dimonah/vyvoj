using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    Vector3 currentCheckpoint;
    float levelStartTime;
    public UIManager uiManager;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        levelStartTime = Time.time;
        // initial checkpoint is player's start position if not set
        if (FindObjectOfType<PlayerMovement>() != null)
            currentCheckpoint = FindObjectOfType<PlayerMovement>().transform.position;
        if (uiManager == null) uiManager = FindObjectOfType<UIManager>();
    }

    public void SetCheckpoint(Vector3 pos)
    {
        currentCheckpoint = pos;
        uiManager?.ShowCheckpointReached();
    }

    public Vector3 GetCurrentCheckpoint() => currentCheckpoint;

    public float GetElapsedTime() => Time.time - levelStartTime;

    public void OnPlayerRespawn()
    {
        // optional: decrement score, update UI
        uiManager?.OnPlayerRespawn();
    }

    public void OnLevelComplete()
    {
        float elapsed = GetElapsedTime();
        uiManager?.ShowLevelComplete(elapsed);
        // for prototype: reload or go to next scene
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
