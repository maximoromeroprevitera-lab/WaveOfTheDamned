using UnityEngine;
using System.Collections;
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerRoll : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RollDataSO rollData;
    [SerializeField] private PlayerDataSO playerData;
    [SerializeField] private PlayerStamina playerStamina;
    [SerializeField] private PlayerMovement playerMovement;
    private Rigidbody2D rb;
    private float cooldownTimer;
    private bool isRolling;
    public bool IsRolling => isRolling;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            TryRoll();
        }
    }
    private void TryRoll()
    {
        if (isRolling || cooldownTimer > 0f || playerStamina.IsBurnout)
        {
            return;
        }

        if (!playerStamina.TryUseStamina(playerData.rollCost))
        {
            return;
        }

        StartCoroutine(Roll());
    }
    private IEnumerator Roll()
    {
        isRolling = true;
        cooldownTimer = rollData.rollCooldown;

        playerMovement.SetMovementLocked(true);

        float direction = playerMovement.FacingDirection;

        rb.linearVelocity = new Vector2( direction * rollData.rollSpeed, rb.linearVelocity.y
        );

        yield return new WaitForSeconds(rollData.rollDuration);

        rb.linearVelocity = new Vector2( 0f, rb.linearVelocity.y
        );

        playerMovement.SetMovementLocked(false);

        isRolling = false;
    }
}