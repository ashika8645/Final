using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Resources")]
    public int currentMoney = 0;
    public int currentCards = 0;
    public int currentScore = 0;

    [Header("Stats")]
    public int enemiesKilled = 0;
    public float playTime = 0f;

    [Header("Lives")]
    public int maxLives = 3;
    public int currentLives;

    [Header("Level Navigation")]
    public string targetSpawnTag = ""; // Tag of the spawn point in the next scene

    // Singleton Init
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            currentLives = maxLives;
        }
        else Destroy(gameObject);
    }

    // Subscribe to scene events
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Update()
    {
        playTime += Time.deltaTime;
    }

    // Initialize UI
    private void Start()
    {
        UpdateResourcesUI();
    }

    // Handle Scene Load -> Reposition Player
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Check for EndScene
        if (scene.name == "EndScene")
        {
            // Destroy Persistent Player and Camera
            GameObject pObj = GameObject.FindGameObjectWithTag("Player");
            if (pObj != null && pObj.GetComponent<PersistentObject>()) Destroy(pObj);
            
            // Note: MainCamera might also be persistent, usually handled by PersistentObject too.
            // We can search by type
            PersistentObject[] persistents = Object.FindObjectsByType<PersistentObject>(FindObjectsSortMode.None);
            foreach (var obj in persistents)
            {
                if (obj.objectID == "Player" || obj.objectID == "MainCamera" || obj.objectID == "Canvas")
                {
                    Destroy(obj.gameObject);
                }
            }

            // Destroy UIManager/Canvas
            if (UIManager.Instance != null) Destroy(UIManager.Instance.gameObject);
            
            // Hide Cursor just in case, logic in EndGameManager will handle showing it
            return;
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.FadeIn(0.5f);
        }

        if (!string.IsNullOrEmpty(targetSpawnTag))
        {
            // Find SpawnPoint by script
            SpawnPoint[] spawns = Object.FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);
            SpawnPoint targetSpawn = null;

            foreach (var sp in spawns)
            {
                if (sp.spawnID == targetSpawnTag)
                {
                    targetSpawn = sp;
                    break;
                }
            }

            // Fallback to Tag if script not found (backward compatibility)
            GameObject spawnObj = targetSpawn != null ? targetSpawn.gameObject : GameObject.FindGameObjectWithTag(targetSpawnTag);
            
            if (spawnObj == null && targetSpawn == null)
            {
                 spawnObj = GameObject.FindGameObjectWithTag("SpawnPoint"); 
            }

            if (spawnObj != null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    player.transform.position = spawnObj.transform.position;
                    // Reset velocity/state if needed
                    Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                    if (rb != null) rb.linearVelocity = Vector2.zero;
                    
                    // PROTECTION: Hide Tag temporarily
                    StartCoroutine(ProtectPlayerRoutine(player));
                }
            }
        }
    }

    System.Collections.IEnumerator ProtectPlayerRoutine(GameObject player)
    {
        player.tag = "Untagged"; // Hide from Enemies
        yield return new WaitForSeconds(1.0f); // Wait for fade + buffer
        if (player != null) player.tag = "Player"; // Restore
    }

    // Decrement life checking game over
    public bool LoseLife()
    {
        currentLives--;
        if (currentLives < 0) currentLives = 0;
        return currentLives > 0;
    }

    // Resource Management methods
    public void AddMoney(int amount)
    {
        currentMoney += amount;
        UpdateResourcesUI();
    }

    public void AddCard(int amount)
    {
        currentCards += amount;
        UpdateResourcesUI();
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        UpdateResourcesUI();
    }

    public void AddKill()
    {
        enemiesKilled++;
    }

    // Reset Game Stats and Objects
    public void ResetGame()
    {
        currentMoney = 0;
        currentCards = 0;
        currentScore = 0;
        enemiesKilled = 0;
        playTime = 0f;
        currentLives = maxLives;
        
        UpdateResourcesUI();

        // Destroy Persistent Objects (Player, Camera, UI) so they are recreated fresh in the new scene
        PersistentObject[] objs = Object.FindObjectsByType<PersistentObject>(FindObjectsSortMode.None);
        foreach (var obj in objs)
        {
            Destroy(obj.gameObject);
        }
        
        // Also destroy this GameManager and UIManager instance to reset singleton state completely
        if (UIManager.Instance != null) Destroy(UIManager.Instance.gameObject);
        Destroy(gameObject);
    }

    // Sync UI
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
