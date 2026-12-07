using UnityEngine;
using World;
using World.Configs.Objects;

namespace Player.Interaction.Placement
{
    [RequireComponent(typeof(InventoryController))]
    [RequireComponent(typeof(CursorController))]
    public sealed class PlacementPreview : MonoBehaviour
    {
        [field: Header("世界組件")]
        [field: SerializeField] private WorldSystem worldSystem;
        
        // ================================
        
        [field: Header("預覽設定")]
        [field: Tooltip("用於顯示放置物件的預覽")]
        [field: SerializeField] private SpriteRenderer previewRenderer;
        
        [field: Tooltip("可以放置時的顏色")]
        [field: SerializeField] private Color validColor = new(1, 1, 1, .6f);
        
        [field: Tooltip("不能放置時的顏色")]
        [field: SerializeField] private Color invalidColor = new(1, .3f, .3f, .6f);
        
        // ================================
        
        private InventoryController inventoryController;
        private CursorController cursorController;
        
        // ================================

        private void Awake()
        {
            inventoryController = GetComponent<InventoryController>();
            cursorController = GetComponent<CursorController>();
        }

        private void LateUpdate()
        {
            if (!TryGetHeldObject(out var config))
            {
                previewRenderer.enabled = false;
                return;
            }

            var cell = cursorController.Cell;
            var canPlace = cursorController.InReach && worldSystem.WorldObjectSystem.CanPlace(cell, config);

            previewRenderer.enabled = true;
            previewRenderer.sprite = config.Sprite;
            previewRenderer.transform.position = new Vector3(cell.x, cell.y, 0);
            previewRenderer.color = canPlace ? validColor : invalidColor;
        }

		// ================================

        /// <summary>
        /// 用於檢查玩家手上是否拿著可以被放置的物件
        /// </summary>
        /// <param name="config"> 回傳手上的物件資料 </param>
        /// <returns> 回傳是否可以顯示預覽 </returns>
        private bool TryGetHeldObject(out WorldObjectConfig config)
        {
            config = null;

            if (inventoryController.IsHolding) return false;
            if (cursorController.IsOverUI) return false;
            if (!inventoryController.IsHoldingPlaceable) return false;

            config = inventoryController.SelectedSlot.item.PlaceObject;
            return config;
        }
    }
}