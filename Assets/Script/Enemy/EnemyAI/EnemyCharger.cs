using System.Collections;
using UnityEngine;

public class EnemyCharger : EnemyBase
{
    [Header("Charger Settings")]
    public float chargeSpeed = 15f;
    public float chargeDuration = 2f;
    public float warningTime = 1.0f;
    public float stunTime = 2.0f;
    public float impactDamage = 20f;
    public Vector2 impactKnockback = new Vector2(15f, 5f);

    [Header("Miss/Recover Settings")]
    public float recoverTime = 1.0f; // Thời gian đứng nghỉ nếu húc trượt (không trúng tường)

    [Header("Charger Components")]
    public Transform impactPoint;
    public float impactRadius = 0.5f;
    public LayerMask obstacleLayer;

    private bool isCharging = false;

    public override void PerformAttack()
    {
        StartCoroutine(ChargeRoutine());
    }

    IEnumerator ChargeRoutine()
    {
        isBusy = true;

        anim.SetTrigger("Warning");

        if (player.position.x > transform.position.x && !isFacingRight) Flip();
        else if (player.position.x < transform.position.x && isFacingRight) Flip();

        float timer = 0;
        while (timer < warningTime)
        {
            timer += Time.deltaTime;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            yield return null;
        }

        isCharging = true;
        anim.SetTrigger("Charge");

        timer = 0;
        while (timer < chargeDuration)
        {
            timer += Time.deltaTime;

            rb.linearVelocity = new Vector2((isFacingRight ? 1 : -1) * chargeSpeed, rb.linearVelocity.y);

            CheckImpact();

            if (!isCharging) break;

            yield return null;
        }

        if (isCharging)
        {
            StartCoroutine(RecoverRoutine());
        }
    }

    void CheckImpact()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(impactPoint.position, impactRadius, obstacleLayer);

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject) continue;

            if (hit.CompareTag("Player"))
            {
                PlayerHealth pHealth = hit.GetComponent<PlayerHealth>();
                if (pHealth != null)
                {
                    pHealth.TakeDamage(impactDamage, transform.position);
                }
                StartCoroutine(RecoverRoutine());
                return;
            }

            if (((1 << hit.gameObject.layer) & groundLayer) != 0)
            {
                StartCoroutine(StunRoutine());
                return;
            }
        }
    }

    IEnumerator RecoverRoutine()
    {
        isCharging = false;
        anim.SetTrigger("Recover"); 

        float timer = 0;
        while (timer < recoverTime)
        {
            timer += Time.deltaTime;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            yield return null;
        }

        ResetBusy();
    }

    IEnumerator StunRoutine()
    {
        isCharging = false;
        anim.SetTrigger("Stun");
        Debug.Log("Charger Stunned!");

        float timer = 0;
        while (timer < stunTime)
        {
            timer += Time.deltaTime;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            yield return null;
        }

        anim.SetTrigger("Recover");
        ResetBusy();
    }

    void ResetBusy()
    {
        isBusy = false;
        isCharging = false;
        lastAttackTime = Time.time; 
        SwitchState(EnemyState.Chase);
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        if (impactPoint != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(impactPoint.position, impactRadius);
        }
    }
}