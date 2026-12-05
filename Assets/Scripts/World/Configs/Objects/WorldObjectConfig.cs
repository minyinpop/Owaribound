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
        [field: Tooltip("這個家具是否需要地板的支撐")]
        [field: SerializeField] private bool requiresGround = true;
                                public bool RequiresGround => requiresGround;
                                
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
    }
}