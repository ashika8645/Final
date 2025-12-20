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

    void Start()
    {
        DisplayStats();
        
        // Unlock Cursor needed
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void DisplayStats()
    {
        if (GameManager.Instance != null)
        {
            if (scoreText != null) scoreText.text = $"{GameManager.Instance.currentScore}";
            if (killsText != null) killsText.text = $"{GameManager.Instance.enemiesKilled}";
            if (moneyText != null) moneyText.text = $"{GameManager.Instance.currentMoney}";
            
            if (timeText != null)
            {
                TimeSpan t = TimeSpan.FromSeconds(GameManager.Instance.playTime);
                timeText.text = $"{t.Minutes:D2}:{t.Seconds:D2}";
            }
        }
    }

    public void PlayAgain()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetGame();
        }
        // Load Map 1 directly (Ensure "Map1" is the correct scene name)
        SceneManager.LoadScene("MainScene"); // Replace with your Level 1 name
    }

    public void ReturnToMainMenu()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetGame();
        }
        SceneManager.LoadScene("MainMenu");
    }
}
