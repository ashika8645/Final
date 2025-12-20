using UnityEngine;

public class AbyssGuardian : EnemyBase
{
    [Header("Boss Stats")]
    public float meleeRange = 1.5f;
    public float rangedRange = 8f;
    public float decisionCooldown = 2.0f; 
    public float rangeAttackCooldown = 4.0f; 

    [Header("Special Move")]
    public float specialRadius = 4f;
    public float specialDamage = 20f;
    public GameObject specialVFX;

    [Header("Bullet")]
    public float bulletSpeed = 10f;
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("Melee")]
    public Transform meleeAttackPoint; 
    public float meleeAttackRadius = 1f;

    private float lastDecisionTime;
    private float lastRangeAttackTime = -99f; 
    private bool hasEnraged = false; 
    private bool canMakeDecision => Time.time >= lastDecisionTime + decisionCooldown;
    
    private bool isAttacking = false;
    private bool isInvulnerable = false; 
    private float attackStartTime; 

    // Khởi tạo Boss và thanh máu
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

    // Ẩn thanh máu khi Boss tắt
    private void OnDisable()
    {
        if (UIManager.Instance != null) UIManager.Instance.SetBossHealthActive(false);
    }

    // Vòng lặp Logic chính của Boss
    protected override void Update()
    {
        if (isDead) return;

        if (isAttacking) 
        {
            if (Time.time - attackStartTime > 3.0f) FinishAction();
            return; 
        }

        UpdateBlackboard();
        UpdateBossAnimation(); 

        if (!hasEnraged && currentHealth <= maxHealth * 0.5f)
        {
            PerformSpecialMove(); 
            return;
        }

        if (canMakeDecision) AI_DecisionLogic();
    }

    // Cập nhật hướng nhìn theo Player
    void UpdateBlackboard()
    {
        if (player == null || isAttacking) return;
        if (Mathf.Abs(player.position.x - transform.position.x) > 0.5f)
        {
            if (player.position.x > transform.position.x && !isFacingRight) Flip();
            else if (player.position.x < transform.position.x && isFacingRight) Flip();
        }
    }

    // Cập nhật Animation di chuyển
    void UpdateBossAnimation()
    {
        anim.SetBool("IsMoving", rb.linearVelocity.sqrMagnitude > 0.1f);
    }

    // Quyết định hành động dựa trên khoảng cách
    void AI_DecisionLogic()
    {
        float dist = Vector2.Distance(transform.position, player.position);

        if (dist <= meleeRange) EngageMelee();
        else if (dist <= rangedRange)
        {
            if (Time.time < lastRangeAttackTime + rangeAttackCooldown) ChaseLogic();
            else if (Random.value > 0.4f) EngageRanged();
            else ChaseLogic(); 
        }
        else ChaseLogic(); 
    }

    // Thực hiện chiêu đặc biệt (Hóa điên)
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
    }

    // Thực hiện tấn công cận chiến
    void EngageMelee()
    {
        isAttacking = true;
        attackStartTime = Time.time;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("AttackMelee");
    }

    // Thực hiện tấn công tầm xa
    void EngageRanged()
    {
        isAttacking = true;
        lastRangeAttackTime = Time.time;
        attackStartTime = Time.time;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("AttackRange");
    }

    // Gây sát thương diện rộng (Animation Event)
    public void DealAOEDamage()
    {
        if (specialVFX != null) Instantiate(specialVFX, transform.position, Quaternion.identity);
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, specialRadius);
        foreach (var col in hits)
        {
            if (col.CompareTag("Player") && col.TryGetComponent(out PlayerHealth h))
                h.TakeDamage(specialDamage, transform.position);
        }
    }

    // Kích hoạt vùng sát thương cận chiến (Animation Event)
    public void EnableHitbox()
    {
        Collider2D hit = Physics2D.OverlapCircle(meleeAttackPoint.position, meleeAttackRadius, LayerMask.GetMask("Player"));
        if (hit != null && hit.TryGetComponent(out PlayerHealth h))
            h.TakeDamage(damage, transform.position);
    }

    // Bắn đạn (Animation Event)
    public void ShootProjectile()
    {
        SoundManager.PlaySoundRandom(SoundType.Shoot, 0.9f, 1.1f);
        if (projectilePrefab == null || firePoint == null) return;

        if (Random.Range(0, 2) == 0) StartCoroutine(FireBurstRoutine());
        else FireShotgun();
    }

    // Coroutine bắn loạt 3 viên
    System.Collections.IEnumerator FireBurstRoutine()
    {
        for (int i = 0; i < 3; i++)
        {
            CreateBullet(ApplySpread(GetDirectionToPlayer(), Random.Range(-7f, 7f)));
            yield return new WaitForSeconds(0.15f); 
        }
    }

    // Bắn chùm đạn tỏa ra
    void FireShotgun()
    {
        Vector2 center = GetDirectionToPlayer();
        CreateBullet(center); 
        CreateBullet(ApplySpread(center, 15f)); 
        CreateBullet(ApplySpread(center, -15f)); 
    }

    // Lấy hướng bắn về phía Player
    Vector2 GetDirectionToPlayer()
    {
        if (player != null)
        {
            Vector2 dir = (player.position - firePoint.position).normalized;
            if (isFacingRight && dir.x < 0) return Vector2.right;
            if (!isFacingRight && dir.x > 0) return Vector2.left;
            return dir;
        }
         return isFacingRight ? Vector2.right : Vector2.left;
    }

    // Tính toán góc lệch đạn
    Vector2 ApplySpread(Vector2 dir, float angle) => Quaternion.Euler(0, 0, angle) * dir;

    // Tạo viên đạn và gán thông số
    void CreateBullet(Vector2 dir)
    {
        if (projectilePrefab == null || firePoint == null) return;
        SoundManager.PlaySoundRandom(SoundType.Shoot, 0.9f, 1.1f, 1f, firePoint.position);

        GameObject b = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        b.transform.rotation = Quaternion.Euler(0, 0, angle);

        if (b.TryGetComponent(out BulletBehavior bb))
        {
            bb.targetTag = "Player";
            bb.targetLayer = LayerMask.GetMask("Player");
            bb.damage = damage; 
        }
        if (b.TryGetComponent(out Rigidbody2D r)) r.linearVelocity = dir * bulletSpeed;
    }

    // Kết thúc hành động tấn công
    public void FinishAction()
    {
        isAttacking = false;
        isInvulnerable = false; 
        lastDecisionTime = Time.time; 
        rb.linearVelocity = Vector2.zero;
    }
    
    // Nhận sát thương (có kiểm tra bất tử)
    public override void TakeDamage(float damage)
    {
        if (isInvulnerable) return; 
        base.TakeDamage(damage);
        if (UIManager.Instance != null) UIManager.Instance.UpdateBossHealth(currentHealth, maxHealth);
    }

    // Vẽ Gizmos debug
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
