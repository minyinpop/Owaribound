using System;
using Inventory;
using Inventory.Data;
using Item.Configs;
using Player.Interaction;
using UnityEngine;
using World;

namespace Player
{
    [DefaultExecutionOrder(10)]
    [RequireComponent(typeof(PlayerController))]
    public sealed class InventoryController : MonoBehaviour
    {
        [field: Header("儲存格設定")]
        [field: SerializeField] private int size = 40;
        
        // ================================
        
        [field: Header("丟物品設定")]
        [field: SerializeField] private WorldItemDropSystem dropSystem;
        [field: SerializeField] private float throwForce = 5;
        [field: SerializeField] private float throwPickupDelay = 1.5f;
        
        // ================================
        
        private PlayerController playerController;
        private CursorController cursorController;
        
        // ================================
        
        public InventorySystem InventorySystem { get; private set; }
        
        // ================================

        public const int HotbarSize = 10;
        
        public int SelectedIndex { get; private set; }
        public ItemSlotData SelectedSlot => InventorySystem[SelectedIndex];
        
        // ================================
        
        public bool IsHoldingPlaceable => !SelectedSlot.IsEmpty && SelectedSlot.item.CanPlace;
        public bool IsOpen { get; private set; }
        public bool IsHolding => !heldSlot.IsEmpty;
        
        // ================================

        public event Action<int> OnSelectedChanged;
        public event Action<bool> OnOpenChanged;
        
        // ================================

        private ItemSlotData heldSlot;
        public ItemSlotData HeldSlot => heldSlot;
        
        // ================================
        
        public event Action OnHeldChanged;
        
        // ================================

        private void Awake()
        {
            playerController = GetComponent<PlayerController>();
            cursorController = GetComponent<CursorController>();
            
            InventorySystem = new InventorySystem(size);
        }

        private void OnEnable()
        {
            playerController.Input.OnHotbarSelected += Select;
            playerController.Input.OnMouseScrolled += Scroll;
            playerController.Input.OnInventoryToggled += ToggleOpen;
        }

        private void Update()
        {
            if (!IsHolding) return;
            if (!playerController.Input.IsPrimaryPressed && !playerController.Input.IsSecondaryPressed) return;
            if (cursorController.IsOverUI) return;

            DropHeld();
        }

        private void OnDisable()
        {
            playerController.Input.OnHotbarSelected -= Select;
            playerController.Input.OnMouseScrolled -= Scroll;
            playerController.Input.OnInventoryToggled -= ToggleOpen;
        }
        
        // ================================

        /// <summary>
        /// 設置背包面板的開啟與關閉
        /// </summary>
        /// <param name="open"> 開關狀態 </param>
        public void SetOpen(bool open)
        {
            if (IsOpen == open) return;
            
            if (!open)
                DropHeld();
            
            IsOpen = open;
            OnOpenChanged?.Invoke(open);
        }


        /// <summary>
        /// 處理點擊格子後的事件
        /// </summary>
        /// <param name="index"> 格子的索引 </param>
        public void ClickSlot(int index)
        {
            InventorySystem.ClickSlot(index, ref heldSlot);
            OnHeldChanged?.Invoke();
        }

        /// <summary>
        /// 丟棄手上的物品
        /// </summary>
        public void DropHeld()
        {
            if (!IsHolding) return;
            
            Throw(heldSlot.item, heldSlot.count);
            heldSlot = ItemSlotData.Empty;
            OnHeldChanged?.Invoke();
        }
        
        /// <summary>
        /// 把物品給添加到手上，如果兩邊物品不能疊加，則會丟棄正在拖曳中的物品
        /// </summary>
        /// <param name="item"> 要添加的物品 </param>
        /// <param name="count"> 要添加的數量 </param>
        public void GiveToHeld(ItemConfig item, int count)
        {
            if (!CanReceiveToHeld(item, count))
            {
                Throw(item, count);
                return;
            }

            if (IsHolding)
            {
                heldSlot.count += count;
            }
            else
            {
                heldSlot = new ItemSlotData
                {
                    item = item,
                    count = count
                };
            }

            OnHeldChanged?.Invoke();
        }
        
        /// <summary>
        /// 判斷是否可以添加物品到手上
        /// </summary>
        /// <param name="item"> 要添加的物品 </param>
        /// <param name="count"> 要添加的數量 </param>
        /// <returns> 回傳是否添加成功 </returns>
        public bool CanReceiveToHeld(ItemConfig item, int count)
        {
            if (!IsHolding) return true;
            return heldSlot.item == item && heldSlot.count + count <= item.MaxStack;
        }
        
        /// <summary>
        /// 當手上有物品並右鍵格子的時候，就會觸發這個方法
        /// </summary>
        /// <param name="index"> 格子的索引 </param>
        public void RightClickSlot(int index)
        {
            InventorySystem.RightClickSlot(index, ref heldSlot);
            OnHeldChanged?.Invoke();
        }

        /// <summary>
        /// 用於掉落身上的所有物品
        /// </summary>
        /// <param name="position"> 掉落的位置 </param>
        public void DropAll(Vector3 position)
        {
            if (IsHolding)
            {
                dropSystem.Spawn(heldSlot.item, heldSlot.count, position);
                heldSlot = ItemSlotData.Empty;
                OnHeldChanged?.Invoke();
            }

            for (var i = 0; i < InventorySystem.Size; i++)
            {
                var slot = InventorySystem[i];
                if (slot.IsEmpty) continue;

                dropSystem.Spawn(slot.item, slot.count, position);
                InventorySystem.TryRemoveAt(i, slot.count);
            }
            
            SetOpen(false);
        }

        // ================================

        /// <summary>
        /// 丟去物品到地上
        /// </summary>
        /// <param name="item"> 要被丟棄的物品 </param>
        /// <param name="count"> 要被丟棄的數量 </param>
        private void Throw(ItemConfig item, int count)
        {
            var origin = playerController.BodyCenter;
            var dir = Mathf.Sign(cursorController.MouseWorldPos.x - origin.x);
            
            var drop = dropSystem.Spawn(item, count, origin);
            drop.Rig.linearVelocity = new Vector2(dir, .5f) * throwForce;
            drop.SetPickupDelay(throwPickupDelay);
        }
        
        // ================================
        
        /// <summary>
        /// 處理點擊數字鍵時，選擇格子的邏輯
        /// </summary>
        /// <param name="index"> 格子的索引 </param>
        public void Select(int index)
        {
            if (index < 0) return;
            if (index >= HotbarSize) return;
            if (index == SelectedIndex) return;
            SelectedIndex = index;
            OnSelectedChanged?.Invoke(SelectedIndex);
        }

        /// <summary>
        /// 處裡滾動滾輪時，選擇格子的邏輯
        /// </summary>
        /// <param name="direction"> 滾動的方向 </param>
        private void Scroll(int direction)
        {
            Select((SelectedIndex + direction + HotbarSize) % HotbarSize);
        }
        
        /// <summary>
        /// 觸發背包的開啟與關閉（反轉）
        /// </summary>
        private void ToggleOpen()
        {
            SetOpen(!IsOpen);
        }
    }
}