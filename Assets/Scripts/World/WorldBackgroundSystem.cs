using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using World.Background;
using World.Configs.Backgrounds;

namespace World
{
    [RequireComponent(typeof(WorldSystem))]
    public sealed class WorldBackgroundSystem : MonoBehaviour
    {
        [field: Header("組件")]
        [field: SerializeField] private Camera targetCamera;
        
        // ================================
        
        [field: Header("背景")]
        [field: Tooltip("世界生成後預設使用的背景")]
        [field: SerializeField] private BackgroundConfig defaultConfig;
        
        // ================================
        
        [field: Header("天體")]
        [field: Tooltip("天體的設定")]
        [field: SerializeField] private SkyConfig skyConfig;

        [field: Tooltip("天體使用的材質")]
        [field: SerializeField] private Material skyMaterial;

        [field: Tooltip("天體的渲染圖層")]
        [field: SerializeField] private string backgroundSortingLayer = "Background";
        
        // ================================

        private readonly List<ParallaxLayer> layers = new();
        private float baseline;
        
        // ================================

        private readonly List<CelestialBody> bodies = new();
        private readonly List<StarLayer> stars = new();
        private WorldSystem worldSystem;
        
        private const int LayerOrderStep = 10;
        private const int StarOrder = 1;
        private const int BodyOrder = 5;
        
        // ================================

        private void Awake()
        {
            worldSystem = GetComponent<WorldSystem>();
        }

        private void OnEnable()
        {
            CinemachineCore.CameraUpdatedEvent.AddListener(HandleCameraUpdated);
        }

        private void OnDisable()
        {
            CinemachineCore.CameraUpdatedEvent.RemoveListener(HandleCameraUpdated);
        }
        
        // ================================

        /// <summary>
        /// 用於世界生成後呼叫，設定地表基準線並建立預設背景
        /// </summary>
        /// <param name="surfaceY"> 地表基準線的高度 </param>
        public void Build(float surfaceY)
        {
            baseline = surfaceY;
            BuildSky();
            SetBackground(defaultConfig);
        }

        /// <summary>
        /// 用於換成另一套背景（之後切換生態域會用到）
        /// </summary>
        /// <param name="config"> 要使用的背景 </param>
        public void SetBackground(BackgroundConfig config)
        {
            #region 清除舊的圖層
                foreach (var layer in layers)
                    Destroy(layer.gameObject);
                
                layers.Clear();
            #endregion

            #region 依照資料建立圖層
                var viewWidth = targetCamera.orthographicSize * 2 * targetCamera.aspect;

                for (var i = 0; i < config.Layers.Count; i++)
                {
                    var data = config.Layers[i];
                    var go = new GameObject(data.Sprite.name, typeof(SpriteRenderer), typeof(ParallaxLayer));
                    go.transform.SetParent(transform, false);

                    var layer = go.GetComponent<ParallaxLayer>();
                    layer.Setup(data, baseline, i * LayerOrderStep, viewWidth);
                    layers.Add(layer);
                }
            #endregion

            UpdateLayers(targetCamera.transform.position);
        }
        
        // ================================
        
        /// <summary>
        /// 用於更新圖層的位置
        /// </summary>
        /// <param name="cameraPos"> 相機的位置 </param>
        private void UpdateLayers(Vector3 cameraPos)
        {
            foreach (var layer in layers)
                layer.UpdatePosition(cameraPos);

            UpdateSky(cameraPos);
        }

        private void BuildSky()
        {
            var viewHeight = targetCamera.orthographicSize * 2;
            var viewSize = new Vector2(viewHeight * targetCamera.aspect, viewHeight);

            #region 星空
                for (var i = 0; i < skyConfig.StarLayers.Count; i++)
                {
                    var data = skyConfig.StarLayers[i];
                    var go = new GameObject(data.Sprite.name, typeof(SpriteRenderer), typeof(StarLayer));
                    go.transform.SetParent(transform, false);

                    var layer = go.GetComponent<StarLayer>();
                    layer.Setup(data, skyMaterial, backgroundSortingLayer, StarOrder + i, viewSize);
                    stars.Add(layer);
                }
            #endregion
            
            #region 天體
                for (var i = 0; i < skyConfig.Bodies.Count; i++)
                {
                    var data = skyConfig.Bodies[i];
                    var go = new GameObject(data.Sprite.name, typeof(SpriteRenderer), typeof(CelestialBody));
                    go.transform.SetParent(transform, false);

                    var body = go.GetComponent<CelestialBody>();
                    body.Setup(data, skyMaterial, backgroundSortingLayer, BodyOrder + i, viewSize.x);
                    bodies.Add(body);
                }
            #endregion
        }
        
        /// <summary>
        /// 用於依照時間更新天體位置與星星的可見度
        /// </summary>
        private void UpdateSky(Vector3 cameraPos)
        {
            var time = worldSystem.WorldTimeSystem;
            var horizonY = baseline + skyConfig.HorizonOffset + (cameraPos.y - baseline) * skyConfig.ParallaxY;

            foreach (var body in bodies)
                body.UpdatePosition(cameraPos, horizonY, skyConfig.ArcHeight, time.TimeOfDay);

            var visibility = skyConfig.GetStarVisibility(time.SunColor.grayscale);
            foreach (var star in stars)
                star.UpdateLayer(cameraPos, visibility);
        }

        // ================================

        /// <summary>
        /// 用於 Cinemachine 移動完相機後才更新，避免背景抖動
        /// </summary>
        private void HandleCameraUpdated(CinemachineBrain brain)
        {
            UpdateLayers(brain.transform.position);
        }
    }
}