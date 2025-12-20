using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Settings")]
    public float interactionRange = 2f;
    public KeyCode interactKey = KeyCode.F;

    private List<IInteractable> interactablesInRange = new List<IInteractable>();

    // Tìm vật thể tương tác gần nhất và hiển thị UI
    void Update()
    {
        IInteractable closest = GetClosestInteractable();

        if (closest != null)
        {
            if (UIManager.Instance != null)
                UIManager.Instance.ShowInteractionPrompt(closest.GetInteractionPrompt());

            if (Input.GetKeyDown(interactKey))
                closest.Interact(gameObject);
        }
        else
        {
            if (UIManager.Instance != null)
                UIManager.Instance.HideInteractionPrompt();
        }
    }

    // Thêm vào danh sách khi vào vùng Trigger
    void OnTriggerEnter2D(Collider2D collision)
    {
        IInteractable interactable = collision.GetComponent<IInteractable>();
        if (interactable != null && !interactablesInRange.Contains(interactable))
        {
            interactablesInRange.Add(interactable);
        }
    }

    // Xóa khỏi danh sách khi ra khỏi Trigger
    void OnTriggerExit2D(Collider2D collision)
    {
        IInteractable interactable = collision.GetComponent<IInteractable>();
        if (interactable != null && interactablesInRange.Contains(interactable))
        {
            interactablesInRange.Remove(interactable);
        }
    }

    // Tìm vật thể gần chuột nhất trong danh sách
    IInteractable GetClosestInteractable()
    {
        if (interactablesInRange.Count == 0) return null;

        IInteractable closest = null;
        float minDistance = float.MaxValue;
        Vector2 mousePos = Vector2.zero;

        if (Camera.main != null)
            mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        interactablesInRange.RemoveAll(x => x == null || ((MonoBehaviour)x) == null);

        foreach (var interactable in interactablesInRange)
        {
            float dist = Vector2.Distance(mousePos, ((MonoBehaviour)interactable).transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                closest = interactable;
            }
        }
        return closest;
    }
}
