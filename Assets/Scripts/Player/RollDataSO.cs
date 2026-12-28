using UnityEngine;
[CreateAssetMenu(fileName = "RollData", menuName = "Waves of the Damned/Roll Data")]
public class RollDataSO : ScriptableObject
{
    [Header("Movement")]
    public float rollSpeed = 10f;
    public float rollDuration = 0.4f;
    public float rollCooldown = 0.8f;
}