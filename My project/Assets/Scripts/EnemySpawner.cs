using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float spawnRadius = 8f;
    [SerializeField] private float difficultyGrowth = 0.01f;
    private float timer;
    private float elapsed;
    private Transform player;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
            Debug.LogError("Enemy Prefabs не назначены в EnemySpawner!");
    }

    void Update()
    {
        if (player == null || enemyPrefabs == null || enemyPrefabs.Length == 0) return;

        elapsed += Time.deltaTime;
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Spawn();
            timer = Mathf.Max(0.2f, spawnInterval - elapsed * difficultyGrowth);
        }
    }

    void Spawn()
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);
        Vector2 pos = (Vector2)player.position + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * spawnRadius;
        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Instantiate(prefab, pos, Quaternion.identity);
    }
}