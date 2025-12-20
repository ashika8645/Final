using UnityEngine;

public class PersistentObject : MonoBehaviour
{
    [Tooltip("Unique ID to prevent duplicates (e.g., 'Player').")]
    public string objectID;

    void Awake()
    {
        // Check for duplicates
        PersistentObject[] objs = Object.FindObjectsByType<PersistentObject>(FindObjectsSortMode.None);
        foreach (var obj in objs)
        {
            if (obj != this && obj.objectID == this.objectID)
            {
                Destroy(gameObject);
                return;
            }
        }

        DontDestroyOnLoad(gameObject);
    }
}
