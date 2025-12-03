using UnityEngine;

public class EnemyBomb : MonoBehaviour
{
    [Header("Bomb Stats")]
    public float damage = 20f;
    public float explosionRadius = 2.5f;
    public float timeToExplode = 3f;
    public GameObject explosionEffect;
    public LayerMask targetLayer;

    private bool hasExploded = false;

    void Start()
    {
        Destroy(gameObject, timeToExplode);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Enemy") && !hasExploded)
        {
            Explode();
        }
    }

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

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}