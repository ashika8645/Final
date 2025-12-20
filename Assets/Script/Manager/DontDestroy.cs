using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    private static DontDestroy playerInstance;
    private static DontDestroy canvasInstance;

    [Header("Type")]
    public bool isPlayer = false;
    public bool isCanvas = false;

    // Giữ object tồn tại qua các Scene (Singleton Pattern cho Player/UI)
    void Awake()
    {
        if (isPlayer)
        {
            if (playerInstance == null)
            {
                playerInstance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject); // Chống trùng lặp khi load lại Main Menu
            }
        }
        else if (isCanvas)
        {
            if (canvasInstance == null)
            {
                canvasInstance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        else
        {
            DontDestroyOnLoad(gameObject); // Fallback mặc định
        }
    }
}
