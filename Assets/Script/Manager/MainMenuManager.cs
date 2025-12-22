using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject menuPanel;
    public GameObject settingsPanel;
    public GameObject loadingPanel;
    public GameObject leaderboardPanel; 

    [Header("Leaderboard UI")]
    public TMPro.TextMeshProUGUI highScore1Text;
    public TMPro.TextMeshProUGUI highScore2Text;
    public TMPro.TextMeshProUGUI highScore3Text;
    public TMPro.TextMeshProUGUI highScore4Text;
    public TMPro.TextMeshProUGUI highScore5Text;
    
    // Khởi tạo trạng thái menu
    private void Start()
    {
        ApplySettings();

        if (menuPanel != null) menuPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (loadingPanel != null) loadingPanel.SetActive(false);
        if (leaderboardPanel != null) leaderboardPanel.SetActive(false);
    }

    // Áp dụng cài đặt đã lưu
    private void ApplySettings()
    {
        if (PlayerPrefs.HasKey("GraphicsQuality"))
        {
            int qualityLevel = PlayerPrefs.GetInt("GraphicsQuality");
            QualitySettings.SetQualityLevel(qualityLevel);
        }

        if (PlayerPrefs.HasKey("ResolutionWidth") && PlayerPrefs.HasKey("ResolutionHeight"))
        {
            int width = PlayerPrefs.GetInt("ResolutionWidth");
            int height = PlayerPrefs.GetInt("ResolutionHeight");
            Screen.SetResolution(width, height, Screen.fullScreen);
        }
    }

    // Bắt đầu màn chơi
    public void PlayGame()
    {
        StartCoroutine(PlayGameRoutine());
    }

    // Coroutine tải màn chơi
    System.Collections.IEnumerator PlayGameRoutine()
    {
        if (loadingPanel != null) 
        {
            loadingPanel.SetActive(true);
            if (menuPanel != null) menuPanel.SetActive(false);
        }

        yield return new WaitForSeconds(2.0f);

        SceneManager.LoadScene("Map1");
    }

    // Mở bảng cài đặt
    public void OpenSettings()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    // Mở bảng xếp hạng
    public void OpenLeaderboard()
    {
        if (leaderboardPanel != null) 
        {
            leaderboardPanel.SetActive(true);
            ShowHighScores();
        }
    }

    // Đóng bảng xếp hạng
    public void CloseLeaderboard()
    {
        if (leaderboardPanel != null) leaderboardPanel.SetActive(false);
    }

    // Hiển thị danh sách điểm cao
    void ShowHighScores()
    {
        TMPro.TextMeshProUGUI[] texts = new TMPro.TextMeshProUGUI[] 
        { 
            highScore1Text, highScore2Text, highScore3Text, highScore4Text, highScore5Text 
        };

        for (int i = 0; i < texts.Length; i++)
        {
            if (texts[i] != null)
            {
                int score = PlayerPrefs.GetInt($"HighScore_{i + 1}", 0);
                StartCoroutine(AnimateStatRoutine(texts[i], score));
            }
        }
    }

    // Hiệu ứng tăng điểm số
    System.Collections.IEnumerator AnimateStatRoutine(TMPro.TextMeshProUGUI text, int target)
    {
        text.text = "0";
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

    // Đóng bảng cài đặt
    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (menuPanel != null) menuPanel.SetActive(true);
    }

    // Thoát game
    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
