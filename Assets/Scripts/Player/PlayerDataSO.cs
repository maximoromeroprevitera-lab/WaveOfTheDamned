using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Waves of the Damned/Player Data")]
public class PlayerDataSO : ScriptableObject
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Health")]
    public int maxHealth = 6;

    [Header("Combat")]
    public int attackDamage = 1;
    public float attackCooldown = 0.5f;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float staminaRecovery = 15f;
    public float burnoutRecoveryThreshold = 30f;

    [Header("Stamina Costs")]
    public float jumpCost = 10f;
    public float normalAttackCost = 8f;
    public float specialAttackCost = 20f;
    public float dashCost = 18f;
    public float rollCost = 15f;
    public float defenseCostPerSecond = 12f;
    public float defenseMoveSpeedMultiplier = 0.4f;
}