using System.Collections.Generic;
using UnityEngine;
using World.Configs.Blocks;
using World.Light;

namespace World
{
    [RequireComponent(typeof(WorldSystem))]
    public sealed class WorldLightSystem : MonoBehaviour
    {
        [field: Header("顯示組件")]
        [field: SerializeField] private SpriteRenderer overlay;
        
        // ================================
        
        [field: Header("光照參數")]
        [field: Tooltip("最大亮度（陽光的亮度）")]
        [field: SerializeField] private byte maxLight = 255;
        [field: Tooltip("光經過空氣時，每格減少的亮度")]
        [field: SerializeField] private byte airFalloff = 12;
        [field: Tooltip("光經過實心方塊，每格所減少的亮度")]
        [field: SerializeField] private byte solidFalloff = 48;

        private WorldSystem worldSystem;
        private LightCalculator lightCalculator;
        private Texture2D texture;
        private Color32[] pixels;
        
        // ================================
        
        [field: Header("閃爍參數")]
        [field: Tooltip("每隔幾秒重新計算一次參數")]
        [field: SerializeField] private float flickerInterval = .1f;
        
        [field: Tooltip("最暗會較低多少亮度")]
        [field: Range(0, 1)]
        [field: SerializeField] private float flickerStrength = .15f;

        [field: Tooltip("亮度變化的速度")]
        [field: SerializeField] private float flickerSpeed = 3;

        private readonly Dictionary<Vector2Int, Color32> baseColors = new();
        private float flickerTimer;
        
        // ================================

        private static readonly int SunColorID = Shader.PropertyToID("_SunColor");
        private static readonly int SkyBoostID = Shader.PropertyToID("_SkyBoost");
        
        // ================================

        private void Awake()
        {
            worldSystem = GetComponent<WorldSystem>();
        }

        private void Update()
        {
            if (lightCalculator == null || baseColors.Count == 0) return;

            #region 控制更新率
                flickerTimer += Time.deltaTime;
                if (flickerTimer < flickerInterval) return;
                flickerTimer = 0;
            #endregion

            #region 調整每個光源的亮度後重新計算
                var hasArea = false;
                var area = default(RectInt);

                foreach (var (cell, color) in baseColors)
                {
                    var noise = Mathf.PerlinNoise(Time.time * flickerSpeed, cell.x * 7.3f + cell.y * 3.1f);
                    var factor = 1 - noise * flickerStrength;
                    
                    lightCalculator.SetSource(cell, Scale(color, factor));
                    var rect = lightCalculator.Recalculate(cell);

                    area = hasArea ? Union(area, rect) : rect;
                    hasArea = true;
                }
                
                ApplyRect(area);
            #endregion
        }

        private void OnEnable()
        {
            worldSystem.OnBlockBroken += HandleCellChanged;
            worldSystem.OnBlockPlaced += HandleCellChanged;
            worldSystem.OnWallBroken += HandleCellChanged;
            worldSystem.OnWallPlaced += HandleCellChanged;
        }

        private void OnDisable()
        {
            worldSystem.OnBlockBroken -= HandleCellChanged;
            worldSystem.OnBlockPlaced -= HandleCellChanged;
            worldSystem.OnWallBroken -= HandleCellChanged;
            worldSystem.OnWallPlaced -= HandleCellChanged;
        }
        
        // ================================

        /// <summary>
        /// 用於重新計算整個世界的光照，並更新畫面
        /// </summary>
        public void CalculateAll()
        {
            var data = worldSystem.WorldData;
            
            lightCalculator = new LightCalculator(data, maxLight, airFalloff, solidFalloff);
            lightCalculator.CalculateAll();
            
            CreateTexture(data.Width, data.Height);
            ApplyAll();
        }

        /// <summary>
        /// 加入一個點光源，並更新附近的光照
        /// </summary>
        /// <param name="cell"> 光源所在的格子 </param>
        /// <param name="color"> 光的顏色 </param>
        public void AddSource(Vector2Int cell, Color32 color)
        {
            if (lightCalculator == null) return;

            baseColors[cell] = color;
            lightCalculator.SetSource(cell, color);
            ApplyRect(lightCalculator.Recalculate(cell));
        }

