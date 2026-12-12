using UnityEngine;

namespace World
{
    [RequireComponent(typeof(WorldSystem))]
    public sealed class WorldTimeSystem : MonoBehaviour
    {
        [field: Header("時間參數")]
        [field: Tooltip("一天的長度（秒）")]
        [field: SerializeField] private float dayLength = 1440;
        
        [field: Tooltip("目前時間（0 = 午夜、0.25 = 清晨、0.5 = 中午、 0.75 = 黃昏）")]
        [field: Range(0, 1)]
        [field: SerializeField] private float timeOfDay = .3f;
                                public float TimeOfDay => timeOfDay;
        
        [field: Header("天色")]
        [field: Tooltip("一天之中太陽光的變化")]
        [field: SerializeField] private Gradient sunGradient = CreateDefaultGradient();
                                public Color SunColor => sunGradient.Evaluate(timeOfDay);
        
        // ================================

        private WorldSystem worldSystem;
        
        // ================================
        
        [field: Header("開發測試")]
        [field: Tooltip("暫停時間的流動")]
        [field: SerializeField] private bool paused;
        
        // ================================

        private void Awake()
        {
            worldSystem = GetComponent<WorldSystem>();
        }

        private void Update()
        {
            #region 時間流動
                if (!paused && dayLength > 0)
                    timeOfDay = Mathf.Repeat(timeOfDay + Time.deltaTime / dayLength, 1);
            #endregion
            
            worldSystem.WorldLightSystem.SetSunColor(SunColor);
        }

        // ================================

        /// <summary>
        /// 用於取得遊戲內的時間（24 小時）
        /// </summary>
        /// <returns> 回傳時與分 </returns>
        public (int hour, int minute) GetClock()
        {
            var totalMinutes = Mathf.FloorToInt(timeOfDay * 24 * 60);
            return (totalMinutes / 60, totalMinutes % 60);
        }

        // ================================
        
        /// <summary>
        /// 設定預設的天色漸層
        /// </summary>
        /// <returns></returns>
        private static Gradient CreateDefaultGradient()
        {
            var night = new Color(0.15f, 0.17f, 0.30f);
            var dawn  = new Color(1.00f, 0.60f, 0.35f);
            var day   = Color.white;
            var dusk  = new Color(1.00f, 0.45f, 0.30f);

            var gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(night, 0.00f),
                    new GradientColorKey(night, 0.18f),
                    new GradientColorKey(dawn,  0.23f),
                    new GradientColorKey(day,   0.30f),
                    new GradientColorKey(day,   0.70f),
                    new GradientColorKey(dusk,  0.77f),
                    new GradientColorKey(night, 0.82f),
                    new GradientColorKey(night, 1.00f),
                },
                new[]
                {
                    new GradientAlphaKey(1, 0),
                    new GradientAlphaKey(1, 1),
                });
            
            return gradient;
        }
    }
}