using System;
using Input;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(AnimationController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [field: Header("自身組件")]
        [field: SerializeField] private Rigidbody2D rig;
                                public Rigidbody2D Rig => rig;
        [field: SerializeField] private Animator anima;
                                public Animator Anima => anima;
                                
        // ================================
        
        [field: Header("其它組件")]
        [field: SerializeField] private InputHandler input;
                                public InputHandler Input => input;
        
        // ================================
        
        [field: Header("移動設定")]
        [field: SerializeField] private float moveSpeed = 5;
        
        // ================================
        
        [field: Header("跳躍設定")]
        [field: SerializeField] private float jumpForce = 5;
        
        // ================================
        
        [field: Header("地板偵測設定")]
        [field: SerializeField] private Vector2 offset = new(0, .1f);
        [field: SerializeField] private Vector2 size = new(.7f, .05f);
        [field: SerializeField] private float distance = .15f;
        [field: SerializeField] private LayerMask layerMask;
        [field: SerializeField] private float leaveGroundDelay = .08f;
        
        // ================================
        
        [field: Header("身體設定")]
        [field: Tooltip("身體中心相對於腳底的高度（格）")]
        [field: SerializeField] private float bodyCenterHeight = 2;
                                public Vector3 BodyCenter => transform.position + Vector3.up * bodyCenterHeight;
                                
        // ================================
        
        public bool IsGrounded { get; private set; }
        public bool IsAirborne { get; private set; }
        public bool IsControlLocked => Time.time < controlLockUntil;
        
        // ================================

        private bool jumpRequested;
        private float leaveGroundTime;
        private float controlLockUntil;
        private bool wasAirborne;
        private float fallStartY;
        
        // ================================

        /// <summary>
        /// 用於落地時觸發，參數為下落的高度（格）
        /// </summary>
        public event Action<float> OnLanded; 
        
        // ================================

        private void OnEnable()
        {
            Input.OnJumpPerformed += RequestJump;
        }

        private void FixedUpdate()
        {
            #region 地板檢測
                var origin = (Vector2)transform.position + offset;
                IsGrounded = Physics2D.BoxCast(origin, size, 0, Vector2.down, distance, layerMask);
            #endregion
            
            #region 空中檢測
                leaveGroundTime = IsGrounded ? 0 : leaveGroundTime + Time.fixedDeltaTime;

                if (!IsAirborne && leaveGroundTime >= leaveGroundDelay)
                {
                    IsAirborne = true;
                }
                else if (IsAirborne && IsGrounded && rig.linearVelocityY <= .01f)
                {
                    IsAirborne = false;
                }
            #endregion
            
            #region 落地檢測
                if (IsAirborne)
                {
                    if (!wasAirborne)
                        fallStartY = transform.position.y;

                    fallStartY = Mathf.Max(fallStartY, transform.position.y);
                }
                else if (wasAirborne)
                {
                    OnLanded?.Invoke(fallStartY - transform.position.y);
                }

                wasAirborne = IsAirborne;
            #endregion
            
            #region 移動
                if (!IsControlLocked)
                    rig.linearVelocityX = Input.WalkDir * moveSpeed;
            #endregion

            #region 跳躍
                if (jumpRequested && IsGrounded && !IsAirborne && !IsControlLocked)
                {
                    IsAirborne = true;
                    rig.linearVelocityY = jumpForce;
                }

                jumpRequested = false;
            #endregion
        }

        private void OnDisable()
        {
            Input.OnJumpPerformed -= RequestJump;
        }
        
        // ================================

        /// <summary>
        /// 用於讓玩家暫時失去控制（秒）
        /// </summary>
        /// <returns></returns>
        public void LockControl(float duration)
        {
            controlLockUntil = Mathf.Max(controlLockUntil, Time.time + duration);
        }

        /// <summary>
        /// 用於重生時，清除所有移動與空中狀態
        /// </summary>
        public void ResetMotion()
        {
            rig.linearVelocity = Vector2.zero;

            IsAirborne = false;
            wasAirborne = false;
            leaveGroundTime = 0;
            fallStartY = transform.position.y;

            controlLockUntil = 0;
            jumpRequested = false;
        }

        // ================================

        /// <summary>
        /// 用於觸發跳躍
        /// </summary>
        /// <returns></returns>
        private void RequestJump()
        {
            jumpRequested = true;
        }
    }
}