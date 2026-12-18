using System.Collections.Generic;
using LucasoftArts.InfiniteCharacterForge;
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
    private Health playerHealth;
    private PixelCharacterAnimator characterAnimator;
    private readonly List<RaycastHit2D> blockHits = new List<RaycastHit2D>(8);
    private ContactFilter2D blockFilter;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        characterAnimator = GetComponent<PixelCharacterAnimator>();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.mass = 1000f; // тяжелый, чтобы игрок не мог его растолкать
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        blockFilter = new ContactFilter2D { useTriggers = false };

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
        if (characterAnimator != null) characterAnimator.Play(ForgeAnimation.Run, true);
    }

    void FindPlayer()
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null)
        {
            var pc = FindFirstObjectByType<PlayerController>();
            if (pc != null) playerObj = pc.gameObject;
        }
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerHealth = playerObj.GetComponent<Health>();
        }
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
            if (playerHealth != null) playerHealth.TakeDamage(contactDamage);
            contactTimer = contactCooldown;
        }
    }

    void FixedUpdate()
    {
        if (player == null || rb == null) return;

        Vector2 toPlayer = (Vector2)player.position - rb.position;
        float distanceSqr = toPlayer.sqrMagnitude;

        if (distanceSqr <= stopDistance * stopDistance)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 dir = toPlayer / Mathf.Sqrt(distanceSqr);

        // Если впереди игрок или другой враг — останавливаемся, чтобы не заходить внутрь
        if (IsBlockedAhead(dir))
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (characterAnimator != null && Mathf.Abs(dir.x) > 0.01f)
            characterAnimator.SetFacing(dir.x < 0f ? Facing.Left : Facing.Right);

        rb.linearVelocity = dir * moveSpeed;
    }

    bool IsBlockedAhead(Vector2 dir)
    {
        int hitCount = Physics2D.CircleCast(rb.position, 0.2f, dir, blockFilter, blockHits, 0.2f);
        for (int i = 0; i < hitCount; i++)
        {
            Collider2D hitCollider = blockHits[i].collider;
            if (hitCollider == null || hitCollider.isTrigger) continue;
            if (hitCollider.gameObject == gameObject) continue;
            if (hitCollider.GetComponentInParent<Enemy>() != null) return true;
            if (hitCollider.GetComponentInParent<PlayerController>() != null) return true;
        }
        return false;
    }
}
