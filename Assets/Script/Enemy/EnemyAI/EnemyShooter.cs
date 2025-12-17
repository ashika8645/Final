using UnityEngine;

public class EnemyShooter : EnemyBase
{
    [Header("Shooter Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 10f;

    // Update facing direction when attacking
    protected override void Update()
    {
        base.Update();
        if (currentState == EnemyState.Attack && player != null)
        {
            if (player.position.x > transform.position.x && !isFacingRight) Flip();
            else if (player.position.x < transform.position.x && isFacingRight) Flip();
        }
    }

    // Instantiate and fire a bullet towards the player
    public override void AttackEvent()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            SoundManager.PlaySoundRandom(SoundType.Shoot, 0.9f, 1.1f); 
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

            if (bullet.TryGetComponent(out BulletBehavior bb))
            {
                bb.targetTag = "Player";
                bb.targetLayer = LayerMask.GetMask("Player");
                bb.damage = damage;
            }

            if (bullet.TryGetComponent(out Rigidbody2D rbBullet))
            {
                Vector2 dir;
                if (player != null)
                {
                    dir = (player.position - firePoint.position).normalized;
                }
                else
                {
                    dir = isFacingRight ? Vector2.right : Vector2.left;
                }

                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                bullet.transform.rotation = Quaternion.Euler(0, 0, angle);

                rbBullet.linearVelocity = dir * bulletSpeed;
            }
        }
    }

    // Draw debug gizmos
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