using UnityEngine;
using World.Configs.Trees;

namespace World.Tree
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class TreeView : MonoBehaviour
    {
        [field: Header("貼圖組件")]
        [field: SerializeField] private SpriteRenderer trunkRenderer;
        [field: SerializeField] private SpriteRenderer canopyRenderer;
        
        // ================================
        
        [field: Header("晃動效果")]
        [field: Tooltip("顯示樹圖層的父物件，用於添加晃動效果")]
        [field: SerializeField] private Transform visual;
        [field: Tooltip("擺動角度，x = 剛開始砍，y = 快倒了")]
        [field: SerializeField] private Vector2 shakeAngle = new Vector2(1, 5);
        [field: Tooltip("擺動速度，x = 剛開始砍，y = 快倒了")]
        [field: SerializeField] private Vector2 shakeSpeed = new Vector2(15, 40);

        private const float TrunkHalfWidth = .4f;
        
        public Vector2Int Root { get; private set; }
        
        private const float ShakeHoldTime = .1f;
        private float lastHitTime = -1;
        private float progress;
        private float phase;

        private void Update()
        {
            var isShaking = Time.time - lastHitTime < ShakeHoldTime;

            if (!isShaking)
            {
                phase = 0;
                visual.localRotation = Quaternion.identity;
                return;
            }

            var speed = Mathf.Lerp(shakeSpeed.x, shakeSpeed.y, progress);
            var amplitude = Mathf.Lerp(shakeAngle.x, shakeAngle.y, progress);
            
            phase += speed * Time.deltaTime;
            visual.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(phase) * amplitude);
        }

        /// <summary>
        /// 用於設定樹木初始參數的方法
        /// </summary>
        /// <param name="root"> 樹根在格子裡的位置 </param>
        /// <param name="trunk"> 樹幹的資料 </param>
        /// <param name="canopy"> 樹冠的圖片 </param>
        /// <param name="flip"> 是否翻轉樹木 </param>
        /// <param name="height"> 樹木的總高度 </param>
        public void Setup(Vector2Int root, Trunk trunk, Sprite canopy, bool flip, int height)
        {
            Root = root;

            var isFull = height >= trunk.height;

            trunkRenderer.sprite = isFull ? trunk.sprite : CropTrunk(trunk.sprite, height);

            canopyRenderer.gameObject.SetActive(isFull);
            if (isFull)
            {
                canopyRenderer.sprite = canopy;
                canopyRenderer.transform.localPosition = trunk.canopyAnchor;
            }
            
            var (minX, maxX) = trunk.GetHorizontalRange(height, false);
            
            var box = GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(maxX - minX, height);
            box.offset = new Vector2((minX + maxX) / 2, height / 2f);

            transform.localScale = new Vector3(flip ? -1 : 1, 1, 1);
        }

        /// <summary>
        /// 用於計算與生成樹樁貼圖的方法
        /// </summary>
        /// <returns></returns>
        private Sprite CropTrunk(Sprite source, int height)
        {
            var rect = source.rect;
            var ppu = source.pixelsPerUnit;
            rect.height = Mathf.Min(rect.height, height * ppu);
            return Sprite.Create(source.texture, rect, new Vector2(.5f, 0), ppu);
        }

        /// <summary>
        /// 用於通知這棵樹正在被砍的方法
        /// </summary>
        /// <param name="progress"> 砍伐的進度，0 = 剛開始，1 = 快倒了 </param>
        public void Hit(float progress)
        {
            lastHitTime = Time.time;
            this.progress = Mathf.Clamp01(progress);
        }
    }
}