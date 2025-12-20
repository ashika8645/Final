using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [Header("Stats UI")]
    public TextMeshProUGUI playTimeText;
    public TextMeshProUGUI killsText;
    public TextMeshProUGUI scoreText;

    [Header("Buttons")]
    public Button restartButton;
    public Button menuButton;

    [Header("Settings")]
    public string mainMenuScene = "MainMenu";

    void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            // Update Stats
            if (killsText != null) 
                killsText.text = $"Enemies Defeated: {GameManager.Instance.enemiesKilled}";
            
            if (scoreText != null) 
                scoreText.text = $"Total Score: {GameManager.Instance.currentScore}";

            if (playTimeText != null)
            {
                float t = GameManager.Instance.playTime;
                string minutes = ((int)t / 60).ToString("00");
                string seconds = (t % 60).ToString("00.00"); // Show decimals for precision feeling
                playTimeText.text = $"Time: {minutes}:{seconds}";
            }
        }

        // Add Listeners
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(OnRestartClicked);
        }

        if (menuButton != null)
        {
            menuButton.onClick.RemoveAllListeners();
            menuButton.onClick.AddListener(OnMenuClicked);
        }
    }

    void OnRestartClicked()
    {
        // For now, reload scene 0 (or setup a specific logic to reset game manager stats)
        // If we want to truly restart, we might need to reset GameManager stats
        // But for "Try Again" on a level, we might just load the level again?
        // Let's assume full restart for now:
        if (GameManager.Instance != null)
        {
            GameManager.Instance.currentLives = GameManager.Instance.maxLives;
            GameManager.Instance.currentScore = 0;
            GameManager.Instance.playTime = 0;
            GameManager.Instance.enemiesKilled = 0;
        }
        
        // Load first level (Index 1 usually, MainMenu is 0)
        SceneManager.LoadScene(1); 
    }

    void OnMenuClicked()
    {
        if (GameManager.Instance != null)
        {
            // Destroy persistent objects when going back to menu 
            // to allow clean state when starting fresh game
            Destroy(GameManager.Instance.gameObject);
            if (UIManager.Instance != null) Destroy(UIManager.Instance.gameObject);
            
            // Find Player and destroy too if it exists
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) Destroy(player);
        }

        SceneManager.LoadScene(mainMenuScene);
    }
}
