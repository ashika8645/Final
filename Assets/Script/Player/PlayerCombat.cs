using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Bomb Settings")]
    public GameObject bombPrefab;
    public Transform throwPoint; // Điểm ném bom
    public float throwForce = 10f;
    public float throwCooldown = 1f;
    public float rotationSpeed = 10f; // Tốc độ xoay

    private float lastThrowTime;

    // Kiểm tra Input ném bom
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

    // Thực hiện logic ném bom
    void ThrowBomb()
    {
        if (bombPrefab == null)
        {
            Debug.LogWarning("Chưa gán Bomb Prefab!");
            return;
        }

        lastThrowTime = Time.time;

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
