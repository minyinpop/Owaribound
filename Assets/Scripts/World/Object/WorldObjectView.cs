using UnityEngine;
using World.Configs.Objects;

namespace World.Object
{
    public sealed class WorldObjectView : MonoBehaviour
    {
        [field: Header("自身組件")]
        [field: SerializeField] private SpriteRenderer spr;
        [field: SerializeField] private BoxCollider2D col;
        
        // ================================
        
        [field: Header("光暈組件")]
        [field: SerializeField] private SpriteRenderer glowRenderer;
        
        // ================================
        
        [field: Header("閃爍設定")]
        [field: Tooltip("光暈的閃爍速度")]
        [field: SerializeField] private float flickerSpeed = 6;
        
        [field: Tooltip("光暈透明度的變化幅度")]
        [field: Range(0, 1)]
        [field: SerializeField] private float flickerAlpha = .3f;
        
        [field: Tooltip("光暈大小的變化幅度")]
        [field: Range(0, 1)]
        [field: SerializeField] private float flickerScale = .08f;
        
        [field: Tooltip("光暈的基本透明度")]
        [field: SerializeField] private float glowAlpha = .5f;
        
        // ================================

        public Vector2Int Origin { get; private set; }
        public WorldObjectConfig Config { get; private set; }
        
        // ================================

        private Sprite[] frames;
        private float frameRate;
        private float timeOffset;
        private float baseGlowScale;
        private Color glowColor;
        
        // ================================

        private void Update()
        {
            var time = Time.time + timeOffset;
            
            #region 播放動畫
                if (frames is { Length: > 1 })
                {
                    var index = (int)(time * frameRate) % frames.Length;
                    spr.sprite = frames[index];
                }
            #endregion

            #region 光暈閃爍
                if (glowRenderer.gameObject.activeSelf)
                {
                    var noise = Mathf.PerlinNoise(time * flickerSpeed, timeOffset) * 2 - 1;
                    
                    glowRenderer.transform.localScale = Vector3.one * (baseGlowScale * (1 + noise * flickerScale));

                    var color = glowColor;
                    color.a *= 1 + noise * flickerAlpha;
                    glowRenderer.color = color;
                }
            #endregion
        }

        // ================================

        /// <summary>
        /// 用於設定物件的外觀、碰撞範圍、光暈
        /// </summary>
        /// <param name="origin"> 物件左下角的格子 </param>
        /// <param name="config"> 物件的設定 </param>
        public void Setup(Vector2Int origin, WorldObjectConfig config)
        {
            Origin = origin;
            Config = config;
            
            transform.position = new Vector3(origin.x, origin.y, 0);

            spr.sprite = config.Sprite;

            col.size = config.Size;
            col.offset = (Vector2)config.Size / 2;
            
            #region 動畫
                var animation = config.AnimationProfile;
                frames = animation ? animation.Frames : null;
                frameRate = animation ? animation.FrameRate : 0;
                timeOffset = Random.Range(0f, 100f);

                if (frames is { Length: > 0 })
                    spr.sprite = frames[0];
            #endregion

            #region 光暈
                if (config.LightProfile)
                {
                    glowRenderer.gameObject.SetActive(config.LightProfile.EmitsLight);

                    if (config.LightProfile.EmitsLight)
                    {
                        Color color = config.LightProfile.LightColor;
                        glowColor = new Color(color.r, color.g, color.b, glowAlpha);
                        baseGlowScale = config.LightProfile.GlowScale;
                        glowRenderer.transform.localPosition = (Vector2)config.LightProfile.LightOffset + Vector2.one * .5f;
                    }
                }
                else
                {
                    glowRenderer.gameObject.SetActive(false);
                }
            #endregion
        }
    }
}