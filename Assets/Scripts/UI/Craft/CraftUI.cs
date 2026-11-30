using Inventory.Data;
using Player;
using UI.Inventory;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI.Craft
{
    public sealed class CraftUI : MonoBehaviour
    {
        [field: Header("玩家組件")]
        [field: SerializeField] private InventoryController inventoryController;
        [field: SerializeField] private CraftController craftController;
        
        // ================================
        
        [field: Header("格子組件")]
        [field: SerializeField] private GameObject root;
        [field: SerializeField] private ItemSlotUI[] recipeSlotUIs;

        private bool started;

        private void Start()
        {
            for (var i = 0; i < recipeSlotUIs.Length; i++)
            {
                recipeSlotUIs[i].Index = i;
                recipeSlotUIs[i].SetNumber(-1);
            }

            started = true;
            OnEnable();
        }

        private void OnEnable()
        {
            if (!started) return;

            craftController.OnCraftableChanged += RefreshRecipes;
            inventoryController.OnOpenChanged += RefreshOpen;
            foreach (var slot in recipeSlotUIs)
                slot.OnClicked += HandleRecipeClicked;
            
            RefreshOpen(inventoryController.IsOpen);
            RefreshRecipes();
        }

        private void OnDisable()
        {
            if (!started) return;
            
            craftController.OnCraftableChanged -= RefreshRecipes;
            inventoryController.OnOpenChanged -= RefreshOpen;
            foreach (var slot in recipeSlotUIs)
                slot.OnClicked -= HandleRecipeClicked;
        }

        private void RefreshOpen(bool open)
        {
            root.SetActive(open);
        }

        private void RefreshRecipes()
        {
            var craftable = craftController.Craftable;
            for (var i = 0; i < recipeSlotUIs.Length; i++)
            {
                var show = i < craftable.Count;
                recipeSlotUIs[i].gameObject.SetActive(show);
                if (!show) continue;
                
                recipeSlotUIs[i].Refresh(new ItemSlotData
                {
                    item = craftable[i].ResultItem,
                    count = craftable[i].ResultCount
                });
            }
        }

        private void HandleRecipeClicked(int index, PointerEventData.InputButton button)
        {
            if (button != PointerEventData.InputButton.Left) return;
            if (!inventoryController.IsOpen) return;
            if (index >= craftController.Craftable.Count) return;

            var recipe = craftController.Craftable[index];
            if (!inventoryController.CanReceiveToHeld(recipe.ResultItem, recipe.ResultCount)) return;
            
            craftController.Craft(recipe);
        }
    }
}