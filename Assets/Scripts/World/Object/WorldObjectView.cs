using UnityEngine;
using World.Configs.Objects;

namespace World.Object
{
    public sealed class WorldObjectView : MonoBehaviour
    {
        [field: Header("自身組件")]
        [field: SerializeField] private SpriteRenderer spr;
        [field: SerializeField] private BoxCollider2D col;

        public Vector2Int Origin { get; private set; }
        
        public WorldObjectConfig Config { get; private set; }

        /// <summary>
        /// 用於設定物件的外觀與碰撞範圍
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
        }
    }
}