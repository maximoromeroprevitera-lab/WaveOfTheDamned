using UnityEngine;
[CreateAssetMenu(fileName = "SpearData", menuName = "Waves of the Damned/Spear Data")]
public class SpearDataSO : ScriptableObject
{
    [Header("Combat")]
    public int damage = 2;
    public float attackCooldown = 0.5f;
    public float staminaCost = 8f;

    [Header("Attack Range")]
    public Vector2 hitboxSize = new Vector2(1.2f, 0.8f);
    public Vector2 hitboxOffset = new Vector2(0.8f, 0f);
}