using UnityEngine;
using System.Collections;
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerSlideDash : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SlideDashDataSO dashData;
    [SerializeField] private PlayerDataSO playerData;
    [SerializeField] private PlayerStamina playerStamina;
    [SerializeField] private PlayerMovement playerMovement;
    private Rigidbody2D rb;
    private float cooldownTimer;
    private bool isDashing;
    public bool IsDashing => isDashing;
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

        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            TryDash();
        }
    }
    private void TryDash()
    {
        if (isDashing || cooldownTimer > 0f ||  playerStamina.IsBurnout)
        {
            return;
        }

        if (!playerStamina.TryUseStamina(playerData.dashCost))
        {
            return;
        }

        StartCoroutine(Dash());
    }
    private IEnumerator Dash()
    {
        isDashing = true; cooldownTimer = dashData.dashCooldown;

        playerMovement.SetMovementLocked(true);

        float direction = playerMovement.FacingDirection;

        rb.linearVelocity = new Vector2(  direction * dashData.dashSpeed,  0f
        );

        yield return new WaitForSeconds(dashData.dashDuration);

        rb.linearVelocity = Vector2.zero;

        playerMovement.SetMovementLocked(false);

        isDashing = false;
    }
}