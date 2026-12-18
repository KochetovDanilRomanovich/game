using System.Collections.Generic;
using UnityEngine;

public class AutoShooter : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float range = 15f;

    private readonly List<Collider2D> targetColliders = new List<Collider2D>(16);
    private PlayerWeaponController weaponController;
    private ContactFilter2D targetFilter;
    private float fireRateBonus;
    private float timer;

    void Awake()
    {
        weaponController = GetComponent<PlayerWeaponController>();
        targetFilter = new ContactFilter2D { useTriggers = false };

        if (projectilePrefab == null || projectilePrefab.GetComponent<Projectile>() == null)
            Debug.LogError("AutoShooter: не назначен prefab с компонентом Projectile.", this);
    }

    void OnEnable()
    {
        if (weaponController != null) weaponController.WeaponChanged += OnWeaponChanged;
    }

    void OnDisable()
    {
        if (weaponController != null) weaponController.WeaponChanged -= OnWeaponChanged;
    }

    void OnWeaponChanged(WeaponDefinition weapon)
    {
        timer = 0f;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        WeaponDefinition weapon = weaponController != null ? weaponController.CurrentWeapon : null;
        if (weapon == null || projectilePrefab == null)
        {
            timer = 0.1f;
            return;
        }

        // Сбрасываем таймер даже без цели, иначе поиск выполняется каждый кадр.
        timer = 1f / Mathf.Max(0.1f, weapon.FireRate + fireRateBonus);

        Enemy target = FindNearestEnemy();
        if (target != null) Shoot(target.transform.position, weapon);
    }

    Enemy FindNearestEnemy()
    {
        Vector2 origin = transform.position;
        int count = Physics2D.OverlapCircle(origin, range, targetFilter, targetColliders);

        Enemy nearest = null;
        float nearestDistanceSqr = range * range;

        for (int i = 0; i < count; i++)
        {
            Collider2D candidate = targetColliders[i];
            if (candidate == null) continue;

            Enemy enemy = candidate.GetComponentInParent<Enemy>();
            if (enemy == null) continue;

            Vector2 toEnemy = (Vector2)enemy.transform.position - origin;
            float distanceSqr = toEnemy.sqrMagnitude;
            if (distanceSqr >= nearestDistanceSqr) continue;

            nearestDistanceSqr = distanceSqr;
            nearest = enemy;
        }

        return nearest;
    }

    void Shoot(Vector3 targetPos, WeaponDefinition weapon)
    {
        Vector2 baseDirection = ((Vector2)targetPos - (Vector2)transform.position).normalized;
        int projectileCount = Mathf.Max(1, weapon.ProjectilesPerShot);
        float spreadStep = projectileCount > 1 ? weapon.SpreadAngle / (projectileCount - 1) : 0f;
        float startAngle = -weapon.SpreadAngle * 0.5f;

        for (int i = 0; i < projectileCount; i++)
        {
            float angle = projectileCount > 1 ? startAngle + spreadStep * i : 0f;
            Vector2 direction = Quaternion.Euler(0f, 0f, angle) * baseDirection;
            SpawnProjectile(direction, weapon);
        }
    }

    void SpawnProjectile(Vector2 direction, WeaponDefinition weapon)
    {
        GameObject projectileObject = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        Projectile projectile = projectileObject.GetComponent<Projectile>();
        if (projectile == null)
        {
            Debug.LogError("AutoShooter: у prefab снаряда нет компонента Projectile.", projectilePrefab);
            Destroy(projectileObject);
            return;
        }

        projectile.Init(direction, weapon.ProjectileSpeed, weapon.Damage, weapon.ProjectileLifetime, weapon.ProjectileSprite);
    }

    public void IncreaseFireRate(float amount) => fireRateBonus += amount;
}
