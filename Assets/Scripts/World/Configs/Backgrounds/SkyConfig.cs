using System.Collections.Generic;
using UnityEngine;

namespace World.Configs.Backgrounds
{
    [CreateAssetMenu(menuName = "Owaribound/World/Background/Sky Config", fileName = "New Sky Config")]
    public sealed class SkyConfig : ScriptableObject
    {
        [field: Header("天體")]
        [field: Tooltip("太陽、月亮等，依照時間從畫面左邊升起、右邊落下")]
        [field: SerializeField] private List<CelestialData> bodies = new();
                                public IReadOnlyList<CelestialData> Bodies => bodies;

        [field: Tooltip("地平線相對於地表基準線的高度（格）")]
        [field: SerializeField] private float horizonOffset = 4;
                                public float HorizonOffset => horizonOffset;

        [field: Tooltip("軌道最高點離地平線多高（格）")]
        [field: SerializeField] private float arcHeight = 18;
                                public float ArcHeight => arcHeight;

        [field: Tooltip("相機上下移動時的視差係數：1 = 完全跟著相機")]
        [field: SerializeField] private float parallaxY = .95f;
                                public float ParallaxY => parallaxY;
                                
        // ================================

        [field: Header("星星")]
        [field: Tooltip("星空圖層，各自用不同的速度閃爍")]
        [field: SerializeField] private List<StarLayerData> starLayers = new();
                                public IReadOnlyList<StarLayerData> StarLayers => starLayers;

        [field: Tooltip("陽光亮度低於這個值時，星星完全出現")]
        [field: Range(0, 1)]
        [field: SerializeField] private float starFullBrightness = .25f;

        [field: Tooltip("陽光亮度高於這個值時，星星完全消失")]
        [field: Range(0, 1)]
        [field: SerializeField] private float starHiddenBrightness = .6f;

        // ================================

        /// <summary>
        /// 用於依照陽光的亮度計算星星的可見度
        /// </summary>
        /// <param name="sunBrightness"> 陽光的亮度（0 ~ 1） </param>
        /// <returns> 0 = 看不到，1 = 完全出現 </returns>
        public float GetStarVisibility(float sunBrightness)
        {
            return Mathf.InverseLerp(starHiddenBrightness, starFullBrightness, sunBrightness);
        }
    }

    [System.Serializable]
    public sealed class CelestialData
    {
        [field: Tooltip("天體的圖片（Pivot 設為 Center）")]
        [field: SerializeField] private Sprite sprite;
                                public Sprite Sprite => sprite;

        [field: Tooltip("升起的時間（0 = 午夜、0.5 = 中午）")]
        [field: Range(0, 1)]
        [field: SerializeField] private float riseTime;
                                public float RiseTime => riseTime;

        [field: Tooltip("落下的時間，可以比升起的時間小（代表跨過午夜）")]
        [field: Range(0, 1)]
        [field: SerializeField] private float setTime;
                                public float SetTime => setTime;
    }

    [System.Serializable]
    public sealed class StarLayerData
    {
        [field: Tooltip("星空的圖片（Pivot 設為 Bottom Left）")]
        [field: SerializeField] private Sprite sprite;
                                public Sprite Sprite => sprite;

        [field: Tooltip("閃爍的速度")]
        [field: SerializeField] private float twinkleSpeed = .5f;
                                public float TwinkleSpeed => twinkleSpeed;

        [field: Tooltip("閃爍時最多暗掉多少")]
        [field: Range(0, 1)]
        [field: SerializeField] private float twinkleStrength = .5f;
                                public float TwinkleStrength => twinkleStrength;
    }
}