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

    // Cập nhật thống kê và gán sự kiện Button khi bật UI
    void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            if (killsText != null) 
                killsText.text = $"Enemies Defeated: {GameManager.Instance.enemiesKilled}";
            
            if (scoreText != null) 
                scoreText.text = $"Total Score: {GameManager.Instance.currentScore}";

            if (playTimeText != null)
            {
                float t = GameManager.Instance.playTime;
                string minutes = ((int)t / 60).ToString("00");
                string seconds = (t % 60).ToString("00.00"); 
                playTimeText.text = $"Time: {minutes}:{seconds}";
            }
        }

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

    // Xử lý nút Chơi lại
    void OnRestartClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.currentLives = GameManager.Instance.maxLives;
            GameManager.Instance.currentScore = 0;
            GameManager.Instance.playTime = 0;
            GameManager.Instance.enemiesKilled = 0;
        }
        
        // Load lại màn chơi đầu tiên (Index 1)
        SceneManager.LoadScene(1); 
    }

    // Xử lý nút về Menu chính
    void OnMenuClicked()
    {
        if (GameManager.Instance != null)
        {
            // Hủy các object persistent để reset trạng thái sạch
            Destroy(GameManager.Instance.gameObject);
            if (UIManager.Instance != null) Destroy(UIManager.Instance.gameObject);
            
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) Destroy(player);
        }

        SceneManager.LoadScene(mainMenuScene);
    }
}
