using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [Tooltip("Unique ID for this spawn point (e.g., 'SpawnRoomA') matching the Door's target.")]
    public string spawnID;

    // Vẽ Gizmos hiển thị điểm hồi sinh
    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up);
    }
}
