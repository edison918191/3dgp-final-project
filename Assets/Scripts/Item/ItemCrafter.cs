using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemCrafter : MonoBehaviour
{
    public static ItemCrafter Instance { get; private set; }

    [Serializable]
    public class Ingredient
    {
        public ItemData item;
        [Min(1)] public int amount = 1;
    }

    [Serializable]
    public class Recipe
    {
        public string recipeName;

        public List<Ingredient> ingredients = new();

        public ItemData result;
        [Min(1)] public int resultAmount = 1;
    }

    [Header("Crafting Recipes")]
    [SerializeField] private List<Recipe> recipes = new();

    private bool isCrafting;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void TryCraftAll(PlayerInventory inventory)
    {
        if (inventory == null || isCrafting)
            return;

        isCrafting = true;

        bool craftedSomething;

        // Repeat until no more recipes can be crafted.
        do
        {
            craftedSomething = false;

            foreach (Recipe recipe in recipes)
            {
                if (CanCraft(inventory, recipe))
                {
                    Craft(inventory, recipe);
                    craftedSomething = true;
                }
            }

        } while (craftedSomething);

        isCrafting = false;
    }

    private bool CanCraft(PlayerInventory inventory, Recipe recipe)
    {
        if (recipe == null ||
            recipe.result == null ||
            recipe.ingredients.Count == 0)
            return false;

        foreach (Ingredient ingredient in recipe.ingredients)
        {
            if (ingredient.item == null || ingredient.amount <= 0)
                return false;

            if (!inventory.HasItem(
                ingredient.item,
                ingredient.amount))
            {
                return false;
            }
        }

        return true;
    }

    private void Craft(PlayerInventory inventory, Recipe recipe)
    {
        // Consume all required ingredients.
        foreach (Ingredient ingredient in recipe.ingredients)
        {
            inventory.ConsumeItem(
                ingredient.item,
                ingredient.amount
            );
        }

        // Add the crafted result without triggering
        // another crafting check immediately.
        inventory.AddItem(
            recipe.result,
            recipe.resultAmount
        );

        Debug.Log(
            $"Crafted {recipe.resultAmount}x {recipe.result.ItemName} " +
            $"using recipe: {recipe.recipeName}"
        );
    }
}