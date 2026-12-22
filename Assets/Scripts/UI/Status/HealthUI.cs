using System.Collections.Generic;
using Combat;
using TMPro;
using UnityEngine;

namespace UI.Status
{
    public sealed class HealthUI : MonoBehaviour
    {
        [field: Header("玩家組件")]
        [field: SerializeField] private Health health;
        
        // ================================

        [field: Header("愛心設定") ]
        [field: Tooltip("單顆愛心的預製件")]
        [field: SerializeField] private HeartUI heartPrefab;
        
        [field: Tooltip("愛心要生成在哪個物件下")]
        [field: SerializeField] private Transform heartContainer;
        
        [field: Tooltip("一顆愛心代表多少生命值")]
        [field: SerializeField] private int healthPerHeart = 20;
        
        // ================================
        
        [field: Header("文字設定")]
        [field: SerializeField] private TextMeshProUGUI healthText;
        
        // ================================

        private readonly List<HeartUI> hearts = new();
        private bool started;
        
        // ================================

        private void OnEnable()
        {
            if (!started) return;

            health.OnHealthChanged += Refresh;
            Refresh();
        }

        private void Start()
        {
            started = true;
            OnEnable();
        }

        private void OnDisable()
        {
            if (!started) return;
            
            health.OnHealthChanged -= Refresh;
        }

        // ================================

        /// <summary>
        /// 用於按照目前的生命值更新愛心與文字
        /// </summary>
        private void Refresh()
        {
            var heartCount = Mathf.CeilToInt((float)health.MaxHealth / healthPerHeart);
            if (hearts.Count != heartCount)
                Rebuild(heartCount);

            for (var i = 0; i < hearts.Count; i++)
            {
                var heartHealth = health.CurrentHealth - i * healthPerHeart;
                hearts[i].SetFill((float)heartHealth / healthPerHeart);
            }

            healthText.text = $"{health.CurrentHealth} / {health.MaxHealth}";
        }

        /// <summary>
        /// 用於重新生成指定數量與愛心
        /// </summary>
        /// <param name="count"> 愛心的數量 </param>
        private void Rebuild(int count)
        {
            foreach (var heart in hearts)
                Destroy(heart.gameObject);
            
            hearts.Clear();

            for (var i = 0; i < count; i++)
                hearts.Add(Instantiate(heartPrefab, heartContainer));
        }
    }
}