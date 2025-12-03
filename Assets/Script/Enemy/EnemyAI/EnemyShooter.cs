using UnityEngine;

public class EnemyShooter : EnemyBase
{
    [Header("Shooter Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 10f;

    protected override void Update()
    {
        base.Update();
        if (currentState == EnemyState.Attack && player != null)
        {
            if (player.position.x > transform.position.x && !isFacingRight) Flip();
            else if (player.position.x < transform.position.x && isFacingRight) Flip();
        }
    }

    public override void AttackEvent()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

            BulletBehavior bb = bullet.GetComponent<BulletBehavior>();
            if (bb != null)
            {
                bb.targetTag = "Player";
                bb.targetLayer = LayerMask.GetMask("Player");
            }

            Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
            if (rbBullet != null)
            {
                Vector2 dir = isFacingRight ? Vector2.right : Vector2.left;
                rbBullet.linearVelocity = dir * bulletSpeed;
            }
        }
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        if (firePoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(firePoint.position, 0.2f);
        }
    }
}