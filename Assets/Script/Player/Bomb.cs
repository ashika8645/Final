using UnityEngine;

public class Bomb : MonoBehaviour
{
    [Header("Bomb Settings")]
    public float explosionRadius = 3f;
    public float damage = 50f;
    public float fuseTime = 3f; // Thời gian tự nổ nếu không va chạm
    public GameObject explosionVFX; // Hiệu ứng nổ

    private bool hasExploded = false;

    void Start()
    {
        // Tự hủy sau một thời gian nếu không va chạm
        Invoke(nameof(Explode), fuseTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasExploded) return;
        Explode();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasExploded) return;
        // Avoid exploding on Player itself (already ignored via physics but good to double check) or irrelevant triggers like zones
        if (other.CompareTag("Player") || other.isTrigger) 
        {
            // If it's an enemy trigger (hitbox), we SHOULD explode. 
            // Often Enemies have a Trigger Collider for hitbox.
            if (other.GetComponent<EnemyBase>()) 
            {
                 Explode();
                 return;
            }
            // Ignore other triggers (Zone, etc)
            return; 
        }
        Explode();
    }

    void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        // Tạo hiệu ứng nổ
        if (explosionVFX != null)
        {
            Instantiate(explosionVFX, transform.position, Quaternion.identity);
        }

        // Gây sát thương
        Collider2D[] hitObjects = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D obj in hitObjects)
        {
            // Kiểm tra nếu là Enemy
            EnemyBase enemy = obj.GetComponent<EnemyBase>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
            
            // Có thể thêm logic đẩy lùi (AddForce) tại đây nếu muốn
        }

        // Hủy object bom
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
