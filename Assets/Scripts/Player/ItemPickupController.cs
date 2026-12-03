using System.Collections.Generic;
using Item;
using UnityEngine;
using World;

namespace Player
{
    [RequireComponent(typeof(PlayerController))]
    [RequireComponent(typeof(InventoryController))]
    public sealed class ItemPickupController : MonoBehaviour
    {
        [field: Header("世界系統")]
        [field: SerializeField] private WorldItemDropSystem dropSystem;
        
        // ================================

        [field: Header("參數設定")]
        [field: Tooltip("可以拾取的掉落物的圖層")]
        [field: SerializeField] private LayerMask dropLayer;
        [field: Tooltip("物品吸引範圍（格）")]
        [field: SerializeField] private float magnetRadius = 3;
        [field: Tooltip("物品拾取範圍（格）")]
        [field: SerializeField] private float pickupRadius = .5f;
        
        private PlayerController playerController;
        private InventoryController inventoryController;
        private ContactFilter2D filter;
        private readonly List<Collider2D> hits = new();

        private void Awake()
        {
            playerController = GetComponent<PlayerController>();
            inventoryController = GetComponent<InventoryController>();
            filter = new ContactFilter2D
            {
                useLayerMask = true,
                layerMask = dropLayer
            };
        }

        private void FixedUpdate()
        {
            var center = playerController.BodyCenter;
            Physics2D.OverlapCircle(center, magnetRadius, filter, hits);

            foreach (var hit in hits)
            {
                if (!hit.TryGetComponent(out ItemDrop dropItem)) continue;
                if (!dropItem.CanPickup) continue;
                if (!inventoryController.InventorySystem.CanAdd(dropItem.ItemConfig)) continue;

                var distance = Vector2.Distance(center, dropItem.Rig.position);

                if (distance > pickupRadius)
                {
                    dropItem.Attract(center);
                    continue;
                }

                var left = inventoryController.InventorySystem.TryAdd(dropItem.ItemConfig, dropItem.Count);
                
                if (left == 0)
                    dropSystem.Despawn(dropItem);
                else
                    dropItem.SetCount(left);
            }
        }
        
        private void OnDrawGizmosSelected()
        {
            var center = playerController.BodyCenter;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(center, magnetRadius);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(center, pickupRadius);
        }
    }
}