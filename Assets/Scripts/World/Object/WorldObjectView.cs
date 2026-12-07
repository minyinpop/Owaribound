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
        }
    }
}