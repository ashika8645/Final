using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    private PlayerHealth playerHealth;

    // Initialization
    void Start()
    {
        playerHealth = GetComponentInParent<PlayerHealth>();
    }

    // Called by Animation Event
    public void OnDeathAnimationFinished()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDeathAnimationFinished();
        }
    }
}
