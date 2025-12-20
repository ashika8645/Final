using UnityEngine;
using System.Collections.Generic;

public class InteractableChest : MonoBehaviour, IInteractable
{
    [Header("Settings")]
    public string chestName = "Chest";
    public bool isOpened = false;
    
    [Header("Rewards")]
    public int moneyReward = 0;
    public List<GameObject> lootTable; // List of possible items to drop
    public Transform spawnPoint;
    public float flingForce = 5f; // Force to eject items

    [Header("Components")]
    public Animator anim;
    public AudioClip openSound;

    // Execute interaction logic
    public void Interact(GameObject player)
    {
        if (isOpened) return;

        OpenChest();
    }

    // Return prompt text
    public string GetInteractionPrompt()
    {
        return isOpened ? "" : $"Press F to Open {chestName}";
    }

    // Handle chest opening
    void OpenChest()
    {
        isOpened = true;

        if (anim != null) anim.SetTrigger("Open");
        if (openSound != null) AudioSource.PlayClipAtPoint(openSound, transform.position);

        if (moneyReward > 0 && GameManager.Instance != null)
        {
            GameManager.Instance.AddMoney(moneyReward);
        }

        SpawnRandomLoot();
    }

    void SpawnRandomLoot()
    {
        if (lootTable != null && lootTable.Count > 0)
        {
            // Pick random item
            int index = Random.Range(0, lootTable.Count);
            GameObject prefab = lootTable[index];

            if (prefab != null)
            {
                Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
                GameObject droppedArgs = Instantiate(prefab, pos, Quaternion.identity);

                // Apply Physics Force
                if (droppedArgs.TryGetComponent(out Rigidbody2D rb))
                {
                    // Random direction: Mostly up/sideways
                    Vector2 dir = new Vector2(Random.Range(-0.8f, 0.8f), Random.Range(1f, 1.5f)).normalized;
                    rb.AddForce(dir * flingForce, ForceMode2D.Impulse);
                }
            }
        }
    }
}
