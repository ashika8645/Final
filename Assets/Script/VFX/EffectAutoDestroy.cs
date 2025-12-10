using UnityEngine;

public class EffectAutoDestroy : MonoBehaviour
{
    public float defaultLifeTime = 0.1f;

    public enum EffectType { None, Explosion }
    public EffectType effectType;

    void Start()
    {
        if (effectType == EffectType.Explosion)
        {
            SoundManager.PlaySound(SoundType.Explosion);
        }

        if (TryGetComponent(out Animator anim))
        {
            // Note: Keep in mind GetCurrentAnimatorStateInfo can sometimes be delayed in Start, 
            // but assuming it works for current setup.
            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            Destroy(gameObject, stateInfo.length);
        }
        else
        {
            Destroy(gameObject, defaultLifeTime);
        }
    }
}