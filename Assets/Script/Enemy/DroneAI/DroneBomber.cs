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
            
            // Tính toán vận tốc ném để trúng Player
            // Tăng thời gian bay để tạo đường cong (Lob) thay vì bắn thẳng (Launch)
            float distance = Vector2.Distance(origin, target);
            // distance / 4f -> Vận tốc ngang khoảng 4 đơn vị/giây (Chậm hơn, vòng cung cao hơn)
            float timeToTarget = Mathf.Max(1.2f, distance / 4f); 

            Vector2 velocity = CalculateVelocity(origin, target, timeToTarget, rbBomb.gravityScale);
            
            rbBomb.linearVelocity = velocity;
            rbBomb.AddTorque(Random.Range(-0.5f, 0.5f), ForceMode2D.Impulse); // Xoay rất nhẹ
        }
    }

    Vector2 CalculateVelocity(Vector2 origin, Vector2 target, float time, float gravityScale)
    {
        // Công thức ném xiên: d = v*t + 0.5*a*t^2
        // => v = (d - 0.5*a*t^2) / t
        Vector2 distance = target - origin;
        Vector2 gravity = Physics2D.gravity * gravityScale;

        Vector2 velocity = (distance - 0.5f * gravity * time * time) / time;
        return velocity;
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