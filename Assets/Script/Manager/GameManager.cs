using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Resources")]
    public int currentMoney = 0;
    public int currentCards = 0;
    public int currentScore = 0;

    // Initialize singleton instance
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Initialize UI on start
    private void Start()
    {
        UpdateResourcesUI();
    }

    // Increase money count
    public void AddMoney(int amount)
    {
        currentMoney += amount;
        UpdateResourcesUI();
    }

    // Increase card count
    public void AddCard(int amount)
    {
        currentCards += amount;
        UpdateResourcesUI();
    }

    // Increase score count
    public void AddScore(int amount)
    {
        currentScore += amount;
        UpdateResourcesUI();
    }

    // Sync resources with UIManager
    private void UpdateResourcesUI()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateMoney(currentMoney);
            UIManager.Instance.UpdateCards(currentCards);
            UIManager.Instance.UpdateScore(currentScore);
        }
    }
}
