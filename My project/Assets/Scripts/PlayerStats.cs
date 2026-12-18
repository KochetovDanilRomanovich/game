using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    private AutoShooter shooter;
    private PlayerController controller;
    private Health health;

    void Awake()
    {
        shooter = GetComponent<AutoShooter>();
        controller = GetComponent<PlayerController>();
        health = GetComponent<Health>();
    }

    public void UpgradeDamage() { /* +10% урона — можно пока не реализовывать */ }
    public void UpgradeFireRate() => shooter.IncreaseFireRate(0.3f);
    public void UpgradeMoveSpeed() => controller.IncreaseSpeed(0.5f);
    public void UpgradeMaxHealth() => health.IncreaseMaxHealth(20f);
}