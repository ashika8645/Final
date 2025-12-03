using UnityEngine;

public class DroneBomber : EnemyDroneBase
{
    [Header("Bomber Settings")]
    public GameObject bombPrefab;
    public Transform dropPoint;

    [Header("Trajectory")]
    public float throwForceHorizontal = 5f;
    public float throwForceVertical = 2f;

    public override void PerformAttack()
    {
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("Attack");
    }

    public override void AttackEvent()
    {
        if (bombPrefab == null || dropPoint == null) return;

        GameObject bomb = Instantiate(bombPrefab, dropPoint.position, Quaternion.identity);

        float directionX = isFacingRight ? 1 : -1;

        Rigidbody2D rbBomb = bomb.GetComponent<Rigidbody2D>();
        if (rbBomb != null)
        {
            Vector2 force = new Vector2(directionX * throwForceHorizontal, throwForceVertical);
            rbBomb.AddForce(force, ForceMode2D.Impulse);
            rbBomb.AddTorque(directionX * -5f, ForceMode2D.Impulse);
        }
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        if (dropPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(dropPoint.position, 0.2f);
        }
    }
}