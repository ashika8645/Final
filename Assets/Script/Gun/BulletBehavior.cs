using UnityEngine;

public enum BulletType { Normal, Chase, Blast }

[RequireComponent(typeof(Rigidbody2D))]
public class BulletBehavior : MonoBehaviour
{
    [Header("Bullet Settings")]
    public BulletType type;
    public string targetTag = "Enemy"; 
    public float damage = 10f;
    public float lifeTime = 3f;

    [Header("Chase Settings")]
    public float chaseSpeed = 15f;
    public float rotateSpeed = 200f;
    public float detectRadius = 5f;
    public float chaseRange = 5f; 
    public LayerMask targetLayer; 
    
    [Header("Blast Settings")]
    public float blastRadius = 3f;
    public GameObject explosionEffect;

    [Header("Collision Settings")]
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Transform target;
    
    private Collider2D[] hitResults = new Collider2D[10];

    // Initialize rigidbody
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Initialize bio and schedule destruction
    void Start()
    {
        Destroy(gameObject, lifeTime);
        if (type == BulletType.Chase) FindNearestTarget();
    }

    // Handle bullet movement logic
    void FixedUpdate()
    {
        if (type == BulletType.Chase && target != null)
        {
            float distance = Vector2.Distance(transform.position, target.position);
            if (distance > chaseRange)
            {
                target = null; 
            }
            else
            {
                Vector2 direction = (Vector2)target.position - rb.position;
                direction.Normalize();
                float rotateAmount = Vector3.Cross(direction, transform.right).z;
                rb.angularVelocity = -rotateAmount * rotateSpeed;
            }
            
            rb.linearVelocity = transform.right * chaseSpeed;
        }
        else
        {
             rb.linearVelocity = transform.right * chaseSpeed; 
        }
    }

    // Locate the nearest valid target
    void FindNearestTarget()
    {
        int hitCount = 0;
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, detectRadius, targetLayer);
        hitCount = colliders.Length;
        float shortestDistance = Mathf.Infinity;
        Transform nearestTarget = null;

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D obj = colliders[i];
            if (obj.CompareTag(targetTag))
            {
                float distance = Vector2.Distance(transform.position, obj.transform.position);
                if (distance < shortestDistance)
                {
                    shortestDistance = distance;
                    nearestTarget = obj.transform;
                }
            }
        }
        target = nearestTarget;
    }

    // Handle collision events
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet")) return;

        if (((1 << other.gameObject.layer) & groundLayer) != 0)
        {
            DestroyBullet();
            return;
        }

        if (other.CompareTag(targetTag))
        {
            if (type == BulletType.Blast)
            {
                Explode();
            }
            else
            {
                DealDamage(other.gameObject);
            }
            DestroyBullet();
        }
    }

    // Apply damage to the target
    void DealDamage(GameObject obj)
    {
        if (obj.TryGetComponent(out EnemyBase enemy))
        {
            enemy.TakeDamage(damage);
            return;
        }

        if (obj.TryGetComponent(out PlayerHealth player))
        {
            player.TakeDamage(damage, transform.position);
        }
    }

    // Handle area of effect damage
    void Explode()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, blastRadius, targetLayer);
        int hitCount = colliders.Length;
        for (int i = 0; i < hitCount; i++)
        {
            Collider2D obj = colliders[i];
            if (obj.CompareTag(targetTag))
            {
                DealDamage(obj.gameObject);
            }
        }
    }

    // Destroy the bullet object
    void DestroyBullet()
    {
        if (explosionEffect != null && type == BulletType.Blast)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}