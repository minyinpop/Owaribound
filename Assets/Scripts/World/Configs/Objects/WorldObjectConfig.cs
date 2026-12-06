using Craft.Configs.Stations;
using Item.Configs;
using UnityEngine;

namespace World.Configs.Objects
{
    [CreateAssetMenu(menuName = "Owaribound/World/Object/World Object Config", fileName = "New World Object Config")]
    public sealed class WorldObjectConfig : ScriptableObject
    {
        [field: Header("外觀設定")]
        [field: Tooltip("物件的圖片")]
        [field: SerializeField] private Sprite sprite;
                                public Sprite Sprite => sprite;
        
        [field: Tooltip("物件所佔用的格數（寬 x 高）")]
        [field: SerializeField] private Vector2Int size = new(3, 2);
                                public Vector2Int Size => size;
                                
        // ================================
        
        [field: Header("放置設定")]
        [field: Tooltip("這個物件是否可以放置在地板上")]
        [field: SerializeField] private bool canPlaceOnGround = true;
                                public bool CanPlaceOnGround => canPlaceOnGround;

        [field: Tooltip("這個物件是否可以放置在牆壁上")]
        [field: SerializeField] private bool canAttachToWall;
                                public bool CanAttachToWall => canAttachToWall;
                                
        // ================================
        
        [field: Header("挖掘設定")]
        [field: Tooltip("挖掉這個物件所需的時間（秒）")]
        [field: SerializeField] private float miningTime = 1;
                                public float MiningTime => miningTime;
                                
        [field: Tooltip("挖掉後掉落的物品")]
        [field: SerializeField] private ItemConfig dropItem;
                                public ItemConfig DropItem => dropItem;
                                
        // ================================
        
        [field: Header("工作站屬性")]
        [field: Tooltip("這個物件屬於哪一個工作站，空著代表不是工作站")]
        [field: SerializeField] private StationConfig station;
                                public StationConfig Station => station;
                                
        // ================================
        
        [field: Header("發光設定")]
        [field: Tooltip("物件發出光的顏色，顏色越暗亮度越低，黑色代表不發光")]
        [field: SerializeField] private Color32 lightColor = new(0, 0, 0, 255);
                                public Color32 LightColor => lightColor;
        
        [field: Tooltip("光源位在物件的哪一格（基準點為 (0, 0)）")]
        [field: SerializeField] private Vector2Int lightOffset;
                                public Vector2Int LightOffset => lightOffset;

        public bool EmitsLight => lightColor.r > 0 || lightColor.g > 0 || lightColor.b > 0;
    }
}