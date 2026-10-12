
using System;
using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    [Header("Level Settings")]
    [SerializeField] private int startingLevel = 1;
    [SerializeField] private int baseRequiredXP = 100;
    [SerializeField] private float xpMultiplier = 1.5f;

    [Header("Runtime Status")]
    [SerializeField] private int currentLevel;
    [SerializeField] private int currentXP;
    [SerializeField] private int requiredXP;

    public int CurrentLevel => currentLevel;
    public int CurrentXP => currentXP;
    public int RequiredXP => requiredXP;

    public event Action<int, int> OnXPChanged;
    public event Action<int> OnLevelUp;

    private void Awake()
    {
        startingLevel = Mathf.Max(1, startingLevel);
        baseRequiredXP = Mathf.Max(1, baseRequiredXP);
        xpMultiplier = Mathf.Max(1f, xpMultiplier);

        currentLevel = startingLevel;
        currentXP = 0;

        requiredXP = CalculateRequiredXP(currentLevel);
    }

    public void AddXP(int amount)
    {
        if (amount <= 0)
            return;

        currentXP += amount;

        Debug.Log(
            $"Gained {amount} XP. " +
            $"XP: {currentXP}/{requiredXP}"
        );

        while (currentXP >= requiredXP)
        {
            currentXP -= requiredXP;
            LevelUp();
        }

        OnXPChanged?.Invoke(currentXP, requiredXP);
    }

    private void LevelUp()
    {
        currentLevel++;

        requiredXP = CalculateRequiredXP(currentLevel);

        Debug.Log(
            $"LEVEL UP! Current Level: {currentLevel}"
        );

        OnLevelUp?.Invoke(currentLevel);
    }

    private int CalculateRequiredXP(int level)
    {
        float xp = baseRequiredXP *
                   Mathf.Pow(xpMultiplier, level - 1);

        return Mathf.Max(1, Mathf.RoundToInt(xp));
    }
}
