using System.Collections;
using UnityEngine;

public class DroneKamikaze : EnemyDroneBase
{
    [Header("Kamikaze Settings")]
    public float dashSpeed = 12f;
    public float explosionDamage = 30f;
    public float explosionRadius = 2f;
    public GameObject explosionEffect;

    private bool isAttacking = false;

    public override void PerformAttack()
    {
        StartCoroutine(KamikazeRoutine());
    }

    IEnumerator KamikazeRoutine()
    {
        isBusy = true;
        isAttacking = true;
        rb.linearVelocity = Vector2.zero; 

        anim.SetTrigger("Warning");
        yield return new WaitForSeconds(1.0f);

        anim.SetTrigger("Attack");

        Vector2 dashDir = (player.position - transform.position).normalized;
        float timer = 0;

        while (timer < 1.5f) 
        {
            timer += Time.deltaTime;
            rb.linearVelocity = dashDir * dashSpeed;
            yield return null;
        }

        SelfDestruct(); 
    }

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

    void SelfDestruct()
    {
        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                hit.GetComponent<PlayerHealth>()?.TakeDamage(explosionDamage, transform.position);
            }
        }
        Destroy(gameObject);
    }
}