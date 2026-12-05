using System.Collections.Generic;
using Craft.Configs.Recipes;
using Inventory;

namespace Craft
{
    public sealed class CraftSystem
    {
        private readonly InventorySystem inventorySystem;
        private readonly IReadOnlyList<RecipeConfig> recipes;

        public CraftSystem(InventorySystem inventory, IReadOnlyList<RecipeConfig> recipes)
        {
            this.inventorySystem = inventory;
            this.recipes = recipes;
        }

        public bool CanCraft(RecipeConfig recipe)
        {
            if (recipe == null) return false;
            if (recipe.ResultItem == null) return false;

            foreach (var ingredient in recipe.Ingredients)
                if (inventorySystem.CountOf(ingredient.itemConfig) < ingredient.count)
                    return false;

            return true;
        }

        public bool TryCraft(RecipeConfig recipe)
        {
            if (!CanCraft(recipe)) return false;

            foreach (var ingredient in recipe.Ingredients)
                inventorySystem.TryRemove(ingredient.itemConfig, ingredient.count);
            
            return true;
        }

        public void GetCraftable(List<RecipeConfig> results)
        {
            results.Clear();
            
            foreach (var recipe in recipes)
                if (CanCraft(recipe))
                    results.Add(recipe);
        }
    }
}