using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private PlayerDataSO playerData;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private float horizontalInput;
    public int FacingDirection { get; private set; } = 1;
    public bool IsMovementLocked { get; private set; }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }
    public void SetMovementLocked(bool locked)
    {
        IsMovementLocked = locked;
    }
    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        HandleFacingDirection();
    }
    private void FixedUpdate()
    {
        if (IsMovementLocked)
        {
            return;
        }
        rb.linearVelocity = new Vector2( horizontalInput * playerData.moveSpeed, rb.linearVelocity.y
        );
    }
    private void HandleFacingDirection()
    {
        if (horizontalInput == 0)
        {
            return;
        }

        FacingDirection = horizontalInput > 0 ? 1 : -1;

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = FacingDirection < 0;
        }
    }
}