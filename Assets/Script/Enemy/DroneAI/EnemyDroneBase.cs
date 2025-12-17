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
        if (xVelocity > 0 && !isFacingRight) Flip();
        else if (xVelocity < 0 && isFacingRight) Flip();
    }

    // Handle drone crash logic
    protected override void Die()
    {
        isDead = true;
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
        }

        Destroy(gameObject, 3f);
    }
}