using UnityEngine;

public class BossAnimationRelay : MonoBehaviour
{
    private AbyssGuardian bossScript;

    // Tìm component Boss ở parent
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

    // Gọi Boss gây sát thương diện rộng
    public void DealAOEDamage()
    {
        if (bossScript != null) bossScript.DealAOEDamage();
    }

    // Gọi Boss kích hoạt hitbox cận chiến
    public void EnableHitbox()
    {
        if (bossScript != null) bossScript.EnableHitbox();
    }

    // Gọi Boss bắn đạn
    public void ShootProjectile()
    {
        if (bossScript != null) bossScript.ShootProjectile();
    }

    // Gọi Boss kết thúc hành động
    public void FinishAction()
    {
        if (bossScript != null) bossScript.FinishAction();
    }
}
