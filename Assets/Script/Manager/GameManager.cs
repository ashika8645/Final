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

    // Khởi tạo Singleton và giữ lại khi chuyển cảnh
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

    // Đăng ký sự kiện load scene
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Hủy đăng ký sự kiện load scene
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Cập nhật thời gian chơi
    void Update()
    {
        playTime += Time.deltaTime;
    }

    // Khởi tạo UI ban đầu
    private void Start()
    {
        UpdateResourcesUI();
    }

    // Xử lý khi load xong Scene (Di chuyển Player, reset state)
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Check for EndScene
        if (scene.name == "EndScene")
        {
            // Destroy Persistent Player and Camera
            GameObject pObj = GameObject.FindGameObjectWithTag("Player");
            if (pObj != null && pObj.GetComponent<PersistentObject>()) Destroy(pObj);
            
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

    // Bảo vệ Player tạm thời khỏi kẻ địch
    System.Collections.IEnumerator ProtectPlayerRoutine(GameObject player)
    {
        player.tag = "Untagged"; // Hide from Enemies
        yield return new WaitForSeconds(1.0f); // Wait for fade + buffer
        if (player != null) player.tag = "Player"; // Restore
    }

    // Trừ mạng và kiểm tra Game Over
    public bool LoseLife()
    {
        currentLives--;
        if (currentLives < 0) currentLives = 0;
        return currentLives > 0;
    }

    // Thêm tiền
    public void AddMoney(int amount)
    {
        currentMoney += amount;
        UpdateResourcesUI();
    }

    // Thêm thẻ bài
    public void AddCard(int amount)
    {
        currentCards += amount;
        UpdateResourcesUI();
    }

    // Thêm điểm số
    public void AddScore(int amount)
    {
        currentScore += amount;
        UpdateResourcesUI();
    }

    // Tăng số kẻ địch đã diệt
    public void AddKill()
    {
        enemiesKilled++;
    }

    // Đặt lại toàn bộ game để chơi lại
    public void ResetGame()
    {
        currentMoney = 0;
        currentCards = 0;
        currentScore = 0;
        enemiesKilled = 0;
        playTime = 0f;
        currentLives = maxLives;
        
        UpdateResourcesUI();

        PersistentObject[] objs = Object.FindObjectsByType<PersistentObject>(FindObjectsSortMode.None);
        foreach (var obj in objs)
        {
            Destroy(obj.gameObject);
        }
        
        if (UIManager.Instance != null) Destroy(UIManager.Instance.gameObject);
        Destroy(gameObject);
    }

    // Cập nhật hiển thị tài nguyên lên UI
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
