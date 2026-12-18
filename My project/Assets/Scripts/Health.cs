using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    public UnityEvent OnDeath;
    private bool isDead;
    private HitFlash hitFlash;

    void Awake()
    {
        currentHealth = maxHealth;
        hitFlash = GetComponent<HitFlash>();
        if (hitFlash == null) hitFlash = gameObject.AddComponent<HitFlash>();
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        // Запускаем красную вспышку при любом уроне
        if (hitFlash != null) hitFlash.Flash();

        if (currentHealth <= 0f)
        {
            isDead = true;
            OnDeath?.Invoke();

            // Если это враг — даём очки и удаляем
            if (CompareTag("Enemy") || GetComponentInParent<Enemy>() != null)
            {
                if (ScoreManager.Instance != null)
                    ScoreManager.Instance.AddScore(10);
                else
                {
                    var sm = FindFirstObjectByType<ScoreManager>();
                    if (sm != null) sm.AddScore(10);
                }

                Destroy(gameObject);
            }
        }
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        isDead = false;
    }

    public void IncreaseMaxHealth(float amount)
    {
        maxHealth += amount;
        currentHealth += amount;
    }
}