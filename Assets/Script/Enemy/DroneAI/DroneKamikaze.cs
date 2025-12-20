using System.Collections;
using UnityEngine;

public class DroneKamikaze : EnemyDroneBase
{
    [Header("Kamikaze Settings")]
    public float dashSpeed = 12f;
    public float explosionRadius = 2f;
    public GameObject explosionEffect;

    private bool isAttacking = false;

    // Trigger self-destruct attack
    public override void PerformAttack()
    {
        StartCoroutine(KamikazeRoutine());
    }

    // AI routine for dash attack and self-destruct
    IEnumerator KamikazeRoutine()
    {
        isBusy = true;
        isAttacking = true;
        rb.linearVelocity = Vector2.zero; 
        
        anim.SetTrigger("Warning");
        
        // Track player rotation during warning phase
        float warningTimer = 0f;
        while (warningTimer < 1.0f)
        {
            warningTimer += Time.deltaTime;
            if (player != null)
            {
                Vector2 dirToPlayer = (player.position - transform.position).normalized;
                CheckFlip(dirToPlayer.x);
            }
            yield return null;
        }

        anim.SetTrigger("Attack");

        Vector2 dashDir = (player.position - transform.position).normalized;
        float timer = 0;

        while (timer < 1.5f) 
        {
            timer += Time.deltaTime;
            rb.linearVelocity = dashDir * dashSpeed;

            // Manual collision check to prevent tunneling
            if (player != null && Vector2.Distance(transform.position, player.position) < 1.0f)
            {
                SelfDestruct();
                yield break;
            }
            
            yield return null;
        }

        SelfDestruct(); 
    }

    // Trigger explosion on collision
    void OnTriggerEnter2D(Collider2D other)
    {
        if (isAttacking)
        {
            if (other.CompareTag("Player") || ((1 << other.gameObject.layer) & groundLayer) != 0)
            {
                SelfDestruct();
            }
        }
    }

    // Handle physical collisions as well
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isAttacking)
        {
            if (collision.collider.CompareTag("Player") || ((1 << collision.gameObject.layer) & groundLayer) != 0) 
            {
                SelfDestruct();
            }
        }
    }

    // Inflict AoE damage and destroy self
    void SelfDestruct()
    {
        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                hit.GetComponent<PlayerHealth>()?.TakeDamage(damage, transform.position);
            }
        }
        Destroy(gameObject);
    }
}