using UnityEngine;
using World;
using World.Data;

namespace Player.Interaction
{
    [RequireComponent(typeof(PlayerController))]
    [RequireComponent(typeof(InventoryController))]
    [RequireComponent(typeof(CursorController))]
    public sealed class MiningController : MonoBehaviour
    {
        [field: Header("世界組件")]
        [field: SerializeField] private WorldSystem worldSystem;
        
        // ================================
        
        [field: Header("挖掘參數")]
        [field: Tooltip("玩家在破壞方塊時的力度，數值越高破壞的越快")]
        [field: SerializeField] private float miningPower = 1;
        
        // ================================
        
        private PlayerController playerController;
        private InventoryController inventoryController;
        private CursorController cursorController;

        private bool waitPrimaryRelease;
        private bool waitSecondaryRelease;

        private void Awake()
        {
            playerController = GetComponent<PlayerController>();
            inventoryController = GetComponent<InventoryController>();
            cursorController = GetComponent<CursorController>();
        }

        private void Update()
        {
            TryMine(playerController.Input.IsPrimaryHeld, ref waitPrimaryRelease, WorldLayer.Block);
            TryMine(playerController.Input.IsSecondaryHeld, ref waitSecondaryRelease, WorldLayer.Wall);
        }

        private void TryMine(bool isHeld, ref bool waitForRelease, WorldLayer layer)
        {
            if (!isHeld)
            {
                waitForRelease = false;
                return;
            }
            
            if (cursorController.IsOverUI)
            {
                waitForRelease = true;
                return;
            }

            if (inventoryController.IsHolding)
            {
                waitForRelease = true;
                return;
            }

            if (inventoryController.IsHoldingPlaceable)
            {
                waitForRelease = true;
                return;
            }

            if (waitForRelease) return;
            if (!cursorController.InReach) return;

            if (layer == WorldLayer.Block && worldSystem.WorldObjectSystem.TryGetObject(cursorController.Cell, out var origin))
            {
                worldSystem.WorldObjectSystem.ApplyDamage(origin, miningPower * Time.deltaTime);
                return;
            }

            if (layer == WorldLayer.Block && worldSystem.WorldTreeSystem.TryGetTree(cursorController.MouseWorldPos, cursorController.Cell, out var root))
            {
                worldSystem.WorldTreeSystem.ApplyDamage(root, cursorController.Cell.y, transform.position.x, miningPower * Time.deltaTime);
                return;
            }

            worldSystem.WorldDamageSystem.ApplyDamage(cursorController.Cell, layer, miningPower * Time.deltaTime);
        }
    }
}