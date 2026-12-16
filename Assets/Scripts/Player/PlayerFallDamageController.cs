using Combat;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(PlayerController))]
    public sealed class PlayerFallDamageController : MonoBehaviour
    {
        [field: Header("摔落參數")]
        [field: Tooltip("不會受到傷害的最大摔落高度")]
        [field: SerializeField] private float safeFallHeight = 20;
        
        [field: Tooltip("超過安全高度後，每一格所造成的傷害")]
        [field: SerializeField] private float damagePerCell = 5f;
        
        // ================================

        private Health health;
        private PlayerController playerController;
        
        // ================================

        private void Awake()
        {
            health = GetComponent<Health>();
            playerController = GetComponent<PlayerController>();
        }

        private void OnEnable()
        {
            playerController.OnLanded += HandleLanded;
        }

        private void OnDisable()
        {
            playerController.OnLanded -= HandleLanded;
        }
        
        // ================================

        /// <summary>
        /// 用於依照下落高度計算摔落傷害
        /// </summary>
        /// <param name="fallHeight"> 下墜的高度（格） </param>
        private void HandleLanded(float fallHeight)
        {
            var overHeight = fallHeight - safeFallHeight;
            if (overHeight <= 0) return;

            var damage = Mathf.RoundToInt(overHeight * damagePerCell);
            health.TakeDamage(new DamageInfo(damage, DamageSource.Fall));
        }
    }
}