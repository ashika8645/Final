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
    public string targetSpawnTag = "";

    // Khởi tạo Singleton và thiết lập DontDestroyOnLoad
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

    // Đăng ký nhận sự kiện load scene
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Hủy đăng ký sự kiện
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Cập nhật thời gian chơi
    void Update()
    {
        playTime += Time.deltaTime;
    }

    // Khởi tạo UI
    private void Start()
    {
        UpdateResourcesUI();
    }

    // Xử lý các logic sau khi load scene
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "EndScene")
        {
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

            if (UIManager.Instance != null) Destroy(UIManager.Instance.gameObject);
            
            return;
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.FadeIn(0.5f);
        }

        if (!string.IsNullOrEmpty(targetSpawnTag))
        {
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
                    Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                    if (rb != null) rb.linearVelocity = Vector2.zero;
                    
                    StartCoroutine(ProtectPlayerRoutine(player));
                }
            }
        }
    }

    // Bảo vệ Player sau khi chuyển cảnh
    System.Collections.IEnumerator ProtectPlayerRoutine(GameObject player)
    {
        player.tag = "Untagged";
        yield return new WaitForSeconds(1.0f);
        if (player != null) player.tag = "Player";
    }

    // Xử lý mất mạng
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

    // Thêm điểm
    public void AddScore(int amount)
    {
        currentScore += amount;
        UpdateResourcesUI();
    }

    // Tăng số lượng kẻ địch bị tiêu diệt
    public void AddKill()
    {
        enemiesKilled++;
    }

    // Kiểm tra và lưu Top 5 điểm cao
    public void CheckAndSaveHighScore()
    {
        int currentScore = this.currentScore;
        const int MaxRank = 5;
        
        System.Collections.Generic.List<int> highScores = new System.Collections.Generic.List<int>();
        for (int i = 1; i <= MaxRank; i++)
        {
            highScores.Add(PlayerPrefs.GetInt($"HighScore_{i}", 0));
        }

        highScores.Add(currentScore);
        highScores.Sort((a, b) => b.CompareTo(a));

        if (highScores.Count > MaxRank)
        {
            highScores.RemoveRange(MaxRank, highScores.Count - MaxRank);
        }

        for (int i = 0; i < highScores.Count; i++)
        {
            PlayerPrefs.SetInt($"HighScore_{i + 1}", highScores[i]);
        }
        
        PlayerPrefs.Save();
    }

    // Reset lại toàn bộ dữ liệu game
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

    // Cập nhật giao diện tài nguyên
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
