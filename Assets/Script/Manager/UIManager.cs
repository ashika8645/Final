using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI Panels")]
    public GameObject pauseMenuPanel;
    public GameObject overLay;

    [Header("HUD")]
    public Slider healthSlider;
    
    [System.Serializable]
    public struct WeaponSlot
    {
        public GameObject root;
        public Image icon;
        public Slider ammoSlider; 
        public Image selectionOutline;
    }

    public WeaponSlot[] weaponSlots; 

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        PlayerHealth playerHealth = Object.FindFirstObjectByType<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += UpdateHealthUI;
            // Force initial update just in case
        }
    }

    // ... (UpdateHealthUI giữ nguyên) ...
    public void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        if (healthSlider != null) healthSlider.value = currentHealth / maxHealth;
    }

    public void UpdateAmmo(int slotIndex, float currentAmmo, float maxAmmo)
    {
        if (slotIndex >= 0 && slotIndex < weaponSlots.Length)
        {
            var slider = weaponSlots[slotIndex].ammoSlider;
            if (slider != null)
            {
                slider.maxValue = maxAmmo;
                slider.value = currentAmmo;
            }
            else
            {
                Debug.LogWarning($"[UIManager] Slot {slotIndex} missing AmmoSlider!");
            }
        }
    }

    public void UpdateWeaponIcon(int slotIndex, Sprite icon)
    {
        if (slotIndex >= 0 && slotIndex < weaponSlots.Length)
        {
            Image iconImg = weaponSlots[slotIndex].icon;
            if (iconImg != null)
            {
                iconImg.sprite = icon;
                iconImg.enabled = (icon != null);

                // Fix: Reset color if icon was previously transparent
                if (icon != null)
                {
                    iconImg.color = Color.white; 
                }
            }
            else
            {
                Debug.LogWarning($"[UIManager] Slot {slotIndex} missing Icon Image!");
            }
        }
    }

    public void SetActiveSlot(int slotIndex)
    {
        for (int i = 0; i < weaponSlots.Length; i++)
        {
            if (i >= weaponSlots.Length) break;

            bool isActive = (i == slotIndex);
            
            if (weaponSlots[i].selectionOutline != null)
                weaponSlots[i].selectionOutline.enabled = isActive;
            
             if (weaponSlots[i].root != null)
             {
                 CanvasGroup cg = weaponSlots[i].root.GetComponent<CanvasGroup>();
                 if (cg == null) cg = weaponSlots[i].root.AddComponent<CanvasGroup>();
                 cg.alpha = isActive ? 1f : 0.5f;
             }
        }
    }
    
    // ... (SetPauseMenu giữ nguyên) ...
    public void SetPauseMenu(bool isActive)
    {
        if (pauseMenuPanel != null)
        {
            if (overLay != null) overLay.SetActive(isActive);
            pauseMenuPanel.SetActive(isActive);
        }
    }
}