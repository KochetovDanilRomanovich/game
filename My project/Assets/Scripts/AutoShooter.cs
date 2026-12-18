using UnityEngine;

public class AutoShooter : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float fireRate = 2f;
    [SerializeField] private float range = 15f;
    [SerializeField] private float projectileDamage = 15f;
    private float timer;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            var target = FindNearestEnemy();
            if (target != null)
            {
                Shoot(target.transform.position);
                timer = 1f / Mathf.Max(0.1f, fireRate);
            }
        }
    }

    Transform FindNearestEnemy()
    {
        Transform nearest = null;
        float minDist = range;
        var enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (var enemy in enemies)
        {
            if (enemy == null) continue;
            float d = Vector2.Distance(transform.position, enemy.transform.position);
            if (d < minDist)
            {
                minDist = d;
                nearest = enemy.transform;
            }
        }
        return nearest;
    }

    void Shoot(Vector3 targetPos)
    {
        Vector2 dir = ((Vector2)targetPos - (Vector2)transform.position).normalized;

        if (projectilePrefab != null)
        {
            var proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            var p = proj.GetComponent<Projectile>();
            if (p == null) p = proj.AddComponent<Projectile>();
            p.damage = projectileDamage;
            p.Init(dir);
        }
        else
        {
            CreateAutoBullet(dir);
        }
    }

    void CreateAutoBullet(Vector2 dir)
    {
        GameObject bullet = new GameObject("AutoBullet");
        bullet.transform.position = transform.position;

        var sr = bullet.AddComponent<SpriteRenderer>();
        sr.sprite = MakeCircleSprite(Color.yellow);
        sr.sortingOrder = 10;
        bullet.transform.localScale = new Vector3(0.3f, 0.3f, 1f);

        var p = bullet.AddComponent<Projectile>();
        p.damage = projectileDamage;
        p.Init(dir);
    }

    Sprite MakeCircleSprite(Color color)
    {
        int size = 16;
        Texture2D tex = new Texture2D(size, size);
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                float dx = x - size / 2f;
                float dy = y - size / 2f;
                tex.SetPixel(x, y, (dx * dx + dy * dy) <= (size / 2f) * (size / 2f) ? color : Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    public void IncreaseFireRate(float amount) => fireRate += amount;
}