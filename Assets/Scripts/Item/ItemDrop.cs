using Item.Configs;
using UnityEngine;

namespace Item
{
    public sealed class ItemDrop : MonoBehaviour
    {
        [field: Header("自身組件")]
        [field: SerializeField] private SpriteRenderer spr;
        [field: SerializeField] private Rigidbody2D rig;
                                public Rigidbody2D Rig => rig;
        
        public ItemConfig ItemConfig { get; private set; }
        public int Count { get; private set; }
        
        // ================================
        
        [field: Header("屬性設定")]
        [field: Tooltip("物品掉落時的跳躍力道")]
        [field: SerializeField] private float popForce = 3;
        
        public float PickupableTime { get; private set; }
        public bool CanPickup => Time.time >= PickupableTime;
        
        // ================================
        
        [field: Header("浮動設定")]
        [field: Tooltip("浮動的最大高度（單位：格），2 / 16 代表 2 格像素")]
        [field: SerializeField] private float bobHeight = 2f / 16f;
        [field: Tooltip("浮動的速度")]
        [field: SerializeField] private float bobSpeed = 2f;
        [field: Tooltip("是否依照像素點的方式一格一格移動")]
        [field: SerializeField] private bool isPixelBob;
        
        private float bobPhase;
        
        // ================================
        
        [field: Header("吸引設定")]
        [field: Tooltip("物品被玩家吸引時的加速度")]
        [field: SerializeField] private float attractAcceleration = 30;
        [field: Tooltip("物品被玩家吸引時的最大移動速度")]
        [field: SerializeField] private float maxAttractSpeed = 15;
        
        private const float AttractHoldTime = .1f;
        private float lastAttractTime = -1;
        private Vector2 attractTarget;
        private float attractSpeed;

        private void FixedUpdate()
        {
            var isAttracted = Time.time - lastAttractTime < AttractHoldTime;

            if (!isAttracted)
            {
                if (rig.bodyType != RigidbodyType2D.Dynamic)
                {
                    rig.bodyType = RigidbodyType2D.Dynamic;
                    attractSpeed = 0;
                }

                return;
            }
            
            if (rig.bodyType != RigidbodyType2D.Kinematic)
                rig.bodyType = RigidbodyType2D.Kinematic;
            
            attractSpeed = Mathf.Min(attractSpeed + attractAcceleration * Time.fixedDeltaTime, maxAttractSpeed);

            var direction = (attractTarget - rig.position).normalized;
            rig.linearVelocity = direction * attractSpeed;
        }

        private void Update()
        {
            var t = (Mathf.Sin(Time.time * bobSpeed + bobPhase) + 1) * .5f;
            var y = 0f;
            if (isPixelBob)
                y = Mathf.Round(t * bobHeight * 16) / 16;
            else
                y = t * bobHeight;
            spr.transform.localPosition = new Vector3(0, y, 0);
        }

        public void Initialize(ItemConfig itemConfig, int count)
        {
            ItemConfig = itemConfig;
            Count = count;

            spr.sprite = ItemConfig.Icon;
            rig.linearVelocity = new Vector2(Random.Range(-.5f, .5f), 1) * popForce;

            bobPhase = Random.Range(0, Mathf.PI * 2);
        }

        public void SetCount(int count)
        {
            Count = count;
        }

        public void SetPickupDelay(float delay)
        {
            PickupableTime = Time.time + delay;
        }

        public void Attract(Vector2 target)
        {
            attractTarget = target;
            lastAttractTime = Time.time;
        }
    }
}