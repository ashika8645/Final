using UnityEngine;

public class LocalManager : MonoBehaviour
{
    public static LocalManager Instance { get; private set; }

    private bool isPaused = false;

    // Initialize singleton instance
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Check for pause input
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    // Toggle game pause state and UI
    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetPauseMenu(isPaused);
        }
    }
}
