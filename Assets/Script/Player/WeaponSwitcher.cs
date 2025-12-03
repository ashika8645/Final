using UnityEngine;

public class WeaponSwitcher : MonoBehaviour
{
    [Header("Components")]
    public Animator anim; 

    [Header("Weapon References")]
    public GameObject weapon1;
    public GameObject weapon2;

    void Start()
    {
        EquipWeapon1();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            EquipWeapon1();
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            EquipWeapon2();
        }
    }

    void EquipWeapon1()
    {
        if (weapon1 != null) weapon1.SetActive(true);
        if (weapon2 != null) weapon2.SetActive(false);

        if (anim != null)
        {
            anim.SetBool("MainGun", true);
        }
    }

    void EquipWeapon2()
    {
        if (weapon1 != null) weapon1.SetActive(false);
        if (weapon2 != null) weapon2.SetActive(true);

        if (anim != null)
        {
            anim.SetBool("MainGun", false);
        }
    }
}