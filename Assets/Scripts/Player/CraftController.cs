using System;
using System.Collections.Generic;
using Craft;
using Craft.Config;
using UnityEngine;

namespace Player
{
    [DefaultExecutionOrder(20)]
    [RequireComponent(typeof(InventoryController))]
    public sealed class CraftController : MonoBehaviour
    {
        [field: Header("配方設定")]
        [field: SerializeField] private List<RecipeConfig> recipes;
        
        // ================================

        private InventoryController inventoryController;
        private CraftSystem craftSystem;
        
        // ================================

        private readonly List<RecipeConfig> craftable = new();
        public IReadOnlyList<RecipeConfig> Craftable => craftable;

        public event Action OnCraftableChanged;
        
        // ================================

        private bool isDirty = true;

        private void Awake()
        {
            inventoryController = GetComponent<InventoryController>();
        }

        private void Start()
        {
            craftSystem = new CraftSystem(inventoryController.InventorySystem, recipes);
        }

        private void OnEnable()
        {
            inventoryController.InventorySystem.OnSlotChanged += MakeDirty;
        }

        private void LateUpdate()
        {
            if (!isDirty) return;
            isDirty = false;
            
            Debug.Log($"可合成：{craftable.Count}");
            
            craftSystem.GetCraftable(craftable);
            OnCraftableChanged?.Invoke();
        }

        private void OnDisable()
        {
            inventoryController.InventorySystem.OnSlotChanged -= MakeDirty;
        }

        private void MakeDirty(int _)
        {
            isDirty = true;
        }

        public void Craft(RecipeConfig recipe)
        {
            if (!craftSystem.TryCraft(recipe)) return;
            inventoryController.GiveToHeld(recipe.ResultItem, recipe.ResultCount);
        }
    }
}