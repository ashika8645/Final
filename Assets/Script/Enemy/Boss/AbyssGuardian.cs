using UnityEngine;

public class AbyssGuardian : EnemyBase
{
    [Header("Boss Specifics")]
    public float meleeRange = 1.5f;
    public float rangedRange = 8f;
    public float decisionCooldown = 2.0f; 
    public float rangeAttackCooldown = 4.0f; 

    [Header("Special Move (Enrage)")]
    public float specialRadius = 4f;
    public float specialDamage = 20f;
    public GameObject specialVFX;

    [Header("Shooting Stats")]
    public float bulletSpeed = 10f;

    [Header("Combat Prefabs")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public Transform meleeAttackPoint; 
    public float meleeAttackRadius = 1f;

    private float lastDecisionTime;
    private float lastRangeAttackTime = -99f; 
    private bool hasEnraged = false; 
    private bool canMakeDecision => Time.time >= lastDecisionTime + decisionCooldown;
    
    private bool isAttacking = false;
    private bool isInvulnerable = false; 
    private float attackStartTime; 

    // Initialize boss state and UI
    protected override void Start()
    {
        base.Start();
        currentState = EnemyState.Idle;
        lastDecisionTime = Time.time;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetBossHealthActive(true);
            UIManager.Instance.UpdateBossHealth(currentHealth, maxHealth);
        }
    }

