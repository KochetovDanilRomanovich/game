using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    private WeaponDefinition weapon;
    private bool isCollected;

    public WeaponDefinition Weapon => weapon;

    public void Initialize(WeaponDefinition definition)
    {
        weapon = definition;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected || weapon == null) return;

        PlayerWeaponController weaponController = other.GetComponentInParent<PlayerWeaponController>();
        if (weaponController == null) return;

        isCollected = true;
        weaponController.Equip(weapon);
        Destroy(gameObject);
    }
}
