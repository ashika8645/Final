using UnityEngine;
using System.Collections;

public class SceneCameraConfiner : MonoBehaviour
{
    [Header("Scene Bounds")]
    public Collider2D sceneBounds;

    // Kích hoạt setup confiner khi Scene được load
    void OnEnable()
    {
        StartCoroutine(SetupConfinerRoutine());
    }

    // Logic thiết lập giới hạn camera
    IEnumerator SetupConfinerRoutine()
    {
        if (sceneBounds == null)
            sceneBounds = GetComponent<Collider2D>();

        if (sceneBounds == null)
        {
            yield break;
        }

        sceneBounds.enabled = true;

        CameraAimController aimController = null;
        float timeout = 5f;

        while (aimController == null && timeout > 0f)
        {
            aimController = FindAnyObjectByType<CameraAimController>();

            if (aimController == null)
            {
                yield return new WaitForSeconds(0.2f);
                timeout -= 0.2f;
            }
        }

        if (aimController == null)
        {
            yield break;
        }

        aimController.UpdateBounds(sceneBounds);
    }
}
