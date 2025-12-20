using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    public GameObject pauseMenuPanel;
    public GameObject overLay;
    public GameObject interactionPanel;
    public TextMeshProUGUI interactionText;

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

    [Header("Fade UI")]
    public Image fadePanel;
    public GameObject livesHolder;
    public TextMeshProUGUI livesText;

    private float targetStaminaFill = 1f;
    private float targetHealthFill = 1f;
    private float targetBossHealthFill = 0f;
    public float barSmoothSpeed = 10f;

    // Khởi tạo Singleton UI
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    // Đăng ký sự kiện máu Player
    void Start()
    {
        PlayerHealth playerHealth = Object.FindFirstObjectByType<PlayerHealth>();
        if (playerHealth != null) playerHealth.OnHealthChanged += UpdateHealthUI;

        if (interactionPanel != null) interactionPanel.SetActive(false);
    }

    // Làm mượt các thanh trượt UI
    void Update()
    {
        if (staminaSlider != null)
            staminaSlider.value = Mathf.Lerp(staminaSlider.value, targetStaminaFill, Time.deltaTime * barSmoothSpeed);

        if (healthSlider != null)
            healthSlider.value = Mathf.Lerp(healthSlider.value, targetHealthFill, Time.deltaTime * barSmoothSpeed);

        if (bossHealthSlider != null)
            bossHealthSlider.value = Mathf.Lerp(bossHealthSlider.value, targetBossHealthFill, Time.deltaTime * barSmoothSpeed);
    }

    // ---------------- HUD UPDATES ----------------

    // Cập nhật thanh máu Player
    public void UpdateHealthUI(float current, float max)
    {
        targetHealthFill = (max > 0) ? current / max : 0;
    }

    // Cập nhật thanh thể lực
    public void UpdateStamina(float current, float max)
    {
        targetStaminaFill = (max > 0) ? current / max : 0;
    }

    // Hiển thị tiền
    public void UpdateMoney(int amount)
    {
        if (moneyText != null) moneyText.text = amount.ToString("D4");
    }

    // Hiển thị số thẻ
    public void UpdateCards(int amount)
    {
        if (cardText != null) cardText.text = amount.ToString("D4");
    }

    // Score Animation
    private int currentDisplayedScore = 0;
    private int targetScore = 0;
    private Coroutine scoreCoroutine;

    // Hiển thị điểm số với hiệu ứng chạy số
    public void UpdateScore(int amount)
    {
        targetScore = amount;
        if (scoreCoroutine != null) StopCoroutine(scoreCoroutine);
        scoreCoroutine = StartCoroutine(UpdateScoreRoutine());
    }

    // Coroutine chạy hiệu ứng điểm số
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

    // ---------------- WEAPON UI ----------------

    // Cập nhật thanh đạn vũ khí
    public void UpdateAmmo(int slot, float current, float max)
    {
        if (slot >= 0 && slot < weaponSlots.Length && weaponSlots[slot].ammoSlider != null)
        {
            weaponSlots[slot].ammoSlider.maxValue = max;
            weaponSlots[slot].ammoSlider.value = current;
        }
    }

    // Cập nhật icon vũ khí
    public void UpdateWeaponIcon(int slot, Sprite icon)
    {
        if (slot >= 0 && slot < weaponSlots.Length && weaponSlots[slot].icon != null)
        {
            weaponSlots[slot].icon.sprite = icon;
            weaponSlots[slot].icon.enabled = (icon != null);
            if (icon != null) weaponSlots[slot].icon.color = Color.white;
        }
    }

    // Đánh dấu slot vũ khí đang chọn
    public void SetActiveSlot(int slot)
    {
        for (int i = 0; i < weaponSlots.Length; i++)
        {
            bool isActive = (i == slot);
            if (weaponSlots[i].selectionOutline != null) weaponSlots[i].selectionOutline.enabled = isActive;

            if (weaponSlots[i].root != null)
            {
                var cg = weaponSlots[i].root.GetComponent<CanvasGroup>();
                if (cg == null) cg = weaponSlots[i].root.AddComponent<CanvasGroup>();
                cg.alpha = isActive ? 1f : 0.5f;
            }
        }
    }

    // Ẩn hiện slot vũ khí
    public void SetSlotVisibility(int slot, bool isVisible)
    {
        if (slot >= 0 && slot < weaponSlots.Length && weaponSlots[slot].root != null)
            weaponSlots[slot].root.SetActive(isVisible);
    }

    // ---------------- MENUS & PANELS ----------------

    // Bật tắt menu tạm dừng
    public void SetPauseMenu(bool isActive)
    {
        if (pauseMenuPanel != null)
        {
            if (overLay != null) overLay.SetActive(isActive);
            pauseMenuPanel.SetActive(isActive);
        }
    }

    // Bật tắt thanh máu Boss
    public void SetBossHealthActive(bool isActive)
    {
        if (bossHUDContainer != null) bossHUDContainer.SetActive(isActive);
        else if (bossHealthSlider != null) bossHealthSlider.gameObject.SetActive(isActive);
    }

    // Cập nhật máu Boss
    public void UpdateBossHealth(float current, float max)
    {
        if (bossHealthSlider != null)
            targetBossHealthFill = (max > 0) ? current / max : 0;
    }

    // Hiện gợi ý tương tác
    public void ShowInteractionPrompt(string text)
    {
        if (interactionPanel != null)
        {
            interactionPanel.SetActive(true);
            if (interactionText != null) interactionText.text = text;
        }
    }

    // Ẩn gợi ý tương tác
    public void HideInteractionPrompt()
    {
        if (interactionPanel != null) interactionPanel.SetActive(false);
    }

    // ---------------- LIVES & FADE UI ----------------

    // Cập nhật số mạng
    public void SetLivesText(int value)
    {
        if (livesText != null) livesText.text = $"X {value}";
    }

    // Bật tắt hiển thị mạng
    public void SetLivesHolderActive(bool isActive)
    {
        if (livesHolder != null) livesHolder.SetActive(isActive);
        else if (livesText != null) livesText.gameObject.SetActive(isActive);
    }

    // Hiệu ứng tối dần màn hình
    public void FadeOut(float duration, System.Action onComplete = null)
    {
        if (fadePanel != null)
        {
            SetLivesHolderActive(false);
            fadePanel.gameObject.SetActive(true);
            StartCoroutine(FadeRoutine(0f, 1f, duration, onComplete));
        }
    }

    // Hiệu ứng sáng dần màn hình
    public void FadeIn(float duration, System.Action onComplete = null)
    {
        if (fadePanel != null)
        {
            fadePanel.gameObject.SetActive(true);
            StartCoroutine(FadeRoutine(1f, 0f, duration, () => {
                fadePanel.gameObject.SetActive(false);
                SetLivesHolderActive(false);
                onComplete?.Invoke();
            }));
        }
    }

    // Coroutine xử lý Fade logic
    System.Collections.IEnumerator FadeRoutine(float start, float end, float duration, System.Action onComplete)
    {
        float timer = 0f;
        Color c = fadePanel.color;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(start, end, timer / duration);
            fadePanel.color = new Color(c.r, c.g, c.b, alpha);
            yield return null;
        }
        fadePanel.color = new Color(c.r, c.g, c.b, end);
        onComplete?.Invoke();
    }
}