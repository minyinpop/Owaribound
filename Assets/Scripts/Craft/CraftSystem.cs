using System.Collections.Generic;
using Craft.Configs.Recipes;
using Craft.Configs.Stations;
using Inventory;

namespace Craft
{
    public sealed class CraftSystem
    {
        private readonly InventorySystem inventorySystem;
        private readonly IReadOnlyList<RecipeConfig> recipes;
        private readonly HashSet<StationConfig> nearbyStations;

        public CraftSystem(InventorySystem inventory, IReadOnlyList<RecipeConfig> recipes, HashSet<StationConfig> nearbyStations)
        {
            this.inventorySystem = inventory;
            this.recipes = recipes;
            this.nearbyStations = nearbyStations;
        }

        public bool CanCraft(RecipeConfig recipe)
        {
            if (!recipe) return false;
            if (!recipe.ResultItem) return false;
            if (recipe.RequiredStation && !nearbyStations.Contains(recipe.RequiredStation)) return false;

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