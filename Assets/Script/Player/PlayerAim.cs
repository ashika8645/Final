using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    [Header("Pivots")]
    public Transform handGunPivot;
    public Transform mainGunPivot;

    [Header("Player Root")]
    public Transform playerRoot;

    private Vector3 handGunInitScale;
    private Vector3 mainGunInitScale;

    void Start()
    {
        if (handGunPivot != null) handGunInitScale = handGunPivot.localScale;
        if (mainGunPivot != null) mainGunInitScale = mainGunPivot.localScale;
    }

    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        if (playerRoot != null)
        {
            if (mousePos.x < playerRoot.position.x)
            {


                playerRoot.rotation = Quaternion.Euler(0, 180, 0);

                if (handGunPivot != null)
                {
                    RotateAndFlipPivot(handGunPivot, mousePos, handGunInitScale, true);
                }
                if (mainGunPivot != null)
                {
                    RotateAndFlipPivot(mainGunPivot, mousePos, mainGunInitScale, true);
                }
            }
            else
            {
                playerRoot.rotation = Quaternion.Euler(0, 0, 0);

                if (handGunPivot != null)
                {
                    RotateAndFlipPivot(handGunPivot, mousePos, handGunInitScale, false);
                }

                if (mainGunPivot != null)
                {
                    RotateAndFlipPivot(mainGunPivot, mousePos, mainGunInitScale, false);
                }
            }
        }
    }

    void RotateAndFlipPivot(Transform pivot, Vector3 targetPos, Vector3 initialScale, bool isLeft)
    {
        Vector3 dir = targetPos - pivot.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        pivot.rotation = Quaternion.Euler(0, 0, angle);

        if (isLeft)
        {
            pivot.localScale = new Vector3(initialScale.x, -initialScale.y, initialScale.z);
        }
        else
        {
            pivot.localScale = initialScale;
        }
    }
}