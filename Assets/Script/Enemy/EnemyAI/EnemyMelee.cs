using UnityEngine;

public class EnemyMelee : EnemyBase
{
    [Header("Melee Settings")]
    public float damage = 10f;
    public Transform attackPoint;
    public float attackRadius = 0.5f;
    public LayerMask playerLayer;

    public override void AttackEvent()
    {
        if (attackPoint == null) return;

        Collider2D hitPlayer = Physics2D.OverlapCircle(attackPoint.position, attackRadius, playerLayer);

        if (hitPlayer != null)
        {
            PlayerHealth pHealth = hitPlayer.GetComponent<PlayerHealth>();
            if (pHealth != null)
                pHealth.TakeDamage(damage, transform.position);
        }
    }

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