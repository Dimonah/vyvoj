using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text timeText;
    public Text scoreText;
    public GameObject levelCompletePanel;
    public Text finalTimeText;
    public Text finalScoreText;
    public Text hintText;

    int score = 0;

    void Update()
    {
        if (timeText != null && GameManager.Instance != null)
        {
            timeText.text = FormatTime(GameManager.Instance.GetElapsedTime());
        }

        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }
    }

    string FormatTime(float s)
    {
        int mm = (int)(s / 60);
        int ss = (int)(s % 60);
        return $"{mm:00}:{ss:00}";
    }

    public void AddScore(int v)
    {
        score += v;
    }

    public void ShowLevelComplete(float elapsed)
    {
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
            if (finalTimeText != null) finalTimeText.text = FormatTime(elapsed);
            if (finalScoreText != null) finalScoreText.text = score.ToString();
        }
    }

    public void ShowCheckpointReached()
    {
        // small UI feedback (toast)
        Debug.Log("Checkpoint reached");
    }

    public void OnPlayerRespawn()
    {
        // optional UI reaction
    }

    public void ShowHint(string msg, float duration)
    {
        StartCoroutine(HintRoutine(msg, duration));
    }

    IEnumerator HintRoutine(string msg, float duration)
    {
        if (hintText == null) yield break;
        hintText.text = msg;
        hintText.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        hintText.gameObject.SetActive(false);
    }
}
