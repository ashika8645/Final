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

    [Header("Pan/Shift Settings")]
    public float maxLookDistance = 3f;
    public float panSpeed = 5f;

    private bool isAiming;

    // Initialize references and camera size
    void Start()
    {
        if (playerTransform == null) playerTransform = transform;

        if (cmCamera != null)
            cmCamera.Lens.OrthographicSize = defaultSize;
    }

    // Handle input and update camera
    void Update()
    {
        isAiming = Input.GetMouseButton(1);

        HandleZoom();

        HandlePan();
    }

    // Adjust camera zoom based on aiming state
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

    // Pan camera towards mouse position when aiming
    void HandlePan()
    {
        if (cameraTarget == null) return;

        Vector3 targetLocalPos = Vector3.zero;

        if (isAiming)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;

            Vector3 localMousePos = playerTransform.InverseTransformPoint(mousePos);

            localMousePos.z = 0;

            Vector3 clampedOffset = Vector3.ClampMagnitude(localMousePos, maxLookDistance);

            targetLocalPos = clampedOffset;

        }

        cameraTarget.localPosition = Vector3.Lerp(
            cameraTarget.localPosition,
            targetLocalPos,
            Time.deltaTime * panSpeed
        );
    }
}