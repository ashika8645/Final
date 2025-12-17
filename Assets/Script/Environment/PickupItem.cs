using UnityEngine;

public enum PickupType { Health, Money, Card }

public class PickupItem : MonoBehaviour
{
    [Header("Settings")]
    public PickupType type;
    public int value = 1; 

    [Header("FX")]
    public GameObject pickupEffect;
    public AudioClip pickupSound;

    // Handle pickup on trigger entry
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ApplyPickup(collision.gameObject);
        }
    }

    // Apply pickup effect to the player
    void ApplyPickup(GameObject player)
    {
        bool collected = false;

        switch (type)
        {
            case PickupType.Health:
                if (player.TryGetComponent(out PlayerHealth health))
                {
                    health.Heal((float)value);
                    collected = true;
                }
                break;

            case PickupType.Money:
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddMoney(value);
                    collected = true;
                }
                break;

            case PickupType.Card:
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddCard(value);
                    collected = true;
                }
                break;
        }

        if (collected)
        {
            if (pickupEffect != null) Instantiate(pickupEffect, transform.position, Quaternion.identity);
            if (pickupSound != null) AudioSource.PlayClipAtPoint(pickupSound, transform.position); 

            Destroy(gameObject);
        }
    }
}
