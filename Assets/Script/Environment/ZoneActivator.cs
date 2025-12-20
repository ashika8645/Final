using UnityEngine;

public class ZoneActivator : MonoBehaviour
{
    [Header("Settings")]
    public bool startInactive = true;
    public string targetTag = "Player";

    private void Start()
    {
        // Require a collider trigger to work
        if (GetComponent<Collider2D>() == null)
        {
            Debug.LogWarning("ZoneActivator needs a Collider2D (IsTrigger = True) to work!");
        }

        if (startInactive)
        {
            SetChildrenActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(targetTag))
        {
            SetChildrenActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(targetTag))
        {
            SetChildrenActive(false);
        }
    }

    void SetChildrenActive(bool isActive)
    {
        // Loop through all direct children
        foreach (Transform child in transform)
        {
            // Optional: Don't disable the collider/trigger object itself if it's a child (usually it's on the parent though)
            child.gameObject.SetActive(isActive);
        }
    }
    
    // Debug visualization of the zone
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
