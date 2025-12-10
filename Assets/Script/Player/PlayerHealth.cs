using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Stats")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Knockback")]
    public float knockbackForce = 10f;
    public float knockbackDuration = 0.2f;

    [Header("Components")]
    public Animator anim;

    public event System.Action<float, float> OnHealthChanged;

    private Rigidbody2D rb;
    private PlayerMovement movementScript;
    private WeaponSwitcher weaponSwitcher;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        movementScript = GetComponent<PlayerMovement>();
        weaponSwitcher = GetComponent<WeaponSwitcher>();
        
        // Notify UI immediately
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(float damage, Vector2 hitPosition)
    {
        currentHealth -= damage;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        //if (anim != null) anim.SetTrigger("Hit");

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            ApplyKnockback(hitPosition);
        }
    }

    void ApplyKnockback(Vector2 hitPosition)
    {
        if (movementScript != null)
        {
            Vector2 knockbackDir = (transform.position - (Vector3)hitPosition).normalized;
            knockbackDir = new Vector2(knockbackDir.x, 0.5f).normalized;
            StartCoroutine(KnockbackRoutine(knockbackDir));
        }
    }

    IEnumerator KnockbackRoutine(Vector2 dir)
    {
        movementScript.canMove = false;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(dir * knockbackForce, ForceMode2D.Impulse);

        yield return new WaitForSeconds(knockbackDuration);

        movementScript.canMove = true;
    }

    void Die()
    {
        if (anim != null) anim.SetTrigger("Die");
        if (movementScript != null) movementScript.enabled = false;
        
        if (weaponSwitcher != null)
        {
            if (weaponSwitcher.weapon1 != null) weaponSwitcher.weapon1.SetActive(false);
            if (weaponSwitcher.weapon2 != null) weaponSwitcher.weapon2.SetActive(false);
            weaponSwitcher.enabled = false; // Disable the switcher itself
        }

        rb.linearVelocity = Vector2.zero;
        
        // Reset Tag and Layer
        gameObject.tag = "Untagged";
        gameObject.layer = LayerMask.NameToLayer("Default");
        
        // Add Game Over logic here
    }
}