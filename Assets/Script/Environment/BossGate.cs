using UnityEngine;
using System.Collections;

public class BossGate : MonoBehaviour
{
    [Header("Movement Settings")]
    public Vector3 moveOffset = new Vector3(0, -4f, 0); // Di chuyển xuống 4 đơn vị
    public float speed = 5f;

    private Vector3 initialPosition;
    private bool isClosed = false;

    void Start()
    {
        initialPosition = transform.position;
    }

    public void Close()
    {
        if (isClosed) return;
        StopAllCoroutines();
        StartCoroutine(MoveRoutine(initialPosition + moveOffset));
        isClosed = true;
    }

    public void Open()
    {
        if (!isClosed) return;
        StopAllCoroutines();
        StartCoroutine(MoveRoutine(initialPosition));
        isClosed = false;
    }

    IEnumerator MoveRoutine(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            yield return null;
        }
        transform.position = target;
    }
    
    // Debug preview position
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + moveOffset);
        Gizmos.DrawWireCube(transform.position + moveOffset, Vector3.one * 0.5f);
    }
}
