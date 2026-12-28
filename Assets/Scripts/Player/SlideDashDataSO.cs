using UnityEngine;
[CreateAssetMenu(fileName = "SlideDashData", menuName = "Waves of the Damned/Slide Dash Data")]
public class SlideDashDataSO : ScriptableObject
{
    [Header("Movement")]
    public float dashSpeed = 14f;
    public float dashDuration = 0.35f;
    public float dashCooldown = 1f;
}