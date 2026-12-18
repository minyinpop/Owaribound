using System.Collections;
using Combat;
using UnityEngine;
using World;

namespace Player
{
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(PlayerController))]
    [RequireComponent(typeof(InventoryController))]
    public sealed class PlayerDeathController : MonoBehaviour
    {
        [field: Header("其它系統")]
        [field: SerializeField] private WorldSystem worldSystem;
        
        // ================================

        [field: Header("重生設定")]
        [field: Tooltip("死亡幾秒後重生")]
        [field: SerializeField] private float respawnDelay = 5;
        
        // ================================
        
        [field: Header("死亡時關閉")]
        [field: Tooltip("死亡時停用的腳本")]
        [field: SerializeField] private Behaviour[] disableOnDeath;
        
        [field: Tooltip("死亡時要隱藏的圖片")]
        [field: SerializeField] private SpriteRenderer[] renderers;
        
        // ================================

        private Health health;
        private PlayerController playerController;
        private InventoryController inventoryController;
        
        // ================================

        private IEnumerator delayRoutine;
        
        // ================================

        private void Awake()
        {
            health = GetComponent<Health>();
            playerController = GetComponent<PlayerController>();
            inventoryController = GetComponent<InventoryController>();
        }

        private void OnEnable()
        {
            health.OnDied += HandleDied;
        }

        private void OnDisable()
        {
            health.OnDied -= HandleDied;
            
            if (delayRoutine != null)
            {
                StopCoroutine(delayRoutine);
                delayRoutine = null;
            }
        }

        // ================================

        /// <summary>
        /// 用於切換角色的存活狀態
        /// </summary>
        /// <param name="alive"> 是否存活 </param>
        private void SetAlive(bool alive)
        {
            foreach (var behaviour in disableOnDeath)
                behaviour.enabled = alive;
            
            foreach (var spriteRenderer in renderers)
                spriteRenderer.enabled = alive;
            
            playerController.Rig.simulated = alive;
        }
        
        private IEnumerator RespawnAfterDelay()
        {
            yield return new WaitForSeconds(respawnDelay);
            Respawn();
        }

        /// <summary>
        /// 用於把角色送回到重生點並恢復狀態
        /// </summary>
        private void Respawn()
        {
            transform.position = worldSystem.SpawnPoint;
            playerController.ResetMotion();
            health.Revive();
            SetAlive(true);
        }
        
        // ================================
        
        /// <summary>
        /// 用於在死亡時數發的事件
        /// </summary>
        /// <param name="info"> 致死的傷害資訊 </param>
        private void HandleDied(DamageInfo info)
        {
            inventoryController.DropAll(playerController.BodyCenter);
            SetAlive(false);
            
            if (delayRoutine != null)
            {
                StopCoroutine(delayRoutine);
                delayRoutine = null;
            }

            delayRoutine = RespawnAfterDelay();
            StartCoroutine(delayRoutine);
        }
        
        // ================================
        
        // TODO 記得刪除
        
#if UNITY_EDITOR
        [ContextMenu("測試：立即死亡")]
        private void DebugDie() => health.TakeDamage(new DamageInfo(health.MaxHealth, DamageSource.Environment));
#endif
    }
}