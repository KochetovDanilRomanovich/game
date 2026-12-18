using System;
using UnityEngine;

public class PlayerWeaponController : MonoBehaviour
{
    [SerializeField] private WeaponDefinition startingWeapon;

    public WeaponDefinition CurrentWeapon { get; private set; }
    public event Action<WeaponDefinition> WeaponChanged;

    void Awake()
    {
        if (startingWeapon != null) Equip(startingWeapon);
    }

    public void Equip(WeaponDefinition weapon)
    {
        if (weapon == null || CurrentWeapon == weapon) return;

        CurrentWeapon = weapon;
        WeaponChanged?.Invoke(weapon);
    }
}
