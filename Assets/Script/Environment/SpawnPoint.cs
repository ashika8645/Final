using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [Tooltip("Unique ID for this spawn point (e.g., 'SpawnRoomA') matching the Door's target.")]
    public string spawnID;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up);
    }
}
