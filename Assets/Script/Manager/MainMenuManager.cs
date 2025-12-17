using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject menuPanel;
    public GameObject settingsPanel;
    public GameObject loadingPanel;

    // Initialize menu state and apply settings
    private void Start()
    {
        ApplySettings();

        if (menuPanel != null) menuPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (loadingPanel != null) loadingPanel.SetActive(false);
    }

    // Apply saved graphics and resolution settings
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

    // Start game loading process
    public void PlayGame()
    {
        StartCoroutine(PlayGameRoutine());
    }

    // Coroutine to play game with delay for loading UI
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

    // Open settings panel
    public void OpenSettings()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    // Close settings panel and return to menu
    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (menuPanel != null) menuPanel.SetActive(true);
    }

    // Quit the application
    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
