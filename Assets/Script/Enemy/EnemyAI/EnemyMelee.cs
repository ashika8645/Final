using UnityEngine;

public class EnemyMelee : EnemyBase
{
    [Header("Melee Settings")]
    public Transform attackPoint;
    public float attackRadius = 0.5f;
    public LayerMask playerLayer;

    // Kiểm tra va chạm và gây sát thương cận chiến
    public override void AttackEvent()
    {
        if (attackPoint == null) return;

        Collider2D hitPlayer = Physics2D.OverlapCircle(attackPoint.position, attackRadius, playerLayer);

        if (hitPlayer != null && hitPlayer.TryGetComponent(out PlayerHealth pHealth))
        {
            pHealth.TakeDamage(damage, transform.position);
        }
    }

    // Vẽ Gizmos phạm vi đánh
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }
}