    // Disable boss UI when inactive
    private void OnDisable()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetBossHealthActive(false);
        }
    }

    // Main update loop for boss logic
    protected override void Update()
    {
        if (isDead) return;

        if (isAttacking) 
        {
            if (Time.time - attackStartTime > 3.0f) 
            {
                Debug.LogWarning("AbyssGuardian: Attack Stuck Failsafe Triggered!");
                FinishAction();
            }
            return; 
        }

        UpdateBlackboard();
        UpdateBossAnimation(); 

        if (!hasEnraged && currentHealth <= maxHealth * 0.5f)
        {
            PerformSpecialMove(); 
            return;
        }

        if (canMakeDecision)
        {
            AI_DecisionLogic();
        }
    }

    // Update orientation based on player position
    void UpdateBlackboard()
    {
        if (player == null) return;

        if (!isAttacking)
        {
            if (player.position.x > transform.position.x && !isFacingRight) Flip();
            else if (player.position.x < transform.position.x && isFacingRight) Flip();
        }
    }

    // Update animation states
    void UpdateBossAnimation()
    {
        bool isMoving = rb.linearVelocity.sqrMagnitude > 0.1f;
        anim.SetBool("IsMoving", isMoving);
    }

    // Determine next action based on distance to player
    void AI_DecisionLogic()
    {
        float distToPlayer = Vector2.Distance(transform.position, player.position);

        if (distToPlayer <= meleeRange)
        {
            EngageMelee();
            return;
        }
        else if (distToPlayer <= rangedRange)
        {
            if (Time.time < lastRangeAttackTime + rangeAttackCooldown)
            {
                ChaseLogic();
                return;
            }

            float randomChoice = Random.value;
            if (randomChoice > 0.4f)
            {
                EngageRanged();
            }
            else
            {
                ChaseLogic(); 
            }
            return;
        }
        else 
        {
            ChaseLogic(); 
        }
    }

    // Execute special enrage move
    void PerformSpecialMove()
    {
        isAttacking = true; 
        isInvulnerable = true; 
        attackStartTime = Time.time;
        hasEnraged = true;
        
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("Special");
        
        currentHealth = maxHealth;
        if (UIManager.Instance != null) UIManager.Instance.UpdateBossHealth(currentHealth, maxHealth);
        
        Debug.Log("AbyssGuardian: ENRAGED! Health restored & Immune to damage.");
    }

    // trigger melee attack
    void EngageMelee()
    {
        isAttacking = true;
        attackStartTime = Time.time;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("AttackMelee");
    }

    // Trigger ranged attack
    void EngageRanged()
    {
        isAttacking = true;
        lastRangeAttackTime = Time.time;
        attackStartTime = Time.time;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("AttackRange");
    }

    // Deal damage to players in special radius
    public void DealAOEDamage()
    {
        if (specialVFX != null) Instantiate(specialVFX, transform.position, Quaternion.identity);

        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(transform.position, specialRadius);
        foreach (Collider2D col in hitPlayers)
        {
            if (col.CompareTag("Player"))
            {
                 if (col.TryGetComponent(out PlayerHealth pHealth))
                 {
                     pHealth.TakeDamage(specialDamage, transform.position);
                 }
            }
        }
    }

    // Deal damage to player in melee range
    public void EnableHitbox()
    {
        Collider2D hitPlayer = Physics2D.OverlapCircle(meleeAttackPoint.position, meleeAttackRadius, LayerMask.GetMask("Player"));
        if (hitPlayer != null && hitPlayer.TryGetComponent(out PlayerHealth pHealth))
        {
            pHealth.TakeDamage(damage, transform.position);
        }
    }

    // Fire projectiles based on random selection
    public void ShootProjectile()
    {
        SoundManager.PlaySoundRandom(SoundType.Shoot, 0.9f, 1.1f);

        if (projectilePrefab == null || firePoint == null) return;

        int mode = Random.Range(0, 2); 
        
        if (mode == 0)
        {
            StartCoroutine(FireBurstRoutine());
        }
        else
        {
            FireShotgun();
        }
    }

    // Coroutine for burst fire mode
    System.Collections.IEnumerator FireBurstRoutine()
    {
        for (int i = 0; i < 3; i++)
        {
            float randomSpread = Random.Range(-7f, 7f);
            Vector2 spreadDir = ApplySpread(GetDirectionToPlayer(), randomSpread);
            
            CreateBullet(spreadDir);
            yield return new WaitForSeconds(0.15f); 
        }
    }

    // Fire multiple bullets in a spread
    void FireShotgun()
    {
        Vector2 centerDir = GetDirectionToPlayer();
        
        CreateBullet(centerDir); 
        CreateBullet(ApplySpread(centerDir, 15f)); 
        CreateBullet(ApplySpread(centerDir, -15f)); 
    }

    // Calculate direction to player
    Vector2 GetDirectionToPlayer()
    {
        if (player != null)
        {
            return (player.position - firePoint.position).normalized;
        }
         return isFacingRight ? Vector2.right : Vector2.left;
    }

    // Apply angle spread to a direction
    Vector2 ApplySpread(Vector2 dir, float angleDeg)
    {
        return Quaternion.Euler(0, 0, angleDeg) * dir;
    }

    // Instantiate and launch a bullet
    void CreateBullet(Vector2 dir)
    {
        if (projectilePrefab == null || firePoint == null) return;
        
        SoundManager.PlaySoundRandom(SoundType.Shoot, 0.9f, 1.1f, 1f, firePoint.position);

        GameObject bullet = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);

        if (bullet.TryGetComponent(out BulletBehavior bb))
        {
            bb.targetTag = "Player";
            bb.targetLayer = LayerMask.GetMask("Player");
            bb.damage = damage; 
        }

        if (bullet.TryGetComponent(out Rigidbody2D rbBullet))
        {
            rbBullet.linearVelocity = dir * bulletSpeed;
        }
    }

    // Reset attack state
    public void FinishAction()
    {
        isAttacking = false;
        isInvulnerable = false; 
        lastDecisionTime = Time.time; 
        rb.linearVelocity = Vector2.zero;
    }
    
    // Handle taking damage with immunity check
    public override void TakeDamage(float damage)
    {
        if (isInvulnerable) return; 

        base.TakeDamage(damage);
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateBossHealth(currentHealth, maxHealth);
        }
    }

    // Draw gizmos for debugging
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, specialRadius);
        
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, rangedRange);

        if (meleeAttackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(meleeAttackPoint.position, meleeAttackRadius);
        }
    }
}
