using System.Collections;
using Combat;
using UnityEngine;

namespace Enemy
{
    [RequireComponent(typeof(Health))]
    public sealed class EnemyHurtController : MonoBehaviour
    {
        [field: Header("擊退參數")] [field: Tooltip("被擊退時往上彈的速度")] [field: SerializeField]
        private float knockbackUp = 4;

        [field: Tooltip("擊退抗性，0 = 完全擊退，1 = 完全不會被擊退")] [field: Range(0, 1)] [field: SerializeField]
        private float knockbackResist;

        [field: Tooltip("被擊退後多久不能行動")] [field: SerializeField]
        private float stunDuration = .3f;

        // ================================

        [field: Header("受傷顯示參數")] [field: Tooltip("受傷時要變色的圖片")] [field: SerializeField]
        private SpriteRenderer[] renderers;

        [field: Tooltip("受傷時的顏色")] [field: SerializeField]
        private Color flashColor = new(1f, .35f, .35f);

        [field: Tooltip("")] [field: SerializeField]
        private float flashDuration = .1f;

        // ================================

        public bool IsStunned => Time.time < stunUntil;

        // ================================

        private Health health;
        private Rigidbody2D rig;
        private Color[] originalColors;
        private Coroutine flashRoutine;
        private float stunUntil;

        // ================================

        private void Awake()
        {
            health = GetComponent<Health>();
            rig = GetComponent<Rigidbody2D>();

            originalColors = new Color[renderers.Length];
            for (var i = 0; i < renderers.Length; i++)
                originalColors[i] = renderers[i].color;
        }

        private void OnEnable()
        {
            health.OnDamaged += HandleDamaged;
        }

        private void OnDisable()
        {
        }

        // ================================
        
        /// <summary>
        /// 用於觸發擊退與閃色
        /// </summary>
        /// <param name="info"></param>
        private void HandleDamaged(DamageInfo info)
        {
            ApplyKnockback(info);

            if (flashRoutine != null)
            {
                StopCoroutine(flashRoutine);
                flashRoutine = null;
            }

            flashRoutine = StartCoroutine(Flash());
        }
        
        // ================================

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        private void ApplyKnockback(DamageInfo info)
        {
            var multiplier = 1 - knockbackResist;
            var force = info.Knockback * multiplier;
            if (force <= 0) return;

            var direction = Mathf.Sign(transform.position.x - info.SourcePosition.x);
            rig.linearVelocity = new Vector2(direction * force, knockbackUp * multiplier);
            stunUntil = Time.time + stunDuration;
        }

        private IEnumerator Flash()
        {
            foreach (var r in renderers)
                r.color = flashColor;

            yield return new WaitForSeconds(flashDuration);
            
            RestoreColor();
            flashRoutine = null;
        }

        private void RestoreColor()
        {
            for (var i = 0; i < renderers.Length; i++)
                renderers[i].color = originalColors[i];
        }
    }
}