using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Bomb Settings")]
    public GameObject bombPrefab;
    public Transform throwPoint; // Điểm ném bom (có thể dùng firePoint của súng hoặc tạo điểm riêng)
    public float throwForce = 10f;
    public float throwCooldown = 1f;
    public float rotationSpeed = 10f; // Tốc độ xoay

    private float lastThrowTime;

    void Update()
    {
        if (Time.timeScale == 0) return;

        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (Time.time >= lastThrowTime + throwCooldown)
            {
                ThrowBomb();
            }
        }
    }

    void ThrowBomb()
    {
        if (bombPrefab == null)
        {
            Debug.LogWarning("Chưa gán Bomb Prefab!");
            return;
        }

        lastThrowTime = Time.time;

        // Xác định vị trí ném
        Vector3 spawnPos = transform.position;
        if (throwPoint != null) spawnPos = throwPoint.position;

        GameObject bomb = Instantiate(bombPrefab, spawnPos, Quaternion.identity);
        Rigidbody2D rb = bomb.GetComponent<Rigidbody2D>();
        Collider2D bombCol = bomb.GetComponent<Collider2D>();
        Collider2D playerCol = GetComponent<Collider2D>();

        // Bỏ qua va chạm giữa Player và Bomb
        if (bombCol != null && playerCol != null)
        {
            Physics2D.IgnoreCollision(bombCol, playerCol);
        }

        if (rb != null)
        {
            // Tính hướng ném về phía chuột
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;
            Vector2 direction = (mousePos - spawnPos).normalized;

            rb.AddForce(direction * throwForce, ForceMode2D.Impulse);
            
            // Thêm lực xoay
            float randomTorque = Random.Range(-1f, 1f) * rotationSpeed;
            rb.AddTorque(randomTorque, ForceMode2D.Impulse);
        }
    }
}
