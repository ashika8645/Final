using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Stats")]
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

    // Initialize components and health
    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        movementScript = GetComponent<PlayerMovement>();
        weaponSwitcher = GetComponent<WeaponSwitcher>();
        
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    // Handle taking damage
    public void TakeDamage(float damage, Vector2 hitPosition)
    {
        if (isInvulnerable) return; 

        currentHealth -= damage;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        StartCoroutine(ImmunityRoutine()); 

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            ApplyKnockback(hitPosition);
        }
    }

    // Heal the player
    public void Heal(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    // Apply knockback force
    void ApplyKnockback(Vector2 hitPosition)
    {
        if (movementScript != null)
        {
            Vector2 knockbackDir = (transform.position - (Vector3)hitPosition).normalized;
            knockbackDir = new Vector2(knockbackDir.x, 0.5f).normalized;
            StartCoroutine(KnockbackRoutine(knockbackDir));
        }
    }

    // Coroutine to handle knockback duration
    IEnumerator KnockbackRoutine(Vector2 dir)
    {
        movementScript.canMove = false;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(dir * knockbackForce, ForceMode2D.Impulse);

        yield return new WaitForSeconds(knockbackDuration);

        movementScript.canMove = true;
    }

    // Coroutine for immunity duration
    IEnumerator ImmunityRoutine()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(1.0f);
        isInvulnerable = false;
    }

    // Handle player death
    void Die()
    {
        if (anim != null) anim.SetTrigger("Die");
        if (movementScript != null) movementScript.enabled = false;
        
        if (weaponSwitcher != null)
        {
            if (weaponSwitcher.weapon1 != null) weaponSwitcher.weapon1.SetActive(false);
            if (weaponSwitcher.weapon2 != null) weaponSwitcher.weapon2.SetActive(false);
            weaponSwitcher.enabled = false; 
        }

        rb.linearVelocity = Vector2.zero;
        
        gameObject.tag = "Untagged";
        gameObject.layer = LayerMask.NameToLayer("Default");
        
    }
}