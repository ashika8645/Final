using UnityEngine;

public class BossAnimationRelay : MonoBehaviour
{
    private AbyssGuardian bossScript;

    // Initialize reference to parent boss script
    void Start()
    {
        bossScript = GetComponentInParent<AbyssGuardian>();
        
        if (bossScript != null)
        {
     
        }
        else
        {
            Debug.LogError("BossAnimationRelay: No AbyssGuardian script found in parent!");
        }
    }

    // Trigger AOE damage via boss script
    public void DealAOEDamage()
    {
        if (bossScript != null) bossScript.DealAOEDamage();
    }

    // Enable melee hitbox via boss script
    public void EnableHitbox()
    {
        if (bossScript != null) bossScript.EnableHitbox();
    }

    // Trigger projectile firing via boss script
    public void ShootProjectile()
    {
        if (bossScript != null) bossScript.ShootProjectile();
    }

    // Signal action completion via boss script
    public void FinishAction()
    {
        if (bossScript != null) bossScript.FinishAction();
    }
}
