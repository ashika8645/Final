using UnityEngine;

public class Bomb : MonoBehaviour
{
    [Header("Bomb Settings")]
    public float explosionRadius = 3f;
    public float damage = 50f;
    public float fuseTime = 3f; // Thời gian tự nổ nếu không va chạm
    public GameObject explosionVFX; // Hiệu ứng nổ

    private bool hasExploded = false;

    // Tự hủy sau một thời gian nếu không va chạm
    void Start()
    {
        Invoke(nameof(Explode), fuseTime);
    }

    // Nổ khi va chạm vật lý
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasExploded) return;
        Explode();
    }

    // Nổ khi va chạm Trigger (đặc biệt là Enemy)
    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasExploded) return;
        
        if (other.CompareTag("Player") || other.isTrigger) 
        {
            if (other.GetComponent<EnemyBase>()) 
            {
                 Explode();
                 return;
            }
            return; 
        }
        Explode();
    }

    // Gây nổ, tạo effect và sát thương
    void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        if (explosionVFX != null)
        {
            Instantiate(explosionVFX, transform.position, Quaternion.identity);
        }

        Collider2D[] hitObjects = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D obj in hitObjects)
        {
            EnemyBase enemy = obj.GetComponent<EnemyBase>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }

        Destroy(gameObject);
    }

    // Vẽ Gizmos bán kính nổ
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
