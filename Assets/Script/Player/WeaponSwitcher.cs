using UnityEngine;

public class WeaponSwitcher : MonoBehaviour
{
    [Header("Components")]
    public Animator anim; 

    [Header("Weapon References")]
    // Kéo object cha (Holder) vào đây
    public GameObject weapon1; 
    public GameObject weapon2;

    public GunController CurrentGun { get; private set; }
    public event System.Action<GunController> OnWeaponSwitched;

    void Start()
    {
        GunController tempGun = null;
        SetupWeapon(weapon1, 0, ref tempGun);
        SetupWeapon(weapon2, 1, ref tempGun);

        // Equip Weapon 1 by default
        EquipWeapon1();
    }

    void SetupWeapon(GameObject weaponObj, int index, ref GunController gunRef)
    {
        if (weaponObj == null) return;

        var gun = weaponObj.GetComponentInChildren<GunController>(true);
        if (gun != null)
        {
            gun.slotIndex = index;
            gun.Initialize();
            
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateWeaponIcon(index, gun.weaponIcon);
                UIManager.Instance.UpdateAmmo(index, gun.GetCurrentAmmo(), gun.magazineSize);
            }
        }
        else
        {
            Debug.LogError($"[WeaponSwitcher] No GunController found in children of {weaponObj.name}");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) EquipWeapon1();
        if (Input.GetKeyDown(KeyCode.Alpha2)) EquipWeapon2();
    }

    void EquipWeapon1()
    {
        if (weapon1 == null) return;

        // Tắt object cha của súng 2
        if (weapon2 != null) weapon2.SetActive(false);
        
        // Bật object cha của súng 1
        weapon1.SetActive(true);

        if (anim != null) anim.SetBool("MainGun", true);

        // Tìm lại script trong con để gán vào CurrentGun
        CurrentGun = weapon1.GetComponentInChildren<GunController>(true);
        
        if (UIManager.Instance != null) UIManager.Instance.SetActiveSlot(0);

        OnWeaponSwitched?.Invoke(CurrentGun);
    }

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