        /// <summary>
        /// 移除一個點光源，並更新附近的光照
        /// </summary>
        /// <param name="cell"> 光源所在的格子 </param>
        public void RemoveSource(Vector2Int cell)
        {
            if (lightCalculator == null) return;

            baseColors.Remove(cell);
            lightCalculator.RemoveSource(cell);
            ApplyRect(lightCalculator.Recalculate(cell));
        }

        /// <summary>
        /// 用於設定陽光的顏色與亮度
        /// </summary>
        /// <param name="color"> 陽光的顏色 </param>
        public void SetSunColor(Color color)
        {
            overlay.material.SetColor(SunColorID, color);

            var linear = color.linear;
            Shader.SetGlobalVector(SkyBoostID, new Vector4(
                1 / Mathf.Max(linear.r, .001f),
                1 / Mathf.Max(linear.g, .001f),
                1 / Mathf.Max(linear.b, .001f),
                1));
        }

        // ================================

        /// <summary>
        /// 用於建立光照貼圖，一格對應一個像素
        /// </summary>
        /// <param name="width"> 世界的總寬度 </param>
        /// <param name="height"> 世界的總高度 </param>
        private void CreateTexture(int width, int height)
        {
            if (texture) Destroy(texture);

            texture = new Texture2D(width, height, TextureFormat.ARGB32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            pixels = new Color32[width * height];
            
            overlay.sprite = Sprite.Create(texture, new Rect(0, 0, width, height), Vector2.zero, 1);
            overlay.transform.position = Vector3.zero;
            overlay.transform.localScale = Vector3.one;
        }

        /// <summary>
        /// 用於把每一格的亮度修改進貼圖，越暗的地方黑色越不透明
        /// </summary>
        private void ApplyAll()
        {
            var colors = lightCalculator.Colors;
            var width = texture.width;
            
            for (var y = 0; y < texture.height; y++)
            for (var x = 0; x < width; x++)
            {
                var c = colors[x, y];
                pixels[y * width + x] = c;
            }
            
            texture.SetPixels32(pixels);
            texture.Apply();
        }

        /// <summary>
        /// 用於把某一個範圍內的方塊更新光照
        /// </summary>
        /// <param name="rect"> 更新範圍 </param>
        private void ApplyRect(RectInt rect)
        {
            var colors = lightCalculator.Colors;
            var width = texture.width;
            
            for (var y = rect.yMin; y < rect.yMax; y++)
            for (var x = rect.xMin; x < rect.xMax; x++)
            {
                var c = colors[x, y];
                pixels[y * width + x] = c;
            }

            texture.SetPixels32(pixels);
            texture.Apply();
        }
        
        /// <summary>
        /// 用於把顏色依照比例調暗
        /// </summary>
        private static Color32 Scale(Color32 color, float factor)
        {
            return new Color32(
                (byte)(color.r * factor),
                (byte)(color.g * factor),
                (byte)(color.b * factor),
                255);
        }

        /// <summary>
        /// 用於合併兩者的範圍
        /// </summary>
        private RectInt Union(RectInt a, RectInt b)
        {
            var xMin = Mathf.Min(a.xMin, b.xMin);
            var yMin = Mathf.Min(a.yMin, b.yMin);
            var xMax = Mathf.Max(a.xMax, b.xMax);
            var yMax = Mathf.Max(a.yMax, b.yMax);
            return new RectInt(xMin, yMin, xMax - xMin, yMax - yMin);
        }

        // ================================

        /// <summary>
        /// 用於方塊或是牆壁改變時，就更新計算附近的光照
        /// </summary>
        /// <param name="cell"> 有變動的位置 </param>
        /// <param name="blockConfig"> 格子裡面的資料 </param>
        private void HandleCellChanged(Vector3Int cell, BlockConfig blockConfig)
        {
            if (lightCalculator == null) return;

            var rect = lightCalculator.Recalculate((Vector2Int)cell);
            ApplyRect(rect);
        }
    }
}