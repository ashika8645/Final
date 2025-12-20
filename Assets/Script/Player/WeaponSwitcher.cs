using UnityEngine;
using System.Collections.Generic;

public class WeaponSwitcher : MonoBehaviour
{
    [Header("Components")]
    public Animator anim;

    [Header("Weapons")]
    public GameObject weapon1;
    public GameObject weapon2;
    public List<GunController> unlockableGuns;

    private bool isMainGunUnlocked = false;
    public GunController CurrentGun { get; private set; }
    public event System.Action<GunController> OnWeaponSwitched;

    // Khởi tạo vũ khí mặc định
    void Start()
    {
        if (unlockableGuns != null)
            foreach (var gun in unlockableGuns) if (gun != null) gun.gameObject.SetActive(false);

        GunController temp = null;
        SetupWeapon(weapon2, 1, ref temp);

        if (weapon1 != null)
        {
            SetupWeapon(weapon1, 0, ref temp);
            weapon1.SetActive(false);
        }

        isMainGunUnlocked = false;
        if (UIManager.Instance != null) UIManager.Instance.SetSlotVisibility(0, false);

        EquipWeapon2();
    }

    // Xử lý Input đổi súng
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) && isMainGunUnlocked && weapon1 != null) EquipWeapon1();
        if (Input.GetKeyDown(KeyCode.Alpha2)) EquipWeapon2();
    }

    // Cấu hình ban đầu cho súng
    void SetupWeapon(GameObject obj, int index, ref GunController refGun)
    {
        if (obj == null) return;
        var gun = obj.GetComponentInChildren<GunController>(true);
        if (gun != null)
        {
            gun.slotIndex = index;
            gun.Initialize();
            UpdateUI(index, gun);
        }
    }

    // Cập nhật UI vũ khí
    void UpdateUI(int index, GunController gun)
    {
        if (UIManager.Instance != null && gun != null)
        {
            UIManager.Instance.UpdateWeaponIcon(index, gun.weaponIcon);
            UIManager.Instance.UpdateAmmo(index, gun.GetCurrentAmmo(), gun.magazineSize);
        }
    }

    // Mở khóa súng mới và vứt súng cũ
    public void UnlockWeapon(string gunName)
    {
        GunController newGun = unlockableGuns.Find(g => g.gameObject.name == gunName);
        if (newGun != null)
        {
            if (isMainGunUnlocked && weapon1 != null)
            {
                GunController current = unlockableGuns.Find(g => g != null && g.gameObject.activeSelf);
                if (current != null && current.pickupPrefab != null)
                {
                    GameObject dropped = Instantiate(current.pickupPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
                    if (dropped.TryGetComponent(out Rigidbody2D rb))
                        rb.AddForce(new Vector2(Random.Range(-2f, 2f), 3f), ForceMode2D.Impulse);
                }
            }

            foreach (var gun in unlockableGuns) if (gun != null) gun.gameObject.SetActive(false);

            newGun.gameObject.SetActive(true);
            newGun.slotIndex = 0;
            newGun.Initialize();
            isMainGunUnlocked = true;

            if (UIManager.Instance != null) UIManager.Instance.SetSlotVisibility(0, true);
            UpdateUI(0, newGun);
            EquipWeapon1();
        }
    }

    // Đổi súng theo index
    public void EquipWeaponAtIndex(int index)
    {
        if (index == 0) EquipWeapon1();
        else if (index == 1) EquipWeapon2();
    }

    // Trang bị vũ khí 1 (Súng chính)
    void EquipWeapon1()
    {
        if (weapon1 == null) return;
        if (weapon2 != null) weapon2.SetActive(false);
        weapon1.SetActive(true);

        if (anim != null) anim.SetBool("MainGun", true);
        CurrentGun = weapon1.GetComponentInChildren<GunController>(true);
        
        if (UIManager.Instance != null) UIManager.Instance.SetActiveSlot(0);
        OnWeaponSwitched?.Invoke(CurrentGun);
    }

    // Trang bị vũ khí 2 (Súng lục)
    void EquipWeapon2()
    {
        if (weapon2 == null) return;
        if (weapon1 != null) weapon1.SetActive(false);
        weapon2.SetActive(true);

        if (anim != null) anim.SetBool("MainGun", false);
        CurrentGun = weapon2.GetComponentInChildren<GunController>(true);

        if (UIManager.Instance != null) UIManager.Instance.SetActiveSlot(1);
        OnWeaponSwitched?.Invoke(CurrentGun);
    }
}