using UnityEngine;

public class EnemyDroneBase : EnemyBase
{
    [Header("Drone Movement")]
    public float flySpeed = 3f;
    public Transform[] waypoints;
    private int currentWaypointIndex = 0;

    // Initialize with zero gravity
    protected override void Start()
    {
        base.Start();
        rb.gravityScale = 0; 
    }

    // Execute flying patrol logic
    protected override void PatrolLogic()
    {
        if (waypoints.Length == 0) return;

        Transform targetPoint = waypoints[currentWaypointIndex];
        Vector2 direction = (targetPoint.position - transform.position).normalized;

        rb.linearVelocity = direction * flySpeed;
        CheckFlip(direction.x);

        if (Vector2.Distance(transform.position, targetPoint.position) < 0.2f)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }

    // Execute flying chase logic
    protected override void ChaseLogic()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * flySpeed;
        CheckFlip(direction.x);
    }

    // Flip sprite based on velocity
    protected void CheckFlip(float xVelocity)
    {
        if (Mathf.Abs(xVelocity) > 0.1f)
        {
            if (xVelocity > 0 && !isFacingRight) Flip();
            else if (xVelocity < 0 && isFacingRight) Flip();
        }
    }

    // Handle drone crash logic
    protected override void Die()
    {
        if (isDead) return;
        isDead = true;
        
        InvokeOnDeath();

        this.enabled = false; 

        anim.SetTrigger("Die");

        rb.linearVelocity = Vector2.zero; 
        rb.gravityScale = 0.25f;           
        rb.bodyType = RigidbodyType2D.Dynamic;

        rb.AddTorque(Random.Range(-200f, 200f));

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = true;
            col.isTrigger = false; 
            
             if (player != null)
            {
                Collider2D playerCol = player.GetComponent<Collider2D>();
                if (playerCol != null) Physics2D.IgnoreCollision(col, playerCol);
            }
        }

        // Loot Drop
        if (lootPrefabs != null && lootPrefabs.Length > 0)
        {
            float randomValue = Random.Range(0f, 100f);
            if (randomValue <= dropChance)
            {
                if (dropAllLoot)
                {
                    foreach (var item in lootPrefabs) SpawnLootItem(item);
                }
                else
                {
                    int randomIndex = Random.Range(0, lootPrefabs.Length);
                    SpawnLootItem(lootPrefabs[randomIndex]);
                }
            }
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(500);
            GameManager.Instance.AddKill();
        }

        Destroy(gameObject, 3f);
    }
}