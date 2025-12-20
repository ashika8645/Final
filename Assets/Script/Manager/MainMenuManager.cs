using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject menuPanel;
    public GameObject settingsPanel;
    public GameObject loadingPanel;

    // Khởi tạo trạng thái menu và áp dụng cài đặt
    private void Start()
    {
        ApplySettings();

        if (menuPanel != null) menuPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (loadingPanel != null) loadingPanel.SetActive(false);
    }

    // Áp dụng cài đặt đồ họa và độ phân giải đã lưu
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

    // Bắt đầu game
    public void PlayGame()
    {
        StartCoroutine(PlayGameRoutine());
    }

    // Coroutine chuyển cảnh vào game với màn hình chờ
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

    // Mở cài đặt
    public void OpenSettings()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    // Đóng cài đặt và về menu chính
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
