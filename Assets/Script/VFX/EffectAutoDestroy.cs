using UnityEngine;

public class EffectAutoDestroy : MonoBehaviour
{
    public float defaultLifeTime = 0.1f;

    void Start()
    {
        Animator anim = GetComponent<Animator>();
        if (anim != null)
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