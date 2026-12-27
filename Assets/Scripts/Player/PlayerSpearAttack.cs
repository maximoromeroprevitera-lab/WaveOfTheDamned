using UnityEngine;
public class PlayerSpearAttack : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpearDataSO spearData;
    [SerializeField] private PlayerStamina playerStamina;
    [SerializeField] private PlayerMovement playerMovement;
    [Header("Detection")]
    [SerializeField] private LayerMask enemyLayer;
    private float attackTimer;
    private void Update()
    {
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            Attack();
        }
    }
    private void Attack()
    {
        if (attackTimer > 0f || playerStamina.IsBurnout)
        {
            return;
        }

        if (!playerStamina.TryUseStamina(spearData.staminaCost))
        {
            return;
        }

        attackTimer = spearData.attackCooldown;

        Vector2 direction = Vector2.right * playerMovement.FacingDirection;

        Vector2 offset = spearData.hitboxOffset;

        Vector2 attackPosition = (Vector2)transform.position + new Vector2(offset.x * direction.x, offset.y);

        Collider2D[] hits = Physics2D.OverlapBoxAll( attackPosition, spearData.hitboxSize,
            0f,
            enemyLayer
        );

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent<IDamageable>(out var target))
            {
                target.TakeDamage(spearData.damage);
            }
        }
    }
    private void OnDrawGizmosSelected()
    {
        if (spearData == null)
        {
            return;
        }

        int direction = Application.isPlaying &&   GetComponent<PlayerMovement>() != null  ? GetComponent<PlayerMovement>().FacingDirection : 1;

        Vector2 offset = spearData.hitboxOffset;

        Vector2 attackPosition = (Vector2)transform.position +
            new Vector2(offset.x * direction, offset.y);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(
            attackPosition,
            spearData.hitboxSize
        );
    }
}