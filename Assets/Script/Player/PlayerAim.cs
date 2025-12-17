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

    // Initialize initial scales for flipping
    void Start()
    {
        if (handGunPivot != null) handGunInitScale = handGunPivot.localScale;
        if (mainGunPivot != null) mainGunInitScale = mainGunPivot.localScale;
    }

    // Handle aim rotation based on mouse position
    void Update()
    {
        if (Time.timeScale == 0) return;

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        if (playerRoot != null)
        {
            float targetAngle = 0f;
            bool isLeft = mousePos.x < playerRoot.position.x;

            if (isLeft)
            {
                targetAngle = 180f;
            }

            playerRoot.rotation = Quaternion.Euler(0, targetAngle, 0);

            if (handGunPivot != null)
                RotateAndFlipPivot(handGunPivot, mousePos, handGunInitScale, isLeft);
            
            if (mainGunPivot != null)
                RotateAndFlipPivot(mainGunPivot, mousePos, mainGunInitScale, isLeft);
        }
    }

    // Rotate and flip gun pivot towards target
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