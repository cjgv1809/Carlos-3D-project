using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [SerializeField]
    private WeaponHandler[] weapons;

    private int currentWeaponIndex;

    void Start()
    {
        // Desactiva todas las armas antes de activar una
        foreach (var weapon in weapons)
            weapon.gameObject.SetActive(false);

        if (weapons.Length > 0)
        {
            currentWeaponIndex = 0;
            weapons[currentWeaponIndex].gameObject.SetActive(true);
        }
    }

    void Update()
    {
        HandleKeyboardInput();
        HandleMouseScroll();
    }

    // Cambiar con teclas numéricas (1, 2, 3...)
    void HandleKeyboardInput()
    {
        for (int i = 0; i < weapons.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                TurnOnSelectedWeapon(i);
                break;
            }
        }
    }

    // Cambiar con la rueda del mouse
    void HandleMouseScroll()
    {
        float scroll = Input.GetAxis(MouseAxis.MOUSE_SCROLLWHEEL);

        if (scroll > 0f) // Scroll hacia arriba
        {
            int prevIndex = (currentWeaponIndex - 1 + weapons.Length) % weapons.Length;
            TurnOnSelectedWeapon(prevIndex);
        }
        else if (scroll < 0f) // Scroll hacia abajo
        {
            int nextIndex = (currentWeaponIndex + 1) % weapons.Length;
            TurnOnSelectedWeapon(nextIndex);
        }
    }

    void TurnOnSelectedWeapon(int weaponIndex)
    {
        if (weaponIndex < 0 || weaponIndex >= weapons.Length)
            return;

        if (currentWeaponIndex == weaponIndex)
            return;

        // Desactiva la actual
        weapons[currentWeaponIndex].gameObject.SetActive(false);

        // Activa la nueva
        weapons[weaponIndex].gameObject.SetActive(true);

        currentWeaponIndex = weaponIndex;
    }

    public WeaponHandler GetCurrentSelectedWeapon() =>
        weapons.Length > 0 ? weapons[currentWeaponIndex] : null;
}