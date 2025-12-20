using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorController : MonoBehaviour, IInteractable
{
    [Header("Door State")]
    public bool isOpen = false;
    
    [Header("Transition Settings")]
    public string sceneToLoad;
    public string spawnTagInNextScene;

    [Header("Unlock Settings")]
    public bool requiresKey = true;
    public int cardCost = 1;
    public string lockedMessage = "Locked (Requires 1 Card)";
    public string openMessage = "Press F to Open";
    public string enterMessage = "Press F to Enter";

    [Header("Animation Settings")]
    public Transform doorVisual; // The moving part of the door
    public Vector2 slideOffset = new Vector2(3f, 0f); // Direction and distance (3f right by default)
    public float movementSpeed = 2f;

    private bool isAnimating = false;

    private bool isSystemLocked = false;

    public string GetInteractionPrompt()
    {
        if (isAnimating) return ""; // No prompt while moving
        if (isSystemLocked) return "Locked by Security System";
        
        if (isOpen) return enterMessage;

        if (requiresKey) return openMessage;
        
        return "Press F to Open";
    }

    public void Interact(GameObject interactor)
    {
        if (isAnimating || isSystemLocked) return;

        if (!isOpen)
        {
            TryOpenDoor();
        }
        else
        {
            EnterDoor();
        }
    }

    public void CloseDoor()
    {
        if (isOpen && !isAnimating)
        {
            StartCoroutine(CloseDoorAnimation());
        }
    }

    public void SetSystemLock(bool locked)
    {
        isSystemLocked = locked;
    }

    System.Collections.IEnumerator CloseDoorAnimation()
    {
        isAnimating = true;
        
        Vector3 currentPos = doorVisual != null ? doorVisual.localPosition : Vector3.zero;
        // Giả sử vị trí ban đầu là targetPos - offset (vì Open là + offset)
        // Tuy nhiên tốt hơn là lưu startPos ban đầu.
        // Để đơn giản, ta sẽ trừ offset đi từ vị trí hiện tại (nếu đang mở thì nó đang ở vị trí + offset)
        Vector3 targetPos = currentPos - (Vector3)slideOffset;

        if (doorVisual != null)
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * movementSpeed;
                doorVisual.localPosition = Vector3.Lerp(currentPos, targetPos, t);
                yield return null;
            }
            doorVisual.localPosition = targetPos;
        }

        isOpen = false;
        isAnimating = false;
    }

    public void ForceOpen()
    {
        if (!isOpen && !isAnimating)
        {
            StartCoroutine(OpenDoorAnimation());
        }
    }

    void TryOpenDoor()
    {
        if (requiresKey)
        {
            if (GameManager.Instance != null && GameManager.Instance.currentCards >= cardCost)
            {
                GameManager.Instance.AddCard(-cardCost); // Deduct card
                StartCoroutine(OpenDoorAnimation());
                if (UIManager.Instance != null) UIManager.Instance.ShowInteractionPrompt(enterMessage); // Update prompt immediately
            }
            else
            {
                // Show "LOCKED" feedback
                Debug.Log("Not enough cards!");
                if (UIManager.Instance != null) UIManager.Instance.ShowInteractionPrompt("Need Key Card!");
            }
        }
        else
        {
            StartCoroutine(OpenDoorAnimation());
        }
    }

    System.Collections.IEnumerator OpenDoorAnimation()
    {
        isAnimating = true;
        
        // Play Sound
        //SoundManager.PlaySoundRandom(SoundType.Button, 1f, 1f); // Using Button sound as placeholder

        Vector3 startPos = doorVisual != null ? doorVisual.localPosition : Vector3.zero;
        Vector3 targetPos = startPos + (Vector3)slideOffset;

        if (doorVisual != null)
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * movementSpeed;
                doorVisual.localPosition = Vector3.Lerp(startPos, targetPos, t);
                yield return null;
            }
            doorVisual.localPosition = targetPos;
        }

        isOpen = true;
        isAnimating = false;
    }

    void EnterDoor()
    {
        if (string.IsNullOrEmpty(sceneToLoad))
        {
             Debug.Log("Scene to load is not set!");
             return;
        }

        StartCoroutine(TransitionSequence());
    }

    System.Collections.IEnumerator TransitionSequence()
    {
        // Set Spawn Tag for next scene
        if (GameManager.Instance != null)
        {
            GameManager.Instance.targetSpawnTag = spawnTagInNextScene;
        }

        // Freeze Player? Optional
        
        // Fade Out UI
        if (UIManager.Instance != null)
        {
            bool fadeComplete = false;
            UIManager.Instance.FadeOut(0.5f, () => fadeComplete = true);
            yield return new WaitUntil(() => fadeComplete);
        }
        else
        {
            yield return new WaitForSeconds(0.5f);
        }

        // Load Scene
        SceneManager.LoadScene(sceneToLoad);
    }
}
