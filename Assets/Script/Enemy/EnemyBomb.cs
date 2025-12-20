using UnityEngine;

public class EnemyBomb : MonoBehaviour
{
    [Header("Bomb Stats")]
    public float damage = 20f;
    public float explosionRadius = 2.5f;
    public float timeToExplode = 3f;
    public GameObject explosionEffect;
    public LayerMask targetLayer;

    [Header("Explosion Trigger")]
    public bool explodeOnContact = true;

    private bool hasExploded = false;
    private int bounceCount = 0;

    // Hẹn giờ nổ
    void Start()
    {
        Invoke(nameof(Explode), timeToExplode);
    }

    // Xử lý nổ khi va chạm Player hoặc nảy 2 lần
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasExploded) return;

        if (collision.gameObject.CompareTag("Player") || collision.gameObject.GetComponent<PlayerHealth>() != null)
        {
            if (explodeOnContact)
            {
                Explode();
            }
            return;
        }
        
        bounceCount++;
        if (bounceCount >= 2)
        {
            Explode(); 
        }
    }

    // Gây sát thương nổ diện rộng
    void Explode()
    {
        hasExploded = true;

        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius, targetLayer);
        foreach (Collider2D hit in hits)
        {
            PlayerHealth pHealth = hit.GetComponent<PlayerHealth>();
            if (pHealth != null)
            {
                pHealth.TakeDamage(damage, transform.position);
            }
        }

        Destroy(gameObject);
    }

    // Vẽ Gizmos phạm vi nổ
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}