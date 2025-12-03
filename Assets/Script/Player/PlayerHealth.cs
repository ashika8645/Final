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

    private Rigidbody2D rb;
    private PlayerMovement movementScript;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        movementScript = GetComponent<PlayerMovement>();
    }

    public void TakeDamage(float damage, Vector2 hitPosition)
    {
        currentHealth -= damage;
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
        rb.linearVelocity = Vector2.zero;
        // Add Game Over logic here
    }
}