using UnityEngine;
using System;
public class PlayerStamina : MonoBehaviour
{
    [SerializeField] private PlayerDataSO playerData;
    public float CurrentStamina { get; private set; }
    public bool IsBurnout { get; private set; }
    public event Action<float, float> OnStaminaChanged;
    public event Action<bool> OnBurnoutChanged;
    private float recoveryTimer;
    private void Awake()
    {
        CurrentStamina = playerData.maxStamina;
        IsBurnout = false;
    }
    private void Update()
    {
        RecoverStamina();
    }
    public bool TryUseStamina(float amount)
    {
        if (IsBurnout || CurrentStamina < amount)
        {
            return false;
        }

        CurrentStamina -= amount; recoveryTimer = 1.5f;

        if (CurrentStamina <= 0f)
        {
            CurrentStamina = 0f;
            SetBurnout(true);
        }

        OnStaminaChanged?.Invoke(CurrentStamina, playerData.maxStamina);

        return true;
    }
    private void RecoverStamina()
    {
        if (CurrentStamina >= playerData.maxStamina)
        {
            return;
        }

        if (recoveryTimer > 0f)
        {
            recoveryTimer -= Time.deltaTime;
            return;
        }

        CurrentStamina += playerData.staminaRecovery * Time.deltaTime; CurrentStamina = Mathf.Min(CurrentStamina, playerData.maxStamina);

        if (IsBurnout && CurrentStamina >= playerData.burnoutRecoveryThreshold)
        {
            SetBurnout(false);
        }

        OnStaminaChanged?.Invoke(CurrentStamina, playerData.maxStamina);
    }

    private void SetBurnout(bool value)
    {
        if (IsBurnout == value)
        {
            return;
        }

        IsBurnout = value;
        OnBurnoutChanged?.Invoke(IsBurnout);
    }
}