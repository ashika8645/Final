using UnityEngine;

public enum PickupType { Health, Money, Card, Weapon }

public class PickupItem : MonoBehaviour, IInteractable
{
    [Header("Settings")]
    public PickupType type;
    public int value = 1;
    public bool requiresInteraction = false;
    
    [Header("Weapon")]
    public string weaponName;

    [Header("FX")]
    public GameObject pickupEffect;
    public AudioClip pickupSound;

    private float spawnTime;
    public float delayPickupTime = 3f;

    // Khởi tạo và thiết lập bỏ qua va chạm tạm thời
    void Start()
    {
        spawnTime = Time.time;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Collider2D pCol = player.GetComponent<Collider2D>();
            Collider2D[] myCols = GetComponents<Collider2D>();

            if (pCol != null)
            {
                foreach (var col in myCols)
                    if (!col.isTrigger) Physics2D.IgnoreCollision(col, pCol, true);
            }
        }
    }

    // Tự động thu thập nếu không cần tương tác thủ công
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (Time.time < spawnTime + delayPickupTime) return;
            if (requiresInteraction || type == PickupType.Weapon) return;
            ApplyPickup(collision.gameObject);
        }
    }

    // Tương tác thủ công để thu thập
    public void Interact(GameObject player)
    {
        if (Time.time < spawnTime + delayPickupTime) return;
        ApplyPickup(player);
    }

    // Hiển thị gợi ý tương tác
    public string GetInteractionPrompt()
    {
        switch (type)
        {
            case PickupType.Weapon: return $"Press F to Equip {weaponName}";
            case PickupType.Health: return "Press F to Heal";
            case PickupType.Money: return "Press F to Pickup Money";
            case PickupType.Card: return "Press F to Pickup Card";
            default: return "Press F to Pickup";
        }
    }

    // Xử lý hiệu ứng khi thu thập vật phẩm
    void ApplyPickup(GameObject player)
    {
        bool collected = false;

        switch (type)
        {
            case PickupType.Health:
                if (player.TryGetComponent(out PlayerHealth h)) { h.Heal(value); collected = true; }
                break;
            case PickupType.Money:
                if (GameManager.Instance != null) { GameManager.Instance.AddMoney(value); collected = true; }
                break;
            case PickupType.Card:
                if (GameManager.Instance != null) { GameManager.Instance.AddCard(value); collected = true; }
                break;
            case PickupType.Weapon:
                if (player.TryGetComponent(out WeaponSwitcher s)) { s.UnlockWeapon(weaponName); collected = true; }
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
