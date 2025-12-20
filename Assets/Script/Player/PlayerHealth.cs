using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 100f;
    private float currentHealth;
    private bool isInvulnerable = false;

    [Header("Knockback")]
    public float knockbackForce = 10f;
    public float knockbackDuration = 0.2f;

    [Header("Components")]
    public Animator anim;
    
    public event System.Action<float, float> OnHealthChanged;

    private Rigidbody2D rb;
    private PlayerMovement movementScript;
    private WeaponSwitcher weaponSwitcher;

    // Khởi tạo máu và các component
    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        movementScript = GetComponent<PlayerMovement>();
        weaponSwitcher = GetComponent<WeaponSwitcher>();

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    // Nhận sát thương và xử lý knockback
    public void TakeDamage(float damage, Vector2 hitPosition)
    {
        if (isInvulnerable || currentHealth <= 0) return;

        currentHealth -= damage;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        StartCoroutine(ImmunityRoutine());

        if (currentHealth <= 0) Die();
        else ApplyKnockback(hitPosition);
    }

    // Hồi máu
    public void Heal(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    // Tính toán hướng knockback
    void ApplyKnockback(Vector2 hitPosition)
    {
        if (movementScript != null)
        {
            Vector2 dir = (transform.position - (Vector3)hitPosition).normalized;
            dir = new Vector2(dir.x, 0.5f).normalized;
            StartCoroutine(KnockbackRoutine(dir));
        }
    }

    // Coroutine thực hiện lực đẩy lùi
    IEnumerator KnockbackRoutine(Vector2 dir)
    {
        movementScript.canMove = false;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(dir * knockbackForce, ForceMode2D.Impulse);
        yield return new WaitForSeconds(knockbackDuration);
        movementScript.canMove = true;
    }

    // Thời gian bất tử sau khi trúng đòn
    IEnumerator ImmunityRoutine()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(1.0f);
        isInvulnerable = false;
    }

    // Xử lý khi Player chết
    void Die()
    {
        if (anim != null) anim.SetTrigger("Die");

        if (movementScript != null)
        {
            movementScript.canMove = false;
            movementScript.enabled = false;
        }

        if (weaponSwitcher != null)
        {
            if (weaponSwitcher.weapon1 != null) weaponSwitcher.weapon1.SetActive(false);
            if (weaponSwitcher.weapon2 != null) weaponSwitcher.weapon2.SetActive(false);
            weaponSwitcher.enabled = false;
        }

        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
    }

    // Sự kiện Animation gọi khi chết xong
    public void OnDeathAnimationFinished()
    {
        bool canRespawn = false;
        if (GameManager.Instance != null)
        {
            canRespawn = GameManager.Instance.LoseLife();
        }
        StartCoroutine(DeathSequence(canRespawn));
    }

    // Chuỗi xử lý Fade màn hình và hồi sinh/Game Over
    IEnumerator DeathSequence(bool canRespawn)
    {
        // 1. Fade Out
        bool fadeComplete = false;
        if (UIManager.Instance != null) UIManager.Instance.FadeOut(1.0f, () => fadeComplete = true);
        else fadeComplete = true;
        yield return new WaitUntil(() => fadeComplete);

        // 2. Wait in Black
        yield return new WaitForSeconds(0.5f);

        // 3. Show Lives UI
        if (UIManager.Instance != null && GameManager.Instance != null)
        {
            int lives = GameManager.Instance.currentLives;
            UIManager.Instance.SetLivesText(lives + 1); // Show previous lives
            UIManager.Instance.SetLivesHolderActive(true);
            yield return new WaitForSeconds(0.5f);
            
            UIManager.Instance.SetLivesText(lives); // Show new lives
        }
        yield return new WaitForSeconds(2.0f);

        if (canRespawn)
        {
            // 4. Reset & Respawn
            if (UIManager.Instance != null) UIManager.Instance.SetLivesHolderActive(false);
            yield return new WaitForSeconds(0.5f);

            RespawnTransformation();
            ResetPlayerState();

            if (UIManager.Instance != null) UIManager.Instance.FadeIn(1.0f);
        }
        else
        {
            Debug.Log("[Game] GAME OVER");
            // Load EndScene if Game Over
            SceneManager.LoadScene("EndScene");
        }
    }

    // Di chuyển Player tới điểm hồi sinh gần nhất
    void RespawnTransformation()
    {
        GameObject[] points = GameObject.FindGameObjectsWithTag("Respawn");
        if (points.Length > 0)
        {
            GameObject closest = null;
            float minDst = Mathf.Infinity;
            foreach (var p in points)
            {
                float d = Vector3.Distance(p.transform.position, transform.position);
                if (d < minDst) { minDst = d; closest = p; }
            }
            if (closest != null) transform.position = closest.transform.position;
        }
    }

    // Reset lại trạng thái Player
    void ResetPlayerState()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        rb.simulated = true;
        if (movementScript != null)
        {
            movementScript.enabled = true;
            movementScript.canMove = true;
        }

        if (weaponSwitcher != null)
        {
            weaponSwitcher.enabled = true;
            weaponSwitcher.EquipWeaponAtIndex(1);
        }

        if (anim != null)
        {
            anim.Rebind();
            anim.Update(0f);
        }
    }
}