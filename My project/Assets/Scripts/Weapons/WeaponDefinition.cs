using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Arena/Weapon Definition")]
public class WeaponDefinition : ScriptableObject
{
    [SerializeField] private string displayName = "Weapon";
    [SerializeField] private Sprite pickupSprite;
    [SerializeField] private Sprite projectileSprite;
    [SerializeField] private float fireRate = 2f;
    [SerializeField] private float damage = 15f;
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private float projectileLifetime = 3f;
    [SerializeField] private int projectilesPerShot = 1;
    [SerializeField] private float spreadAngle;
    [SerializeField] private float pickupScale = 0.4f;

    public string DisplayName => displayName;
    public Sprite PickupSprite => pickupSprite;
    public Sprite ProjectileSprite => projectileSprite;
    public float FireRate => fireRate;
    public float Damage => damage;
    public float ProjectileSpeed => projectileSpeed;
    public float ProjectileLifetime => projectileLifetime;
    public int ProjectilesPerShot => projectilesPerShot;
    public float SpreadAngle => spreadAngle;
    public float PickupScale => pickupScale;

    private void OnValidate()
    {
        fireRate = Mathf.Max(0.1f, fireRate);
        damage = Mathf.Max(0f, damage);
        projectileSpeed = Mathf.Max(0.1f, projectileSpeed);
        projectileLifetime = Mathf.Max(0.1f, projectileLifetime);
        projectilesPerShot = Mathf.Max(1, projectilesPerShot);
        spreadAngle = Mathf.Clamp(spreadAngle, 0f, 180f);
        pickupScale = Mathf.Max(0.05f, pickupScale);
    }
}
