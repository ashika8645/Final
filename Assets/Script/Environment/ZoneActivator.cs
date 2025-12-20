using UnityEngine;

public class ZoneActivator : MonoBehaviour
{
    [Header("Settings")]
    public bool startInactive = true;
    public string targetTag = "Player";

    // Kiểm tra điều kiện cần thiết và khởi tạo trạng thái
    private void Start()
    {
        // Cần Collider Trigger để hoạt động
        if (GetComponent<Collider2D>() == null)
        {
            Debug.LogWarning("ZoneActivator needs a Collider2D (IsTrigger = True) to work!");
        }

        if (startInactive)
        {
            SetChildrenActive(false);
        }
    }

    // Kích hoạt khi Player vào vùng
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(targetTag))
        {
            SetChildrenActive(true);
        }
    }

    // Tắt khi Player ra khỏi vùng
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(targetTag))
        {
            SetChildrenActive(false);
        }
    }

    // Bật/Tắt tất cả object con
    void SetChildrenActive(bool isActive)
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(isActive);
        }
    }
    
    // Vẽ Gizmos debug vùng kích hoạt
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0, 1, 0, 0.2f);
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            Gizmos.DrawCube(col.bounds.center, col.bounds.size);
        }
    }
}
