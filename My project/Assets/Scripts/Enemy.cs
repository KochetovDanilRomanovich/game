using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float contactDamage = 10f;
    [SerializeField] private float contactCooldown = 1f;
    [SerializeField] private float stopDistance = 0.75f;

    private Transform player;
    private float contactTimer;
    private Rigidbody2D rb;
    private CircleCollider2D col;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.mass = 1000f; // тяжелый, чтобы игрок не мог его растолкать
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        col = GetComponentInChildren<CircleCollider2D>();
        if (col != null)
        {
            col.isTrigger = false; // твёрдый коллайдер
            if (col.radius < 0.1f) col.radius = 0.35f;
        }
    }

    void Start()
    {
        FindPlayer();
    }

    void FindPlayer()
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null)
        {
            var pc = FindFirstObjectByType<PlayerController>();
            if (pc != null) playerObj = pc.gameObject;
        }
        if (playerObj != null) player = playerObj.transform;
    }

    void Update()
    {
        if (player == null)
        {
            FindPlayer();
            if (player == null) return;
        }

        float dist = Vector2.Distance(transform.position, player.position);
        contactTimer -= Time.deltaTime;

        if (dist <= stopDistance + 0.15f && contactTimer <= 0f)
        {
            var health = player.GetComponent<Health>();
            if (health != null) health.TakeDamage(contactDamage);
            contactTimer = contactCooldown;
        }
    }

    void FixedUpdate()
    {
        if (player == null || rb == null) return;

        Vector2 toPlayer = (Vector2)player.position - rb.position;
        float dist = toPlayer.magnitude;

        if (dist <= stopDistance)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 dir = toPlayer.normalized;

        // Если впереди игрок или другой враг — останавливаемся, чтобы не заходить внутрь
        if (IsBlockedAhead(dir))
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = dir * moveSpeed;
    }

    bool IsBlockedAhead(Vector2 dir)
    {
        var hits = Physics2D.CircleCastAll(rb.position, 0.2f, dir, 0.2f);
        foreach (var hit in hits)
        {
            if (hit.collider == null || hit.collider.isTrigger) continue;
            if (hit.collider.gameObject == gameObject) continue;
            if (hit.collider.GetComponentInParent<Enemy>() != null) return true;
            if (hit.collider.GetComponentInParent<PlayerController>() != null) return true;
        }
        return false;
    }
}