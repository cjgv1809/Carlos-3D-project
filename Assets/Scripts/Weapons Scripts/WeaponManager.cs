using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [SerializeField] private WeaponHandler[] weapons;

    private int currentWeaponIndex = 0;

    void Start()
    {
        InitializeWeapons();
    }

    void Update()
    {
        HandleKeyboardInput();
        HandleMouseScroll();
    }

    void InitializeWeapons()
    {
        if (weapons == null || weapons.Length == 0) return;

        foreach (var weapon in weapons)
            if (weapon) weapon.gameObject.SetActive(false);

        weapons[0].gameObject.SetActive(true);
        currentWeaponIndex = 0;
    }

    void HandleKeyboardInput()
    {
        if (weapons == null) return;

        for (int i = 0; i < weapons.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                TurnOnSelectedWeapon(i);
                return;
            }
        }
    }

    void HandleMouseScroll()
    {
        if (weapons == null || weapons.Length == 0) return;

        float scroll = Input.GetAxis(MouseAxis.MOUSE_SCROLLWHEEL);

        if (scroll > 0f)
            TurnOnSelectedWeapon((currentWeaponIndex - 1 + weapons.Length) % weapons.Length);
        else if (scroll < 0f)
            TurnOnSelectedWeapon((currentWeaponIndex + 1) % weapons.Length);
    }

    void TurnOnSelectedWeapon(int weaponIndex)
    {
        if (weaponIndex == currentWeaponIndex) return;

        weapons[currentWeaponIndex]?.gameObject.SetActive(false);
        weapons[weaponIndex]?.gameObject.SetActive(true);

        currentWeaponIndex = weaponIndex;
    }

    public WeaponHandler GetCurrentSelectedWeapon() =>
        (weapons != null && weapons.Length > 0)
        ? weapons[currentWeaponIndex]
        : null;
}
