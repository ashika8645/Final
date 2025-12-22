using UnityEngine;

public class DeadZone : MonoBehaviour
{
    // Xử lý khi người chơi rơi vào vùng chết
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.InstantDeath();
            }
        }
    }
}
