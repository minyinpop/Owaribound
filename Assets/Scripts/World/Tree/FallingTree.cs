using UnityEngine;
using UnityEngine.Rendering.Universal;
using World.Configs.Tree;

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
        /// <param name="length"> 倒下的樹幹格數 </param>
        /// <param name="direction"> 倒下的方向 </param>
        /// <param name="species"> 樹木的資料 </param>
        /// <param name="dropSystem"> 掉落物系統 </param>
        public void Setup(
            Trunk trunk,
            Sprite canopy,
            bool showCanopy,
            bool flip,
            int keep,
            int length,
            int direction,
            TreeConfig species,
            WorldItemDropSystem dropSystem)
        {
            trunkRenderer.sprite = CropTop(trunk.sprite, keep);
            
            canopyRenderer.gameObject.SetActive(showCanopy);
            if (showCanopy)
            {
                canopyRenderer.sprite = canopy;
                canopyRenderer.transform.localPosition = trunk.canopyAnchor - new Vector2(0, keep);
            }

            transform.localScale = new Vector3(flip ? - 1 : 1, 1, 1);

            this.length = length;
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
        /// 用於計算相對滑鼠下方，幾格樹木要保留，上方幾格要砍掉
        /// </summary>
        /// <param name="source"> 樹幹的圖片 </param>
        /// <param name="keep"> 要保留的格數 </param>
        /// <returns> 返回裁掉後的樹幹的圖片 </returns>
        private Sprite CropTop(Sprite source, int keep)
        {
            if (keep <= 0) return source;

            var rect = source.rect;
            var ppu = source.pixelsPerUnit;
            var cut = keep * ppu;

            rect.y += cut;
            rect.height -= cut;
            return Sprite.Create(source.texture, rect, new Vector2(.5f, 0), ppu);
        }
    }
}