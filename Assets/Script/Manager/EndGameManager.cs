using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public class EndGameManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI killsText;
    public TextMeshProUGUI moneyText;

    // Khởi tạo hiển thị kết quả
    void Start()
    {
        if (GameManager.Instance != null)
        {
             GameManager.Instance.CheckAndSaveHighScore();
        }

        DisplayStats();
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Bắt đầu hiển thị thống kê
    void DisplayStats()
    {
        if (GameManager.Instance == null) return;
        
        if (scoreText != null) scoreText.text = "0";
        if (killsText != null) killsText.text = "0";
        if (moneyText != null) moneyText.text = "0";
        if (timeText != null) timeText.text = "00:00";

        StartCoroutine(ShowResultsRoutine());
    }

    // Coroutine hiển thị từng mục theo trình tự
    System.Collections.IEnumerator ShowResultsRoutine()
    {
        yield return new WaitForSeconds(1.5f);

        if (scoreText != null)
        {
             yield return StartCoroutine(AnimateStat(scoreText, GameManager.Instance.currentScore, ""));
        }

        if (killsText != null)
        {
             yield return StartCoroutine(AnimateStat(killsText, GameManager.Instance.enemiesKilled, ""));
        }

        if (moneyText != null)
        {
             yield return StartCoroutine(AnimateStat(moneyText, GameManager.Instance.currentMoney, ""));
        }

        if (timeText != null)
        {
            float totalSeconds = GameManager.Instance.playTime;
            float currentSec = 0;
            while (currentSec < totalSeconds)
            {
                currentSec += 125 * Time.deltaTime; 
                if (currentSec > totalSeconds) currentSec = totalSeconds;
                
                TimeSpan t = TimeSpan.FromSeconds(currentSec);
                timeText.text = $"{t.Minutes:D2}:{t.Seconds:D2}";
                yield return null;
            }
            TimeSpan finalT = TimeSpan.FromSeconds(totalSeconds);
            timeText.text = $"{finalT.Minutes:D2}:{finalT.Seconds:D2}";
        }
    }

    // Hiệu ứng tăng số
    System.Collections.IEnumerator AnimateStat(TextMeshProUGUI text, int target, string format)
    {
        int current = 0;
        int step = 125;
        
        while (current < target)
        {
            current += step;
            if (current > target) current = target;
            text.text = current.ToString();
            yield return null; 
        }
        text.text = target.ToString();
    }

    // Chơi lại game từ đầu
    public void PlayAgain()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetGame();
        }
        SceneManager.LoadScene("MainScene"); 
    }

    // Quay về màn hình chính
    public void ReturnToMainMenu()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetGame();
        }
        SceneManager.LoadScene("MainMenu");
    }
}
