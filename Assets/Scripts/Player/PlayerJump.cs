using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerJump : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerDataSO playerData;
    [SerializeField] private PlayerStamina playerStamina;
    [SerializeField] private Transform groundCheck;
    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius = 0.2f;
    private Rigidbody2D rb;
    private bool isGrounded;
    public bool IsGrounded => isGrounded;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        CheckGround();

        if (Input.GetButtonDown("Jump"))
        {
            Jump();
        }
    }
    private void Jump()
    {
        if (!isGrounded || playerStamina.IsBurnout)
        {
            return;
        }

        if (!playerStamina.TryUseStamina(playerData.jumpCost))
        {
            return;
        }

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            playerData.jumpForce
        );

        isGrounded = false;
    }
    private void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }
}