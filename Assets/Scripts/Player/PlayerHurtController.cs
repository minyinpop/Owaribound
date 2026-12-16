using System.Collections;
using Combat;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(PlayerController))]
    public sealed class PlayerHurtController : MonoBehaviour
    {
        [field: Header("擊退參數")]
        [field: Tooltip("")]
        [field: SerializeField] private float knockbackUp = 6;
        
        [field: Tooltip("")]
        [field: SerializeField] private float controlLockDuration = .25f;
        
        // ================================
        
        [field: Header("閃爍參數")]
        [field: Tooltip("")]
        [field: SerializeField] private SpriteRenderer[] renderers;
        
        [field: Tooltip("")]
        [field: SerializeField] private float blinkInterval = .08f;
        
        [field: Tooltip("")]
        [field: Range(0, 1)]
        [field: SerializeField] private float blinkAlpha = .3f;
        
        // ================================

        private Health health;
        private PlayerController playerController;
        private Coroutine blinkRoutine;
        
        // ================================

        private void Awake()
        {
            health = GetComponent<Health>();
            playerController = GetComponent<PlayerController>();
        }

        private void OnEnable()
        {
            health.OnDamaged += HandleDamaged;
        }

        private void OnDisable()
        {
            health.OnDamaged -= HandleDamaged;
            
            if (blinkRoutine != null)
                StopCoroutine(blinkRoutine);
        }
        
        // ================================

        /// <summary>
        /// 用於觸發傷害與閃爍
        /// </summary>
        /// <param name="info"> 傷害資訊 </param>
        private void HandleDamaged(DamageInfo info)
        {
            ApplyKnockback(info);

            if (blinkRoutine != null)
                StopCoroutine(blinkRoutine);
            
            blinkRoutine = StartCoroutine(Blink());
        }

        /// <summary>
        /// 用於推開角色，與傷害來源的反方向
        /// </summary>
        /// <param name="info"> 傷害資訊 </param>
        private void ApplyKnockback(DamageInfo info)
        {
            if (info.Knockback <= 0) return;

            var direction = Mathf.Sign(transform.position.x - info.SourcePosition.x);
            playerController.Rig.linearVelocity = new Vector2(direction * info.Knockback, knockbackUp);
            playerController.LockControl(controlLockDuration);
        }

        /// <summary>
        /// 用於執行圖片的閃爍
        /// </summary>
        private IEnumerator Blink()
        {
            var visible = false;

            while (health.IsInvincible)
            {
                SetAlpha(visible ? 1 : blinkAlpha);
                visible = !visible;
                yield return new WaitForSeconds(blinkInterval);
            }
            
            SetAlpha(1);
            blinkRoutine = null;
        }

        /// <summary>
        /// 用於設定圖片的透明度
        /// </summary>
        /// <param name="alpha"> 透明度（0～1） </param>
        private void SetAlpha(float alpha)
        {
            foreach (var r in renderers)
            {
                var c = r.color;
                c.a = alpha;
                r.color = c;
            }
        }
        
        // ================================
        
#if UNITY_EDITOR
        [ContextMenu("測試：被左邊的怪物打到")]
        private void DebugHitFromLeft() =>
            health.TakeDamage(new DamageInfo(10, DamageSource.Enemy, transform.position + Vector3.left, 8));

        [ContextMenu("測試：被右邊的怪物打到")]
        private void DebugHitFromRight() =>
            health.TakeDamage(new DamageInfo(10, DamageSource.Enemy, transform.position + Vector3.right, 8));
#endif
    }
}