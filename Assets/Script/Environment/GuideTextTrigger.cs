using UnityEngine;
using TMPro;

public class GuideTextTrigger : MonoBehaviour
{
    [Header("Settings")]
    public TMP_Text targetText; // Supports both TextMeshPro (World) and TextMeshProUGUI
    public float fadeDuration = 1.0f;
    public bool startTransparent = true;

    private float targetAlpha = 0f;
    private float currentAlpha = 0f;

    void Start()
    {
        if (targetText == null)
        {
            targetText = GetComponent<TMP_Text>();
            if (targetText == null)
                targetText = GetComponentInChildren<TMP_Text>();
        }

        if (targetText != null)
        {
            currentAlpha = startTransparent ? 0f : 1f;
            targetAlpha = currentAlpha;
            SetTextAlpha(currentAlpha);
        }
        else
        {
            Debug.LogWarning($"GuideTextTrigger: No TMP_Text found on {gameObject.name}");
        }
    }

    void Update()
    {
        if (Mathf.Abs(currentAlpha - targetAlpha) > 0.01f)
        {
            float step = Time.deltaTime / fadeDuration;
            currentAlpha = Mathf.MoveTowards(currentAlpha, targetAlpha, step);
            SetTextAlpha(currentAlpha);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetAlpha = 1f;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetAlpha = 0f;
        }
    }

    void SetTextAlpha(float a)
    {
        if (targetText != null)
        {
            targetText.alpha = a;
        }
    }
}
