using UnityEngine;

namespace Combat
{
    [RequireComponent(typeof(Health))]
    public sealed class HealthRegen : MonoBehaviour
    {
        [field: Header("回血設定")]
        [field: Tooltip("每秒恢復多少生命值")]
        [field: SerializeField] private float regenPerSecond = 2;
        
        [field: Tooltip("受傷後要多少秒後才會開始回血")]
        [field: SerializeField] private float regenDelay = 5;
        
        // ================================

        private Health health;
        private float regenStartTime;
        private float pending;
        
        // ================================

        private void Awake()
        {
            health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            health.OnDamaged += HandleDamaged;
        }

        private void Update()
        {
            if (health.IsDead) return;
            if (health.CurrentHealth >= health.MaxHealth)
            {
                pending = 0;
                return;
            }

            if (Time.time < regenStartTime) return;
            
            pending += regenPerSecond * Time.deltaTime;

            var amount = Mathf.FloorToInt(pending);
            if (amount <= 0) return;

            pending -= amount;
            health.Heal(amount);
        }

        private void OnDisable()
        {
            health.OnDamaged -= HandleDamaged;
        }
        
        // ================================

        /// <summary>
        /// 用於受傷時重新計算開始回血的時間
        /// </summary>
        /// <param name="info"> 傷害資訊 </param>
        private void HandleDamaged(DamageInfo info)
        {
            regenStartTime = Time.time + regenDelay;
            pending = 0;
        }
    }
}