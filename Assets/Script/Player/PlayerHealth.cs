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

    // Khởi tạo trạng thái ban đầu
    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        movementScript = GetComponent<PlayerMovement>();
        weaponSwitcher = GetComponent<WeaponSwitcher>();

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    // Xử lý khi nhận sát thương
    public void TakeDamage(float damage, Vector2 hitPosition)
    {
        if (isInvulnerable || currentHealth <= 0) return;

        currentHealth -= damage;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        StartCoroutine(ImmunityRoutine());

        if (currentHealth <= 0) Die();
        else ApplyKnockback(hitPosition);
    }

    // Xử lý chết ngay lập tức
    public void InstantDeath()
    {
        if (currentHealth <= 0) return;

        currentHealth = 0;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        Die();
    }

    // Hồi máu cho nhân vật
    public void Heal(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    // Áp dụng lực đẩy lùi khi trúng đòn
    void ApplyKnockback(Vector2 hitPosition)
    {
        if (movementScript != null)
        {
            Vector2 dir = (transform.position - (Vector3)hitPosition).normalized;
            dir = new Vector2(dir.x, 0.5f).normalized;
            StartCoroutine(KnockbackRoutine(dir));
        }
    }

    // Coroutine thực hiện đẩy lùi
    IEnumerator KnockbackRoutine(Vector2 dir)
    {
        movementScript.canMove = false;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(dir * knockbackForce, ForceMode2D.Impulse);
        yield return new WaitForSeconds(knockbackDuration);
        movementScript.canMove = true;
    }

    // Thời gian bất tử tạm thời
    IEnumerator ImmunityRoutine()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(1.0f);
        isInvulnerable = false;
    }

    // Xử lý logic khi chết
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

    // Sự kiện khi hoàn tất animation chết
    public void OnDeathAnimationFinished()
    {
        bool canRespawn = false;
        if (GameManager.Instance != null)
        {
            canRespawn = GameManager.Instance.LoseLife();
        }
        StartCoroutine(DeathSequence(canRespawn));
    }

    // Quy trình xử lý sau khi chết
    IEnumerator DeathSequence(bool canRespawn)
    {
        bool fadeComplete = false;
        if (UIManager.Instance != null) UIManager.Instance.FadeOut(1.0f, () => fadeComplete = true);
        else fadeComplete = true;
        yield return new WaitUntil(() => fadeComplete);

        yield return new WaitForSeconds(0.5f);

        if (UIManager.Instance != null && GameManager.Instance != null)
        {
            int lives = GameManager.Instance.currentLives;
            UIManager.Instance.SetLivesText(lives + 1);
            UIManager.Instance.SetLivesHolderActive(true);
            yield return new WaitForSeconds(0.5f);
            
            UIManager.Instance.SetLivesText(lives);
        }
        yield return new WaitForSeconds(2.0f);

        if (canRespawn)
        {
            if (UIManager.Instance != null) UIManager.Instance.SetLivesHolderActive(false);
            yield return new WaitForSeconds(0.5f);

            RespawnTransformation();
            ResetPlayerState();

            if (UIManager.Instance != null) UIManager.Instance.FadeIn(1.0f);
        }
        else
        {
            SceneManager.LoadScene("EndScene");
        }
    }

    // Dịch chuyển về điểm hồi sinh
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

    // Khôi phục trạng thái mặc định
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