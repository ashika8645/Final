using System.Collections;
using UnityEngine;

public enum FireType { Single, Burst, Auto, Shotgun }

public class GunController : MonoBehaviour
{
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

    [Header("Bullet Types (Switch with Q)")]
    public GameObject[] bulletPrefabs;

    [Header("References")]
    public Transform firePoint;

    private int currentAmmo;
    private int currentBulletIndex = 0;
    private float nextFireTime;
    private bool isReloading = false;
    private bool isShooting = false;

    void Start()
    {
        currentAmmo = magazineSize;
    }

    void Update()
    {
        if (isReloading) return;

        if (Input.GetKeyDown(KeyCode.Q))
        {
            SwitchBulletType();
        }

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
        if (fireType == FireType.Auto)
        {
            isShooting = Input.GetMouseButton(0);
        }
        else
        {
            isShooting = Input.GetMouseButtonDown(0);
        }

        if (isShooting && Time.time >= nextFireTime)
        {
            if (fireType == FireType.Burst)
            {
                StartCoroutine(ShootBurst());
            }
            else
            {
                Shoot();
            }

            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        if (currentAmmo <= 0) return;

        currentAmmo--;

        if (muzzleFlashPrefab != null)
        {
            Instantiate(muzzleFlashPrefab, firePoint.position, firePoint.rotation, firePoint);
        }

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
        GameObject bullet = Instantiate(bulletPrefabs[currentBulletIndex], firePoint.position, rotation);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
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
            else
            {
                break;
            }
        }
    }

    IEnumerator Reload()
    {
        isReloading = true;
        Debug.Log("Reloading...");
        yield return new WaitForSeconds(reloadTime);
        currentAmmo = magazineSize;
        isReloading = false;
        Debug.Log("Reload Complete!");
    }

    void SwitchBulletType()
    {
        if (bulletPrefabs.Length == 0) return;
        currentBulletIndex++;
        if (currentBulletIndex >= bulletPrefabs.Length) currentBulletIndex = 0;
        Debug.Log("Switched to: " + bulletPrefabs[currentBulletIndex].GetComponent<BulletBehavior>().type);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 200, 20), $"Ammo: {currentAmmo} / {magazineSize}");
        GUI.Label(new Rect(10, 30, 200, 20), $"Mode: {fireType}");
        if (bulletPrefabs.Length > 0)
            GUI.Label(new Rect(10, 50, 200, 20), $"Bullet: {bulletPrefabs[currentBulletIndex].GetComponent<BulletBehavior>().type}");

        if (isReloading)
            GUI.Label(new Rect(Screen.width / 2, Screen.height / 2, 100, 20), "RELOADING...");
    }
}