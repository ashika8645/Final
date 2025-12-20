using UnityEngine;

public class DroneBomber : EnemyDroneBase
{
    [Header("Bomber Settings")]
    public GameObject bombPrefab;
    public Transform dropPoint;

    [Header("Trajectory")]
    public float throwForceHorizontal = 5f;
    public float throwForceVertical = 2f;

    // Kích hoạt tấn công ném bom
    public override void PerformAttack()
    {
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("Attack");
    }

    // Animation Event: Tạo bom và ném về phía Player
    public override void AttackEvent()
    {
        if (bombPrefab == null || dropPoint == null) return;

        GameObject bomb = Instantiate(bombPrefab, dropPoint.position, Quaternion.identity);

        EnemyBomb bombScript = bomb.GetComponent<EnemyBomb>();
        if (bombScript != null)
        {
             bombScript.damage = damage;
        }

        Rigidbody2D rbBomb = bomb.GetComponent<Rigidbody2D>();
        if (rbBomb != null && player != null)
        {
            Vector2 origin = dropPoint.position;
            Vector2 target = player.position;
            
            float distance = Vector2.Distance(origin, target);
            float timeToTarget = Mathf.Max(1.2f, distance / 4f); 

            Vector2 velocity = CalculateVelocity(origin, target, timeToTarget, rbBomb.gravityScale);
            
            rbBomb.linearVelocity = velocity;
            rbBomb.AddTorque(Random.Range(-0.5f, 0.5f), ForceMode2D.Impulse); 
        }
    }

    // Tính toán vận tốc ném theo quỹ đạo parabol
    Vector2 CalculateVelocity(Vector2 origin, Vector2 target, float time, float gravityScale)
    {
        Vector2 distance = target - origin;
        Vector2 gravity = Physics2D.gravity * gravityScale;

        Vector2 velocity = (distance - 0.5f * gravity * time * time) / time;
        return velocity;
    }

    // Vẽ Gizmos vị trí thả bom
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