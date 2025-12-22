using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Bomb Settings")]
    public GameObject bombPrefab;
    public Transform throwPoint;
    public float throwForce = 10f;
    public float rotationSpeed = 10f;

    [Header("Cooldown Settings")]
    public int maxBombs = 3;
    public float bombCooldown = 7f;
    
    private int currentBombs;
    private float rechargeTimer;

    // Khởi tạo số lượng bomb
    void Start()
    {
        currentBombs = maxBombs;
        UpdateUI();
    }

    // Cập nhật logic ném bomb và hồi phục
    void Update()
    {
        if (Time.timeScale == 0) return;

        HandleRecharge();

        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (currentBombs > 0)
            {
                ThrowBomb();
                currentBombs--;
                
                if (currentBombs == maxBombs - 1)
                {
                    rechargeTimer = 0f;
                }
                
                UpdateUI();
            }
        }
    }

    // Xử lý hồi phục bomb theo thời gian
    void HandleRecharge()
    {
        if (currentBombs < maxBombs)
        {
            rechargeTimer += Time.deltaTime;
            UpdateUI();

            if (rechargeTimer >= bombCooldown)
            {
                currentBombs++;
                rechargeTimer = 0f;
                UpdateUI();
            }
        }
    }

    // Cập nhật giao diện bomb
    void UpdateUI()
    {
        if (UIManager.Instance != null)
        {
            float progress = (currentBombs < maxBombs) ? (rechargeTimer / bombCooldown) : 1f;
            UIManager.Instance.UpdateBombUI(currentBombs, progress);
        }
    }

    // Thực hiện hành động ném bomb
    void ThrowBomb()
    {
        if (bombPrefab == null) return;

        Vector3 spawnPos = transform.position;
        if (throwPoint != null) spawnPos = throwPoint.position;

        GameObject bomb = Instantiate(bombPrefab, spawnPos, Quaternion.identity);
        Rigidbody2D rb = bomb.GetComponent<Rigidbody2D>();
        Collider2D bombCol = bomb.GetComponent<Collider2D>();
        Collider2D playerCol = GetComponent<Collider2D>();

        if (bombCol != null && playerCol != null)
        {
            Physics2D.IgnoreCollision(bombCol, playerCol);
        }

        if (rb != null)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;
            Vector2 direction = (mousePos - spawnPos).normalized;

            rb.AddForce(direction * throwForce, ForceMode2D.Impulse);
            
            float randomTorque = Random.Range(-1f, 1f) * rotationSpeed;
            rb.AddTorque(randomTorque, ForceMode2D.Impulse);
        }
    }
}
