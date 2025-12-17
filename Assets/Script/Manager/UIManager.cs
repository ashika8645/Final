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
    public Slider staminaSlider;
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI cardText;
    public TextMeshProUGUI scoreText; 

    [Header("Boss HUD")]
    public GameObject bossHUDContainer;
    public Slider bossHealthSlider;
    
    [System.Serializable]
    public struct WeaponSlot
    {
        public GameObject root;
        public Image icon;
        public Slider ammoSlider; 
        public Image selectionOutline;
    }

    public WeaponSlot[] weaponSlots; 

    private float targetStaminaFill = 1f;
    private float targetHealthFill = 1f;
    private float targetBossHealthFill = 0f;
    
    [Header("Settings")]
    public float barSmoothSpeed = 10f;

    // Singleton pattern
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Subscribe to events
    void Start()
    {
        PlayerHealth playerHealth = Object.FindFirstObjectByType<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += UpdateHealthUI;
        }
    }

    // Update UI elements smoothly
    void Update()
    {
        if (staminaSlider != null)
        {
            staminaSlider.value = Mathf.Lerp(staminaSlider.value, targetStaminaFill, Time.deltaTime * barSmoothSpeed);
        }

        if (healthSlider != null)
        {
            healthSlider.value = Mathf.Lerp(healthSlider.value, targetHealthFill, Time.deltaTime * barSmoothSpeed);
        }

        if (bossHealthSlider != null)
        {
             bossHealthSlider.value = Mathf.Lerp(bossHealthSlider.value, targetBossHealthFill, Time.deltaTime * barSmoothSpeed);
        }
    }

    // Update player health UI
    public void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        if (maxHealth > 0)
            targetHealthFill = currentHealth / maxHealth;
        else
            targetHealthFill = 0;
    }

    // Update player stamina UI
    public void UpdateStamina(float currentStamina, float maxStamina)
    {
        if (staminaSlider != null)
        {
             if (maxStamina > 0) targetStaminaFill = currentStamina / maxStamina;
             else targetStaminaFill = 0;
        }
    }

    // Update money text
    public void UpdateMoney(int amount)
    {
        if (moneyText != null) moneyText.text = amount.ToString("D4");
    }

    // Update card count text
    public void UpdateCards(int amount)
    {
         if (cardText != null) cardText.text = amount.ToString("D4");
    }

    private int currentDisplayedScore = 0;
    private int targetScore = 0;
    private Coroutine scoreCoroutine;

    // Update score with animation
    public void UpdateScore(int amount)
    {
        targetScore = amount;
        if (scoreCoroutine != null) StopCoroutine(scoreCoroutine);
        scoreCoroutine = StartCoroutine(UpdateScoreRoutine());
    }

    // Coroutine to animate score change
    System.Collections.IEnumerator UpdateScoreRoutine()
    {
        while (currentDisplayedScore < targetScore)
        {
            currentDisplayedScore += 100;
            if (currentDisplayedScore > targetScore) currentDisplayedScore = targetScore;
            
            if (scoreText != null) scoreText.text = currentDisplayedScore.ToString("D4");
            
            yield return new WaitForSeconds(0.05f);
        }
        currentDisplayedScore = targetScore;
        if (scoreText != null) scoreText.text = currentDisplayedScore.ToString("D4");
    }

    // Update weapon ammo UI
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

    // Update weapon icon
    public void UpdateWeaponIcon(int slotIndex, Sprite icon)
    {
        if (slotIndex >= 0 && slotIndex < weaponSlots.Length)
        {
            Image iconImg = weaponSlots[slotIndex].icon;
            if (iconImg != null)
            {
                iconImg.sprite = icon;
                iconImg.enabled = (icon != null);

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

    // Highlight active weapon slot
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
    
    // Toggle pause menu
    public void SetPauseMenu(bool isActive)
    {
        if (pauseMenuPanel != null)
        {
            if (overLay != null) overLay.SetActive(isActive);
            pauseMenuPanel.SetActive(isActive);
        }
    }
    
    // Update boss health UI
    public void UpdateBossHealth(float currentHealth, float maxHealth)
    {
        if (bossHealthSlider != null)
        {
            if (maxHealth > 0)
                targetBossHealthFill = currentHealth / maxHealth;
            else
                targetBossHealthFill = 0;
        }
    }

    // Toggle boss HUD visibility
    public void SetBossHealthActive(bool isActive)
    {
        if (bossHUDContainer != null)
        {
            bossHUDContainer.SetActive(isActive);
        }
        else if (bossHealthSlider != null)
        {
            bossHealthSlider.gameObject.SetActive(isActive);
        }
    }
}