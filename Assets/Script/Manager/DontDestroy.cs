using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    private static DontDestroy playerInstance;
    private static DontDestroy canvasInstance;

    [Header("Type")]
    public bool isPlayer = false;
    public bool isCanvas = false;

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
                Destroy(gameObject); // Prevent duplicate players if main menu is reloaded (future proof)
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
            DontDestroyOnLoad(gameObject); // Generic fallback
        }
    }
}
