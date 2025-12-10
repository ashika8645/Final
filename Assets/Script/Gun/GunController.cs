using System.Collections;
using UnityEngine;

public enum FireType { Single, Burst, Auto, Shotgun }

public class GunController : MonoBehaviour
{
    // ... (Giữ nguyên các Header Stats, Accuracy, Burst, Shotgun, Ammo) ...
    [Header("Gun Stats")]
    public FireType fireType;
    public float fireRate = 0.5f;
    public float shootForce = 20f;

    [Header("Accuracy & Zoom")]
    public float inaccuracy = 0f;
    public float zoomSpreadMultiplier = 0.5f;

    [Header("Burst Settings")]
    public int burstCount = 3;
    public float burstDelay = 0.05f;

    [Header("Shotgun Settings")]
    public int pelletCount = 5;
    public float spreadAngle = 15f;

    [Header("Ammo & Reload")]
    public int magazineSize = 30;
    public float reloadTime = 1.5f;
    public bool autoReload = true;

    [Header("Visual Effects")]
    public GameObject muzzleFlashPrefab;
    
    [Header("UI Settings")]
    public Sprite weaponIcon; // Hãy gán thủ công trong Inspector để chắc chắn

    [Header("Bullet Types")]
    public GameObject[] bulletPrefabs;

    [Header("References")]
    public Transform firePoint;

    [HideInInspector] public int slotIndex = -1; 

    private int currentAmmo = -1;
    private int currentBulletIndex = 0;
    private float nextFireTime;
    private bool isReloading = false;
    private bool isShooting = false;

    // Getter an toàn cho WeaponSwitcher dùng
    public float GetCurrentAmmo()
    {
        EnsureInitialized();
        return (float)currentAmmo;
    }

    public void Initialize()
    {
        EnsureInitialized();

        if (weaponIcon == null)
        {
            if (!TryGetComponent(out SpriteRenderer sr))
            {
                sr = GetComponentInChildren<SpriteRenderer>();
            }
            
            if (sr != null) 
            {
                weaponIcon = sr.sprite;
            }
            else
            {
                Debug.LogWarning($"[GunController] No Weapon Icon found for {gameObject.name}");
            }
        }
    }

    private void EnsureInitialized()
    {
        if (currentAmmo == -1)
        {
            currentAmmo = magazineSize;
        }
    }

    public void TriggerAmmoEvent(float ammoOverride = -1)
    {
         EnsureInitialized();
         
         // Chỉ gọi UI update nếu slotIndex hợp lệ
         if (UIManager.Instance != null && slotIndex != -1)
         {
             float displayAmmo = (ammoOverride >= 0) ? ammoOverride : (float)currentAmmo;
             UIManager.Instance.UpdateAmmo(slotIndex, displayAmmo, (float)magazineSize);
         }
    }

    void Awake()
    {
        Initialize();
    }

    void OnEnable()
    {
        isReloading = false;
        isShooting = false;
        // Quan trọng: Gọi update UI ngay khi bật súng
        TriggerAmmoEvent();
    }

    // ... (Giữ nguyên Start, Update, HandleInput, Shoot, CreateBullet, ShootBurst) ...
    
    void Start() { TriggerAmmoEvent(); }

    void Update()
    {
        if (Time.timeScale == 0) return;
        if (isReloading) return;

        if (Input.GetKeyDown(KeyCode.Q)) SwitchBulletType();

        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < magazineSize)
        {
            StartCoroutine(Reload());
            return;
        }

        if (currentAmmo <= 0)
        {
            if (autoReload && (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0)))
                StartCoroutine(Reload());
            return;
        }

        HandleInput();
    }

    void HandleInput()
    {
        if (fireType == FireType.Auto) isShooting = Input.GetMouseButton(0);
        else isShooting = Input.GetMouseButtonDown(0);

        if (isShooting && Time.time >= nextFireTime)
        {
            if (fireType == FireType.Burst) StartCoroutine(ShootBurst());
            else Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        if (currentAmmo <= 0) return;

        SoundManager.PlaySoundRandom(SoundType.Shoot, 0.9f, 1.1f); 

        currentAmmo--;
        TriggerAmmoEvent(); // Cập nhật Slider

        if (muzzleFlashPrefab != null)
            Instantiate(muzzleFlashPrefab, firePoint.position, firePoint.rotation, firePoint);

        // ... (Logic bắn đạn giữ nguyên) ...
        bool isZooming = Input.GetMouseButton(1);
        float spreadMultiplier = isZooming ? zoomSpreadMultiplier : 1f;

        if (fireType == FireType.Shotgun)
        {
            float currentSpreadAngle = spreadAngle * spreadMultiplier;
            for (int i = 0; i < pelletCount; i++)
            {
                float randomSpread = Random.Range(-currentSpreadAngle, currentSpreadAngle);
                Quaternion bulletRotation = firePoint.rotation * Quaternion.Euler(0, 0, randomSpread);
                CreateBullet(bulletRotation);
            }
        }
        else
        {
            float currentInaccuracy = inaccuracy * spreadMultiplier;
            Quaternion bulletRotation = firePoint.rotation;
            if (currentInaccuracy > 0)
            {
                float randomSpread = Random.Range(-currentInaccuracy, currentInaccuracy);
                bulletRotation = firePoint.rotation * Quaternion.Euler(0, 0, randomSpread);
            }
            CreateBullet(bulletRotation);
        }
    }

    void CreateBullet(Quaternion rotation)
    {
        if (bulletPrefabs.Length == 0) return;
        GameObject bullet = Instantiate(bulletPrefabs[currentBulletIndex], firePoint.position, rotation);
        
        if (bullet.TryGetComponent(out Rigidbody2D rb))
        {
            rb.AddForce(bullet.transform.right * shootForce, ForceMode2D.Impulse);
        }
    }

    IEnumerator ShootBurst()
    {
        nextFireTime = Time.time + fireRate + (burstCount * burstDelay);
        for (int i = 0; i < burstCount; i++)
        {
            if (currentAmmo > 0)
            {
                Shoot();
                yield return new WaitForSeconds(burstDelay);
            }
            else break;
        }
    }

    IEnumerator Reload()
    {
        isReloading = true;
        SoundManager.PlaySoundRandom(SoundType.Reload, 0.95f, 1.05f);
        
        float timer = 0f;
        while (timer < reloadTime)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / reloadTime);
            
            // Hiệu ứng slider chạy lên
            float animatedAmmo = Mathf.Lerp(0, magazineSize, progress);
            TriggerAmmoEvent(animatedAmmo);

            yield return null;
        }
        
        currentAmmo = magazineSize;
        TriggerAmmoEvent(); // Đảm bảo slider đầy 100%
        isReloading = false;
    }

    void SwitchBulletType()
    {
        if (bulletPrefabs.Length == 0) return;
        currentBulletIndex++;
        if (currentBulletIndex >= bulletPrefabs.Length) currentBulletIndex = 0;
    }
}