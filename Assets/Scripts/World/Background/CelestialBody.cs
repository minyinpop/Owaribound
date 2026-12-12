using Unity.Mathematics;
using UnityEngine;
using World.Configs.Backgrounds;

namespace World.Background
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class CelestialBody : MonoBehaviour
    {
        private SpriteRenderer spr;
        private CelestialData data;
        private float halfWidth;
        
        // ============================

        private void Awake()
        {
            spr = GetComponent<SpriteRenderer>();
        }
        
        // ============================

        /// <summary>
        /// 用於設定天體的圖片、材質與排序
        /// </summary>
        /// <param name="data"> 天體資料 </param>
        /// <param name="material"> 天體材質（Owaribound/Sky Body） </param>
        /// <param name="sortingLayer"> Sorting Layer 名稱 </param>
        /// <param name="order"> 排序（越大越前面） </param>
        /// <param name="viewWidth"> 相機畫面的寬度 </param>
        public void Setup(CelestialData data, Material material, string sortingLayer, int order, float viewWidth)
        {
            this.data = data;
            
            spr.sprite = data.Sprite;
            spr.sharedMaterial = material;
            spr.sortingLayerName = sortingLayer;
            spr.sortingOrder = order;
            
            halfWidth = viewWidth / 2 + data.Sprite.bounds.extents.x;
        }

        /// <summary>
        /// 用於依照時間，把天體放到弧線上對應的位置
        /// </summary>
        /// <param name="cameraPos"> 相機的位置 </param>
        /// <param name="horizonY"> 地平線的高度 </param>
        /// <param name="arcHeight"> 軌道最高點離地平線多高 </param>
        /// <param name="timeOfDay"> 目前時間（0 ~ 1） </param>
        public void UpdatePosition(Vector3 cameraPos, float horizonY, float arcHeight, float timeOfDay)
        {
            #region 計算天體移動到哪裡
                var duration = Mathf.Repeat(data.SetTime - data.RiseTime, 1);
                var progress = Mathf.Repeat(timeOfDay - data.RiseTime, 1) / duration;

                spr.enabled = progress <= 1;
                if (!spr.enabled) return;
            #endregion

            #region 沿著弧線移動
                var x = cameraPos.x + Mathf.Lerp(-halfWidth, halfWidth, progress);
                var y = horizonY + Mathf.Sin(progress * Mathf.PI) * arcHeight;
            #endregion

            transform.position = new Vector3(Snap(x), Snap(y), 0);
        }
        
        // ============================

        /// <summary>
        /// 用於對齊像素格（PPU 8）
        /// </summary>
        /// <param name="value"> 移動的值 </param>
        /// <returns> 回傳計算好的值 </returns>
        private float Snap(float value)
        {
            return Mathf.Round(value * 8) / 8;
        }
    }
}