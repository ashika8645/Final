using UnityEngine;

public class WeaponSwitcher : MonoBehaviour
{
    [Header("Components")]
    public Animator anim; 

    [Header("Weapon References")]
    public GameObject weapon1; 
    public GameObject weapon2;

    public GunController CurrentGun { get; private set; }
    public event System.Action<GunController> OnWeaponSwitched;

    // Initialize weapons and equip default
    void Start()
    {
        GunController tempGun = null;
        SetupWeapon(weapon1, 0, ref tempGun);
        SetupWeapon(weapon2, 1, ref tempGun);

        EquipWeapon1();
    }

    // Configure weapon settings and UI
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

    // Handle weapon switch input
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) EquipWeapon1();
        if (Input.GetKeyDown(KeyCode.Alpha2)) EquipWeapon2();
    }

    // Switch to primary weapon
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

    // Switch to secondary weapon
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