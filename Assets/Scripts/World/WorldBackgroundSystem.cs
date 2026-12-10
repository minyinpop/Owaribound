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
        
        [field: Header("背景")]
        [field: Tooltip("世界生成後預設使用的背景")]
        [field: SerializeField] private BackgroundConfig defaultConfig;

        private readonly List<ParallaxLayer> layers = new();
        private float baseline;
        
        // ================================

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
        /// 世界生成後呼叫，設定地表基準線並建立預設背景
        /// </summary>
        /// <param name="surfaceY"> 地表基準線的高度 </param>
        public void Build(float surfaceY)
        {
            baseline = surfaceY;
            SetBackground(defaultConfig);
        }

        /// <summary>
        /// 換成另一套背景（之後切換生態域會用到）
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
                    layer.Setup(data, baseline, i, viewWidth);
                    layers.Add(layer);
                }
            #endregion

            UpdateLayers(targetCamera.transform.position);
        }
        
        // ================================

        /// <summary>
        /// Cinemachine 移動完相機後才更新，避免背景抖動
        /// </summary>
        private void HandleCameraUpdated(CinemachineBrain brain)
        {
            UpdateLayers(brain.transform.position);
        }

        private void UpdateLayers(Vector3 cameraPos)
        {
            foreach (var layer in layers)
                layer.UpdatePosition(cameraPos);
        }
    }
}