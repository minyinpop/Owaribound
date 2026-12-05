using System.Collections.Generic;
using Item.Configs;
using UnityEngine;

namespace Craft.Configs.Recipes
{
    [CreateAssetMenu(menuName = "Owaribound/Craft/Recipe Config", fileName = "New Recipe Config")]
    public sealed class RecipeConfig : ScriptableObject
    {
        [field: Header("成品")]
        [field: Tooltip("合成出來的物品")]
        [field: SerializeField] private ItemConfig resultItem;
                                public ItemConfig ResultItem => resultItem;

        [field: SerializeField]
        [field: Tooltip("合成出來的數量")]
        [field: Min(1)] private int resultCount = 1;
                        public int ResultCount => resultCount;

        // ================================

        [field: Header("材料")]
        [field: SerializeField] private List<RecipeIngredient> ingredients = new();
                                public IReadOnlyList<RecipeIngredient> Ingredients => ingredients;
    }
    
    [System.Serializable]
    public struct RecipeIngredient
    {
        public ItemConfig itemConfig;
        [Min(1)] public int count;
    }
}