using System;
using UnityEngine;

namespace Combat
{
    public sealed class Health : MonoBehaviour
    {
        [field: Header("生命值相關")]
        [field: Tooltip("最大生命值")]
        [field: SerializeField] private int maxHealth = 100;
                                public int MaxHealth => maxHealth;
        
        [field: Header("受傷相關")]
        [field: Tooltip("受傷後的無敵時間（秒）")]
        [field: SerializeField] private float invincibleDuration = .67f;
        
        public int CurrentHealth { get; private set; }
        public bool IsDead => CurrentHealth <= 0;
        public bool IsInvincible => Time.time < invincibleUntil;

        private float invincibleUntil;
        
        // ================================

        public event Action<DamageInfo> OnDamaged;

        public event Action<int> OnHealed;

        public event Action<DamageInfo> OnDied;

        public event Action OnHealthChanged;
        
        // ================================

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }
        
        // ================================

        /// <summary>
        /// 用於造成傷害
        /// </summary>
        /// <param name="info"> 傷害資訊 </param>
        /// <returns> 是否受到傷害（無敵中或死亡會回傳 false） </returns>
        public bool TakeDamage(DamageInfo info)
        {
            if (IsDead) return false;
            if (IsInvincible) return false;
            if (info.Amount <= 0) return false;

            CurrentHealth = Mathf.Max(CurrentHealth - info.Amount, 0);
            invincibleUntil = Time.time + invincibleDuration;
            
            OnDamaged?.Invoke(info);
            OnHealthChanged?.Invoke();
            
            if (IsDead)
                OnDied?.Invoke(info);

            return true;
        }

        /// <summary>
        /// 用於回復生命值
        /// </summary>
        /// <param name="amount"> 回復量 </param>
        public void Heal(int amount)
        {
            if (IsDead) return;
            if (amount <= 0) return;

            var before = CurrentHealth;
            CurrentHealth = Mathf.Min(CurrentHealth + amount, maxHealth);

            var healed = CurrentHealth - before;
            if (healed <= 0) return;
            
            OnHealed?.Invoke(healed);
            OnHealthChanged?.Invoke();
        }

        /// <summary>
        /// 用於復活玩家
        /// </summary>
        public void Revive()
        {
            CurrentHealth = maxHealth;
            invincibleUntil = Time.time + invincibleDuration;
            OnHealthChanged?.Invoke();
        }
        
        // ================================
        
#if UNITY_EDITOR
        [ContextMenu("測試；受到 20 點傷害")]
        private void DebugDamage() => TakeDamage(new DamageInfo(20, DamageSource.Environment));

        [ContextMenu("測試：回復 20 點")]
        private void DebugHeal() => Heal(20);
#endif
    }
}