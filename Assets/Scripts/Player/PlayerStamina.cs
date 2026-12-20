
using System;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [Header("Stamina Settings")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float sprintCostPerSecond = 20f;
    [SerializeField] private float dodgeCost = 25f;
    [SerializeField] private float regenRate = 15f;
    [SerializeField] private float regenDelay = 1f;

    [Header("Exhaustion Settings")]
    [SerializeField] private float recoveryThreshold = 30f;

    [Header("Runtime Status")]
    [SerializeField] private float currentStamina;
    [SerializeField] private bool isExhausted;

    private float lastConsumeTime;

    public float MaxStamina => maxStamina;
    public float CurrentStamina => currentStamina;
    public float SprintCostPerSecond => sprintCostPerSecond;
    public float DodgeCost => dodgeCost;
    public bool IsExhausted => isExhausted;

    public event Action<float, float> OnStaminaChanged;

    private void Awake()
    {
        maxStamina = Mathf.Max(1f, maxStamina);

        recoveryThreshold = Mathf.Clamp(
            recoveryThreshold, 0.01f, maxStamina
        );

        currentStamina = maxStamina;
        isExhausted = false;
        lastConsumeTime = -regenDelay;
    }

    private void Update()
    {
        if (currentStamina >= maxStamina)
            return;

        if (Time.time < lastConsumeTime + regenDelay)
            return;

        currentStamina = Mathf.Min(
            currentStamina + regenRate * Time.deltaTime,
            maxStamina
        );

        // 體力恢復到指定門檻，解除 Exhausted
        if (isExhausted &&
            currentStamina >= recoveryThreshold)
        {
            isExhausted = false;
            Debug.Log("Stamina recovered! Sprint available.");
        }

        OnStaminaChanged?.Invoke(currentStamina, maxStamina);
    }

    public bool TryConsume(float amount)
    {
        if (amount <= 0f)
            return true;

        if (currentStamina < amount)
            return false;

        currentStamina = Mathf.Max(
            currentStamina - amount,
            0f
        );

        lastConsumeTime = Time.time;

        // 體力耗盡時進入 Exhausted
        if (currentStamina <= 0f && !isExhausted)
        {
            isExhausted = true;
            Debug.Log("Stamina exhausted! Sprint disabled.");
        }

        OnStaminaChanged?.Invoke(currentStamina, maxStamina);

        return true;
    }

    public bool CanAfford(float amount)
    {
        return currentStamina >= amount;
    }

    public bool CanSprint()
    {
        return !isExhausted && currentStamina > 0f;
    }

    public bool TryConsumeSprint(float amount)
    {
        if (!CanSprint())
            return false;

        if (amount <= 0f)
            return true;

        currentStamina = Mathf.Max(
            currentStamina - amount,
            0f
        );

        lastConsumeTime = Time.time;

        if (currentStamina <= 0f)
        {
            isExhausted = true;
            Debug.Log("Stamina exhausted! Sprint disabled.");
        }

        OnStaminaChanged?.Invoke(currentStamina, maxStamina);

        return !isExhausted;
    }

    public void IncreaseMaxStamina(float amount)
    {
        if (amount <= 0f)
            return;

        maxStamina += amount;

        // 升級時，同時增加目前 Stamina
        currentStamina = Mathf.Min(
            currentStamina + amount,
            maxStamina
        );

        Debug.Log(
            $"Max Stamina increased by {amount}. " +
            $"Stamina: {currentStamina}/{maxStamina}"
        );

        OnStaminaChanged?.Invoke(currentStamina, maxStamina);
    }

    public void IncreaseRegenRate(float amount)
    {
        if (amount <= 0f)
            return;

        regenRate += amount;

        Debug.Log(
            $"Stamina regeneration increased by {amount}. " +
            $"Current regeneration rate: {regenRate}/sec"
        );
    }
}
