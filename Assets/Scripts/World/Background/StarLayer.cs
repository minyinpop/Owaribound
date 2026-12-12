using UnityEngine;
using World.Configs.Backgrounds;

namespace World.Background
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class StarLayer : MonoBehaviour
    {
        private SpriteRenderer spr;
        private StarLayerData data;
        private float noiseSeed;
        
        // ============================

        private void Awake()
        {
            spr = GetComponent<SpriteRenderer>();
        }

        // ============================

        public void Setup(StarLayerData data, Material material, string sortingLayer, int order, Vector2 viewSize)
        {
            this.data = data;

            spr.sprite = data.Sprite;
            spr.sharedMaterial = material;
            spr.drawMode = SpriteDrawMode.Tiled;
            spr.sortingLayerName = sortingLayer;
            spr.sortingOrder = order;

            #region 鋪滿畫面（上下左右都多鋪一張）
                var tile = data.Sprite.bounds.size;
                spr.size = new Vector2(
                    (Mathf.CeilToInt(viewSize.x / tile.x) + 1) * tile.x,
                    (Mathf.CeilToInt(viewSize.y / tile.y) + 1) * tile.y);
            #endregion

            noiseSeed = Random.value * 100;
        }
        
        /// <summary>
        /// 用於讓星空跟著相機，並更新透明度
        /// </summary>
        /// <param name="cameraPos"> 相機的位置 </param>
        /// <param name="visibility"> 星星的可見度（0 ~ 1） </param>
        public void UpdateLayer(Vector3 cameraPos, float visibility)
        {
            #region 跟著相機（星星在畫面上固定不動）
                var x = Mathf.Round((cameraPos.x - spr.size.x / 2) * 8) / 8;
                var y = Mathf.Round((cameraPos.y - spr.size.y / 2) * 8) / 8;
                transform.position = new Vector3(x, y, 0);
            #endregion

            #region 閃爍：亮度在 (1 - 強度) ~ 1 之間飄動
                var noise = Mathf.PerlinNoise(noiseSeed, Time.time * data.TwinkleSpeed);
                var twinkle = 1 - data.TwinkleStrength * noise;
            #endregion

            spr.color = new Color(1, 1, 1, visibility * twinkle);
        }
    }
}