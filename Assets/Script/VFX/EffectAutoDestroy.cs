using UnityEngine;

public class EffectAutoDestroy : MonoBehaviour
{
    public float defaultLifeTime = 0.1f;

    public enum EffectType { None, Explosion }
    public EffectType effectType;

    // Tự hủy object sau thời gian định sẵn hoặc theo Animation
    void Start()
    {
        if (effectType == EffectType.Explosion)
        {
            SoundManager.PlaySound(SoundType.Explosion);
        }

        if (TryGetComponent(out Animator anim))
        {
            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            Destroy(gameObject, stateInfo.length);
        }
        else
        {
            Destroy(gameObject, defaultLifeTime);
        }
    }
}