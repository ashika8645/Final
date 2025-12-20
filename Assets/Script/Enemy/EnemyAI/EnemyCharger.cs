using System.Collections;
using UnityEngine;

public class EnemyCharger : EnemyBase
{
    [Header("Charger Settings")]
    public float chargeSpeed = 15f;
    public float chargeDuration = 2f;
    public float warningTime = 1.0f;
    public float preChargeDelay = 0.5f;

    [Header("Impact & Stun Settings")]
    public float stunTime = 2.0f;
    public float recoverTime = 1.0f;
    public Vector2 impactKnockback = new Vector2(15f, 5f);

    [Header("Charger Components")]
    public Transform impactPoint;
    public Vector2 impactBoxSize = new Vector2(1f, 1f);
    public LayerMask obstacleLayer;

    private bool isCharging = false;

    // Bắt đầu quy trình húc
    public override void PerformAttack()
    {
        StartCoroutine(ChargeRoutine());
    }

    // Coroutine xử lý các giai đoạn húc: Cảnh báo -> Húc -> Choáng/Hồi phục
    IEnumerator ChargeRoutine()
    {
        isBusy = true;

        anim.SetTrigger("Warning");

        float timer = 0;
        while (timer < warningTime)
        {
            if (isDead) yield break;

            timer += Time.deltaTime;
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

            if (player != null)
            {
                if (player.position.x > transform.position.x && !isFacingRight) Flip();
                else if (player.position.x < transform.position.x && isFacingRight) Flip();
            }
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(preChargeDelay);

        if (isDead) yield break;

        isCharging = true;
        anim.SetTrigger("Charge");

        timer = 0;
        while (timer < chargeDuration)
        {
            if (isDead) yield break;

            timer += Time.deltaTime;
            rb.linearVelocity = new Vector2((isFacingRight ? 1 : -1) * chargeSpeed, rb.linearVelocity.y);

            if (CheckImpact())
            {
                yield break;
            }

            if (CheckLedge())
            {
                StartCoroutine(StunRoutine());
                yield break;
            }

            if (!isCharging) break;

            yield return null;
        }

        if (isCharging)
        {
            StartCoroutine(RecoverRoutine());
        }
    }

    // Kiểm tra va chạm khi húc
    bool CheckImpact()
    {
        Vector2 direction = isFacingRight ? Vector2.right : Vector2.left;

        RaycastHit2D hitInfo = Physics2D.BoxCast(
            (Vector2)impactPoint.position,
            impactBoxSize,
            0f,
            direction,
            0.1f,
            obstacleLayer
        );

        if (hitInfo.collider != null && hitInfo.collider.gameObject != gameObject)
        {
            bool hitSomething = false;

            if (hitInfo.collider.CompareTag("Player"))
            {
                PlayerHealth pHealth = hitInfo.collider.GetComponent<PlayerHealth>();
                if (pHealth != null)
                {
                    pHealth.TakeDamage(damage, transform.position);
                }
                hitSomething = true;
            }
            else if (((1 << hitInfo.collider.gameObject.layer) & groundLayer) != 0)
            {
                hitSomething = true;
            }

            if (hitSomething)
            {
                StartCoroutine(StunRoutine());
                return true;
            }
        }
        return false;
    }

    // Kiểm tra mép vực để dừng lại
    bool CheckLedge()
    {
        if (groundCheck == null) return false;
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, checkDistance, groundLayer);
        return hit.collider == null;
    }

    // Trạng thái bị choáng khi va chạm
    IEnumerator StunRoutine()
    {
        isCharging = false;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("Stun");

        yield return new WaitForSeconds(stunTime);

        if (!isDead)
        {
            StartCoroutine(RecoverRoutine());
        }
    }

    // Hồi phục sau khi húc xong
    IEnumerator RecoverRoutine()
    {
        isCharging = false;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("Recover");

        yield return new WaitForSeconds(recoverTime);

        if (!isDead)
        {
            ResetBusy();
        }
    }

    // Reset thái bận rộn để tiếp tục AI
    void ResetBusy()
    {
        isBusy = false;
        isCharging = false;
        lastAttackTime = Time.time;
        SwitchState(EnemyState.Chase);
    }

    // Dừng coroutine khi chết
    protected override void Die()
    {
        StopAllCoroutines();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (anim != null)
        {
            anim.ResetTrigger("Charge");
            anim.ResetTrigger("Warning");
            anim.ResetTrigger("Stun");
            anim.ResetTrigger("Recover");
        }

        base.Die();
    }

    // Vẽ Gizmos vùng va chạm
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        if (impactPoint != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireCube(impactPoint.position, impactBoxSize);
        }
        if (groundCheck != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * checkDistance);
        }
    }
}