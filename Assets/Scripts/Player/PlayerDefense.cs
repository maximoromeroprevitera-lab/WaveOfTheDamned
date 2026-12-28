using UnityEngine;
public class PlayerDefense : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerDataSO playerData;
    [SerializeField] private PlayerStamina playerStamina;
    [SerializeField] private PlayerMovement playerMovement;
    public bool IsDefending { get; private set; }
    private void Update()
    {
        HandleDefense();
    }
    private void HandleDefense()
    {
        if (Input.GetKey(KeyCode.K) &&
            !playerStamina.IsBurnout)
        {
            IsDefending = true;

            bool hasStamina = playerStamina.TryUseStamina(  playerData.defenseCostPerSecond * Time.deltaTime
            );

            if (!hasStamina)
            {
                IsDefending = false;
            }
        }
        else
        {
            IsDefending = false;
        }
    }
}