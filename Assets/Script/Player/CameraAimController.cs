using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;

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

    // Đảm bảo object hiển thị đúng hierarchy
    void Awake()
    {
        transform.root.gameObject.hideFlags = HideFlags.None;
    }

    // Đăng ký sự kiện load scene
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Hủy đăng ký sự kiện load scene
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Xử lý khi load xong scene
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureBrain();
        SetTarget();
    }

    // Khởi tạo các tham số camera
    void Start()
    {
        if (playerTransform == null)
            playerTransform = transform;

        if (cmCamera != null)
            cmCamera.Lens.OrthographicSize = defaultSize;

        EnsureBrain();
        SetTarget();
    }

    // Cập nhật giới hạn khung hình camera
    public void UpdateBounds(Collider2D newBounds)
    {
        if (cmCamera == null || newBounds == null) return;
        if (!(newBounds is PolygonCollider2D) && !(newBounds is CompositeCollider2D)) return;

        CinemachineConfiner2D confiner = cmCamera.GetComponent<CinemachineConfiner2D>();
        if (confiner == null)
        {
            confiner = cmCamera.gameObject.AddComponent<CinemachineConfiner2D>();
        }

        confiner.BoundingShape2D = newBounds;
        confiner.enabled = true;
        confiner.InvalidateBoundingShapeCache();
    }

    // Đặt mục tiêu theo dõi cho camera
    void SetTarget()
    {
        if (cmCamera == null) return;

        GameObject targetObj = GameObject.FindGameObjectWithTag("CameraTarget");
        if (targetObj != null)
        {
            cmCamera.Follow = targetObj.transform;
        }
        else if (cameraTarget != null)
        {
            cmCamera.Follow = cameraTarget;
        }
        else
        {
            cmCamera.Follow = transform;
        }
    }

    // Đảm bảo Main Camera có component CinemachineBrain
    void EnsureBrain()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null) return;

        CinemachineBrain brain = mainCam.GetComponent<CinemachineBrain>();
        if (brain == null)
        {
            mainCam.gameObject.AddComponent<CinemachineBrain>();
        }
    }

    // Cập nhật logic ngắm và di chuyển camera
    void Update()
    {
        if (Time.timeScale == 0) return;

        isAiming = Input.GetMouseButton(1);

        HandleZoom();
        HandlePan();
    }

    // Xử lý phóng to/thu nhỏ camera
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

    // Xử lý dịch chuyển tâm camera theo chuột
    void HandlePan()
    {
        if (cameraTarget == null || playerTransform == null) return;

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
