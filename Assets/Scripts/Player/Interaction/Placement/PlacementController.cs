using UnityEngine;
using World;

namespace Player.Interaction.Placement
{
    [RequireComponent(typeof(PlayerController))]
    [RequireComponent(typeof(InventoryController))]
    [RequireComponent(typeof(CursorController))]
    public sealed class PlacementController : MonoBehaviour
    {
        [field: Header("世界組件")]
        [field: SerializeField] private WorldSystem worldSystem;
        
        // ================================
        
        [field: Header("放置參數")]
        [field: Tooltip("放置方塊後，需要在幾秒後才能再次放置")]
        [field: SerializeField] private float placeCooldown = .12f;
        
        // ================================
        
        private PlayerController playerController;
        private InventoryController inventoryController;
        private CursorController cursorController;

        private float nextPlaceTime;
        
        private void Awake()
        {
            playerController = GetComponent<PlayerController>();
            inventoryController = GetComponent<InventoryController>();
            cursorController = GetComponent<CursorController>();
        }

        private void Update()
        {
            if (inventoryController.IsHolding) return;
            if (cursorController.IsOverUI) return;
            if (!inventoryController.IsHoldingPlaceable) return;
            if (!cursorController.InReach) return;
            if (Time.time < nextPlaceTime) return;

            var cell = cursorController.Cell;
            var item = inventoryController.SelectedSlot.item;
            var placed = false;

            if (item.PlaceObject)
            {
                if (playerController.Input.IsPrimaryHeld)
                    placed = worldSystem.WorldObjectSystem.TryPlace(cell, item.PlaceObject);
            }
            else
            {
                if (playerController.Input.IsPrimaryHeld)
                    placed = worldSystem.TryPlaceBlock(cell, item.PlaceBlock);
                else if (playerController.Input.IsSecondaryHeld)
                    placed = worldSystem.TryPlaceWall(cell, item.PlaceBlock);
            }

            if (!placed) return;

            inventoryController.InventorySystem.TryRemoveAt(inventoryController.SelectedIndex, 1);
            nextPlaceTime = Time.time + placeCooldown;
        }
    }
}