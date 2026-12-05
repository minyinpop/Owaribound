using UnityEngine;
using World.Configs.Trees;

namespace World.Tree
{
    public sealed class FallingTree : MonoBehaviour
    {
        [field: Header("貼圖組件")]
        [field: SerializeField] private SpriteRenderer trunkRenderer;
        [field: SerializeField] private SpriteRenderer canopyRenderer;
        
        // ================================
        
        [field: Header("倒下設定")]
        [field: Tooltip("從開始到頃倒到地上所需要的秒數")]
        [field: SerializeField] private float fallDuration = .8f;

        private TreeConfig species;
        private WorldItemDropSystem dropSystem;
        private int length;
        private int direction;
        private float elapsed;

        private void Update()
        {
            elapsed += Time.deltaTime;

            var t = Mathf.Clamp01(elapsed / fallDuration);
            var angle = -direction * 90 * t * t;
            transform.rotation = Quaternion.Euler(0, 0, angle);

            if (t >= 1)
                Land();
        }

        /// <summary>
        /// 用於設定倒下的樹的外觀與掉落物的資料
        /// </summary>
        /// <param name="trunk"> 樹幹的資料 </param>
        /// <param name="canopy"> 樹冠的貼圖 </param>
        /// <param name="showCanopy"> 是否顯示樹冠（剩下樹樁的樹沒有樹冠） </param>
        /// <param name="flip"> 是否翻轉 </param>
        /// <param name="keep"> 留在原地的樹樁格數 </param>
        /// <param name="height"> 砍伐前的高度 </param>
        /// <param name="direction"> 倒下的方向 </param>
        /// <param name="species"> 樹木的資料 </param>
        /// <param name="dropSystem"> 掉落物系統 </param>
        public void Setup(
            Trunk trunk,
            Sprite canopy,
            bool showCanopy,
            bool flip,
            int keep,
            int height,
            int direction,
            TreeConfig species,
            WorldItemDropSystem dropSystem)
        {
            trunkRenderer.sprite = CropRange(trunk.sprite, keep, height, showCanopy);
            
            canopyRenderer.gameObject.SetActive(showCanopy);
            if (showCanopy)
            {
                canopyRenderer.sprite = canopy;
                canopyRenderer.transform.localPosition = trunk.canopyAnchor - new Vector2(0, keep);
            }

            transform.localScale = new Vector3(flip ? - 1 : 1, 1, 1);

            this.length = height - keep;
            this.direction = direction;
            this.species = species;
            this.dropSystem = dropSystem;
        }

        /// <summary>
        /// 倒在地上時，每一格樹幹生成一組木頭
        /// </summary>
        private void Land()
        {
            var pivot = transform.position;

            for (var i = 0; i < length; i++)
            {
                var amount = species.RollDropAmount(1);
                if (amount <= 0) continue;

                var position = pivot + new Vector3(direction * (i + .5f), .5f, 0);
                dropSystem.Spawn(species.DropItem, amount, position);
            }
            
            Destroy(gameObject);
        }

        /// <summary>
        /// 裁出倒下的那一段樹幹：去掉下面的樹樁，上面裁到砍之前的高度
        /// </summary>
        /// <param name="source"> 樹幹的圖片 </param>
        /// <param name="keep"> 要保留的格數 </param>
        /// <param name="height"> 原本樹幹的高度 </param>
        /// <param name="isFull"> 是否是完整的樹 </param>
        /// <returns> 返回裁掉後的樹幹的圖片 </returns>
        private Sprite CropRange(Sprite source, int keep, int height, bool isFull)
        {
            var rect = source.rect;
            var ppu = source.pixelsPerUnit;

            var bottom = rect.y + keep * ppu;
            var top = isFull ? rect.yMax : rect.y + height * ppu;

            rect.y = bottom;
            rect.height = top - bottom;
            return Sprite.Create(source.texture, rect, new Vector2(.5f, 0), ppu);
        }
    }
}