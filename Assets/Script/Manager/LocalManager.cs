using UnityEngine;

public class LocalManager : MonoBehaviour
{
    public static LocalManager Instance { get; private set; }

    private bool isPaused = false;

    // Khởi tạo Singleton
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

    // Kiểm tra Input Pause
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    // Bật/Tắt Pause và UI Pause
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
