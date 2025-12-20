using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    private PlayerHealth playerHealth;

    // Lấy reference
    void Start()
    {
        playerHealth = GetComponentInParent<PlayerHealth>();
    }

    // Sự kiện gọi khi Animation chết kết thúc
    public void OnDeathAnimationFinished()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDeathAnimationFinished();
        }
    }
}
