using UnityEngine;

public enum EnemyState { Patrol, Chase, Attack }

public class EnemyBase : MonoBehaviour
{
    [Header("Base Stats")]
    public float maxHealth = 100f;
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
    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        currentState = EnemyState.Patrol;
        patrolTimer = 0;
        lastAttackTime = -Mathf.Max(attackCooldown, postAttackDelay);

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    protected virtual void Update()
    {
        if (isDead) return;

        if (isBusy) return;

        float distToPlayer = 9999f;
        if (player != null)
        {
            distToPlayer = Vector2.Distance(transform.position, player.position);
        }

        switch (currentState)
        {
            case EnemyState.Patrol:
                PatrolLogic();
                // Chỉ chuyển sang Chase nếu Player tồn tại
                if (player != null && distToPlayer < detectionRange)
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
                if (distToPlayer > detectionRange * 1.5f) SwitchState(EnemyState.Patrol);
                if (distToPlayer <= attackRange) SwitchState(EnemyState.Attack);
                break;

            case EnemyState.Attack:
                if (player == null)
                {
                    SwitchState(EnemyState.Patrol);
                    break;
                }
                AttackLogic(distToPlayer);
                if (distToPlayer > attackRange)
                {
                    if (Time.time >= lastAttackTime + postAttackDelay)
                        SwitchState(EnemyState.Chase);
                }
                break;
        }
        UpdateAnimation();
    }

    protected virtual void PatrolLogic()
    {
        // Đang trong thời gian chờ quay đầu
        if (patrolTimer > 0)
        {
            patrolTimer -= Time.deltaTime;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            if (patrolTimer <= 0) Flip();
            return;
        }

        // Di chuyển
        rb.linearVelocity = new Vector2((isFacingRight ? 1 : -1) * moveSpeed, rb.linearVelocity.y);

        // Raycast kiểm tra
        bool isGrounded = Physics2D.Raycast(groundCheck.position, Vector2.down, checkDistance, groundLayer);
        bool isWallAhead = Physics2D.Raycast(wallCheck.position, isFacingRight ? Vector2.right : Vector2.left, checkDistance, groundLayer);

        if (!isGrounded || isWallAhead)
        {
            rb.linearVelocity = Vector2.zero; // Dừng lại
            patrolTimer = patrolWaitTime;     // Bắt đầu chờ
        }
    }

    protected virtual void ChaseLogic()
    {
        if (player.position.x > transform.position.x && !isFacingRight) Flip();
        else if (player.position.x < transform.position.x && isFacingRight) Flip();
        rb.linearVelocity = new Vector2((isFacingRight ? 1 : -1) * chaseSpeed, rb.linearVelocity.y);
    }

    protected virtual void AttackLogic(float distanceToTarget)
    {
        rb.linearVelocity = Vector2.zero;
        if (Time.time >= lastAttackTime + attackCooldown && distanceToTarget <= attackRange)
        {
            lastAttackTime = Time.time;
            PerformAttack();
        }
    }

    public virtual void PerformAttack()
    {
        anim.SetTrigger("Attack");
    }

    public virtual void AttackEvent()
    {
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        anim.SetTrigger("Hit");
        if (currentHealth <= 0) Die();
    }

    protected virtual void Die()
    {
        isDead = true;
        anim.SetTrigger("Die");
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
        Destroy(gameObject, 5f);
    }

    protected void SwitchState(EnemyState newState) => currentState = newState;

    protected void Flip()
    {
        isFacingRight = !isFacingRight;
        transform.Rotate(0f, 180f, 0f);
    }

    protected virtual void UpdateAnimation()
    {
        anim.SetBool("IsMoving", Mathf.Abs(rb.linearVelocity.x) > 0.1f);
    }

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