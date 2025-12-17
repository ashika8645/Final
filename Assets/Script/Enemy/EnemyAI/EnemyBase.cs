                                                    using UnityEngine;

public enum EnemyState { Idle, Patrol, Chase, Attack }

public class EnemyBase : MonoBehaviour
{
    [Header("Base Stats")]
    public float maxHealth = 100f;
    public float armor = 0f; 
    public float damage = 10f;
    public float moveSpeed = 3f;
    public float chaseSpeed = 5f;

    [Header("Detection")]
    public float detectionRange = 5f;
    public float attackRange = 1.5f;

    [Header("Attack Settings")]
    public float attackCooldown = 1.5f;
    public float postAttackDelay = 2.0f;

    [Header("Patrol Settings")]
    public float patrolWaitTime = 2f;
    public Transform groundCheck;
    public Transform wallCheck;
    public LayerMask groundLayer;
    public float checkDistance = 0.5f;

    [Header("Components")]
    public Animator anim;
    protected Rigidbody2D rb;
    protected Transform player;

    protected float currentHealth;
    protected float lastAttackTime;
    protected float patrolTimer;
    protected bool isFacingRight = true;
    protected EnemyState currentState;
    protected bool isDead = false;
    protected bool isBusy = false;

    // Cached values for optimization
    protected float sqrDetectionRange;
    protected float sqrAttackRange;

    // Initialize stats and references
    protected virtual void Start()
    {
        TryGetComponent(out rb);
        currentHealth = maxHealth;
        currentState = EnemyState.Patrol;
        patrolTimer = 0;
        lastAttackTime = -Mathf.Max(attackCooldown, postAttackDelay);

        sqrDetectionRange = detectionRange * detectionRange;
        sqrAttackRange = attackRange * attackRange;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    // Handle state machine logic
    protected virtual void Update()
    {
        if (isDead) return;

        if (isBusy) return;

        float sqrDistToPlayer = 9999f;
        if (player != null)
        {
            sqrDistToPlayer = (player.position - transform.position).sqrMagnitude;
        }

        switch (currentState)
        {
            case EnemyState.Patrol:
                PatrolLogic();
                if (player != null && sqrDistToPlayer < sqrDetectionRange)
                {
                    patrolTimer = 0;
                    SwitchState(EnemyState.Chase);
                }
                break;

            case EnemyState.Chase:
                if (player == null)
                {
                    SwitchState(EnemyState.Patrol);
                    break;
                }
                ChaseLogic();
                if (sqrDistToPlayer > sqrDetectionRange * 2.25f) SwitchState(EnemyState.Patrol); 
                if (sqrDistToPlayer <= sqrAttackRange) SwitchState(EnemyState.Attack);
                break;

            case EnemyState.Attack:
                if (player == null)
                {
                    SwitchState(EnemyState.Patrol);
                    break;
                }
                AttackLogic(sqrDistToPlayer);
                if (sqrDistToPlayer > sqrAttackRange)
                {
                    if (Time.time >= lastAttackTime + postAttackDelay)
                        SwitchState(EnemyState.Chase);
                }
                break;
        }
        UpdateAnimation();
    }

    // Execute patrol behavior
    protected virtual void PatrolLogic()
    {
        if (patrolTimer > 0)
        {
            patrolTimer -= Time.deltaTime;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            if (patrolTimer <= 0) Flip();
            return;
        }

        rb.linearVelocity = new Vector2((isFacingRight ? 1 : -1) * moveSpeed, rb.linearVelocity.y);

        bool isGrounded = Physics2D.Raycast(groundCheck.position, Vector2.down, checkDistance, groundLayer);
        bool isWallAhead = Physics2D.Raycast(wallCheck.position, isFacingRight ? Vector2.right : Vector2.left, checkDistance, groundLayer);

        if (!isGrounded || isWallAhead)
        {
            rb.linearVelocity = Vector2.zero; 
            patrolTimer = patrolWaitTime;     
        }
    }

    // Execute chase behavior
    protected virtual void ChaseLogic()
    {
        if (player.position.x > transform.position.x && !isFacingRight) Flip();
        else if (player.position.x < transform.position.x && isFacingRight) Flip();
        rb.linearVelocity = new Vector2((isFacingRight ? 1 : -1) * chaseSpeed, rb.linearVelocity.y);
    }

    // Handle attack initiation
    protected virtual void AttackLogic(float sqrDistanceToTarget)
    {
        rb.linearVelocity = Vector2.zero;
        if (Time.time >= lastAttackTime + attackCooldown && sqrDistanceToTarget <= sqrAttackRange)
        {
            lastAttackTime = Time.time;
            PerformAttack();
        }
    }

    // Trigger attack animation
    public virtual void PerformAttack()
    {
        anim.SetTrigger("Attack");
    }

    // Placeholder for attack event (animation event)
    public virtual void AttackEvent()
    {
    }

    // Apply damage to enemy
    public virtual void TakeDamage(float damage)
    {
        if (isDead) return;
        
        float reductionPercent = Mathf.Clamp(armor, 0f, 100f) / 100f;
        float finalDamage = damage * (1f - reductionPercent);
        
        if (armor < 100f) finalDamage = Mathf.Max(1f, finalDamage);
        
        currentHealth -= finalDamage;
        if (currentHealth <= 0) Die();
    }

    // Handle enemy death
    protected virtual void Die()
    {
        isDead = true;
        anim.SetTrigger("Die");
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Dynamic; 

        Collider2D myCol = GetComponent<Collider2D>();
        if (myCol != null)
        {
            myCol.enabled = true; 
            
            if (player != null)
            {
                Collider2D playerCol = player.GetComponent<Collider2D>();
                if (playerCol != null)
                {
                    Physics2D.IgnoreCollision(myCol, playerCol);
                }
            }
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(500);
        }

        this.enabled = false;
        Destroy(gameObject, 5f);
    }

    // Transition to a new state
    protected void SwitchState(EnemyState newState) => currentState = newState;

    // Flip enemy direction
    protected void Flip()
    {
        isFacingRight = !isFacingRight;
        transform.Rotate(0f, 180f, 0f);
    }

    // Update animation parameters
    protected virtual void UpdateAnimation()
    {
        anim.SetBool("IsMoving", Mathf.Abs(rb.linearVelocity.x) > 0.1f);
    }

    // Draw debug gizmos
    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        if (groundCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * checkDistance);
        }
        if (wallCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(wallCheck.position, wallCheck.position + (isFacingRight ? Vector3.right : Vector3.left) * checkDistance);
        }
    }
}