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
    public float chaseRange = 5f; // Max distance to keep chasing
    public LayerMask targetLayer; 
    
    [Header("Blast Settings")]
    public float blastRadius = 3f;
    public GameObject explosionEffect;

    [Header("Collision Settings")]
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Transform target;
    
    private Collider2D[] hitResults = new Collider2D[10];

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
        if (type == BulletType.Chase) FindNearestTarget();
    }

    void FixedUpdate()
    {
        if (type == BulletType.Chase && target != null)
        {
            float distance = Vector2.Distance(transform.position, target.position);
            if (distance > chaseRange)
            {
                target = null; // Stop chasing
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
             // Fly straight if no target or normal bullet
             rb.linearVelocity = transform.right * chaseSpeed; // Ensure speed is maintained
        }
    }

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

    void OnTriggerEnter2D(Collider2D other)
    {
        // Bỏ qua va chạm với đạn khác
        if (other.CompareTag("Bullet")) return;

        // 1. Va chạm với Tường
        if (((1 << other.gameObject.layer) & groundLayer) != 0)
        {
            DestroyBullet();
            return;
        }

        // 2. Va chạm với Mục tiêu (Dựa theo Tag)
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

    void DealDamage(GameObject obj)
    {
        // Check Enemy
        if (obj.TryGetComponent(out EnemyBase enemy))
        {
            enemy.TakeDamage(damage);
            return;
        }

        // Check Player
        if (obj.TryGetComponent(out PlayerHealth player))
        {
            player.TakeDamage(damage, transform.position);
        }
    }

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

    void DestroyBullet()
    {
        if (explosionEffect != null && type == BulletType.Blast)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}