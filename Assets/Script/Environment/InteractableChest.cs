using UnityEngine;
using System.Collections.Generic;

public class InteractableChest : MonoBehaviour, IInteractable
{
    [Header("Settings")]
    public string chestName = "Chest";
    public bool isOpened = false;
    
    [Header("Rewards")]
    public int moneyReward = 0;
    public List<GameObject> lootTable;
    public Transform spawnPoint;
    public float flingForce = 5f;

    [Header("Components")]
    public Animator anim;
    public AudioClip openSound;

    // Logic tương tác mở rương
    public void Interact(GameObject player)
    {
        if (isOpened) return;

        OpenChest();
    }

    // Trả về text nhắc nhở tương tác
    public string GetInteractionPrompt()
    {
        return isOpened ? "" : $"Press F to Open {chestName}";
    }

    // Thực hiện hành động mở rương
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

    // Sinh vật phẩm ngẫu nhiên từ loot table
    void SpawnRandomLoot()
    {
        if (lootTable != null && lootTable.Count > 0)
        {
            int maxDrops = Mathf.Min(lootTable.Count, 3);
            int dropCount = Random.Range(1, maxDrops + 1);

            for (int i = 0; i < dropCount; i++)
            {
                int index = Random.Range(0, lootTable.Count);
                GameObject prefab = lootTable[index];

                if (prefab != null)
                {
                    Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
                    pos += new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(0f, 0.2f), 0);

                    GameObject droppedItem = Instantiate(prefab, pos, Quaternion.identity);

                    if (droppedItem.TryGetComponent(out Rigidbody2D rb))
                    {
                        Vector2 dir = new Vector2(Random.Range(-0.8f, 0.8f), Random.Range(1f, 1.5f)).normalized;
                        rb.AddForce(dir * flingForce, ForceMode2D.Impulse);
                    }
                }
            }
        }
    }
}
