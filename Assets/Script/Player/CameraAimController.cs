using UnityEngine;
using Unity.Cinemachine;

public class CameraAimController : MonoBehaviour
{
    [Header("References")]
    public CinemachineCamera cmCamera;
    public Transform cameraTarget;
    public Transform playerTransform;

    [Header("Zoom Settings")]
    public float defaultSize = 7f;
    public float aimSize = 5f;
    public float zoomSpeed = 5f;

    [Header("Offset Settings")]
    public float verticalOffset = 0.15f;

    [Header("Pan/Shift Settings")]
    public float maxLookDistance = 3f;
    public float panSpeed = 5f;

    private bool isAiming;

    // Khởi tạo camera và reference
    void Start()
    {
        if (playerTransform == null) playerTransform = transform;

        if (cmCamera != null)
            cmCamera.Lens.OrthographicSize = defaultSize;
    }

    // Cập nhật logic camera mỗi khung hình
    void Update()
    {
        if (Time.timeScale == 0) return;
        
        isAiming = Input.GetMouseButton(1);

        HandleZoom();

        HandlePan();
    }

    // Xử lý zoom camera khi ngắm
    void HandleZoom()
    {
        if (cmCamera == null) return;

        float targetSize = isAiming ? aimSize : defaultSize;

        cmCamera.Lens.OrthographicSize = Mathf.Lerp(
            cmCamera.Lens.OrthographicSize,
            targetSize,
            Time.deltaTime * zoomSpeed
        );
    }

    // Xử lý lia camera theo chuột khi ngắm
    void HandlePan()
    {
        if (cameraTarget == null) return;

        Vector3 targetLocalPos = new Vector3(0, verticalOffset, 0);

        if (isAiming)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;

            Vector3 localMousePos = playerTransform.InverseTransformPoint(mousePos);
            localMousePos.z = 0;

            Vector3 lookOffset = Vector3.ClampMagnitude(localMousePos, maxLookDistance);
            
            targetLocalPos += lookOffset;
        }

        cameraTarget.localPosition = Vector3.Lerp(
            cameraTarget.localPosition,
            targetLocalPos,
            Time.deltaTime * panSpeed
        );
    }
}