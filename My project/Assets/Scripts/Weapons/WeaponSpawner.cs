using UnityEngine;

public class WeaponSpawner : MonoBehaviour
{
    [SerializeField] private WeaponDefinition[] weapons;
    [SerializeField] private Transform player;
    [SerializeField] private float minSpawnDelay = 15f;
    [SerializeField] private float maxSpawnDelay = 30f;
    [SerializeField] private float minSpawnRadius = 3f;
    [SerializeField] private float maxSpawnRadius = 5.5f;
    [SerializeField] private float spawnClearRadius = 1f;
    [SerializeField] private float pickupRadius = 0.55f;
    [SerializeField] private int maxSpawnAttempts = 30;
    [SerializeField] private int pickupSortingOrder = 5;

    private WeaponPickup currentPickup;
    private float spawnTimer;

    void Start()
    {
        if (player == null)
        {
            PlayerWeaponController playerController = FindFirstObjectByType<PlayerWeaponController>();
            if (playerController != null) player = playerController.transform;
        }

        if (player == null || weapons == null || weapons.Length == 0)
        {
            Debug.LogError("WeaponSpawner: не назначены оружие или игрок.", this);
            enabled = false;
            return;
        }

        spawnTimer = Random.Range(minSpawnDelay, maxSpawnDelay);
    }

    void Update()
    {
        if (currentPickup != null) return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer > 0f) return;

        spawnTimer = Random.Range(minSpawnDelay, maxSpawnDelay);
        TrySpawnWeapon();
    }

    void TrySpawnWeapon()
    {
        WeaponDefinition definition = weapons[Random.Range(0, weapons.Length)];
        if (definition == null) return;
        if (!TryFindSpawnPosition(out Vector2 position)) return;

        GameObject pickupObject = new GameObject("Weapon Pickup - " + definition.DisplayName);
        pickupObject.transform.position = position;

        CircleCollider2D pickupCollider = pickupObject.AddComponent<CircleCollider2D>();
        pickupCollider.isTrigger = true;
        pickupCollider.radius = pickupRadius;

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(pickupObject.transform, false);
        visual.transform.localScale = Vector3.one * definition.PickupScale;
        SpriteRenderer spriteRenderer = visual.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = definition.PickupSprite;
        spriteRenderer.sortingOrder = pickupSortingOrder;

        currentPickup = pickupObject.AddComponent<WeaponPickup>();
        currentPickup.Initialize(definition);
    }

    bool TryFindSpawnPosition(out Vector2 position)
    {
        Vector2 center = player.position;
        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = Random.Range(minSpawnRadius, maxSpawnRadius);
            Vector2 candidate = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            if (Physics2D.OverlapCircle(candidate, spawnClearRadius) != null) continue;

            position = candidate;
            return true;
        }

        position = default;
        return false;
    }
}
