using UnityEngine;
using World.Configs.Backgrounds;

namespace World.Background
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class ParallaxLayer : MonoBehaviour
    {
        [field: SerializeField] private string backgroundSortingLayer = "Background";
        
        private SpriteRenderer spr;
        private BackgroundLayerData data;
        private float baseline;
        private float tileWidth;
        private float viewWidth;
        
        // ============================

        /// <summary>
        /// 用於設定圖層的圖片、排序，以及要重複幾張才能蓋滿畫面
        /// </summary>
        /// <param name="data"> 圖層資料 </param>
        /// <param name="baseline"> 地表基準線的高度 </param>
        /// <param name="order"> 排序（越大越前面） </param>
        /// <param name="viewWidth"> 相機畫面的寬度 </param>
        public void Setup(BackgroundLayerData data, float baseline, int order, float viewWidth)
        {
            spr = GetComponent<SpriteRenderer>();

            this.data = data;
            this.baseline = baseline;
            this.viewWidth = viewWidth;

            #region 設定外觀
                spr.sprite = data.Sprite;
                spr.drawMode = SpriteDrawMode.Tiled;
                spr.sortingLayerName = backgroundSortingLayer;
                spr.sortingOrder = order;
            #endregion

            #region 重複的張數
                var size = data.Sprite.bounds.size;
                tileWidth = size.x;

                var tileCount = Mathf.CeilToInt(viewWidth / tileWidth) + 2;
                spr.size = new Vector2(tileWidth * tileCount, size.y);
            #endregion
        }
        
        /// <summary>
        /// 用於依照相機的位置與視差係數，來更新圖層的位置
        /// </summary>
        /// <param name="cameraPos"> 相機的位置 </param>
        public void UpdatePosition(Vector3 cameraPos)
        {
            #region X：視差移動 + 無限循環
            // 圖案在世界上「應該」在的位置
            var anchorX = cameraPos.x * data.Parallax.x + Time.time * data.ScrollSpeed;

            // 從畫面左邊往左找到最近的一個「圖案起點」，整條從那裡開始鋪
            var cameraLeft = cameraPos.x - viewWidth / 2;
            var x = anchorX + Mathf.Floor((cameraLeft - anchorX) / tileWidth) * tileWidth;
            #endregion

            #region Y：以地表為基準，相機上下移動時也有視差
            var y = baseline + data.OffsetY + (cameraPos.y - baseline) * data.Parallax.y;
            #endregion

            transform.position = new Vector3(x, y, 0);
        }
    }
}