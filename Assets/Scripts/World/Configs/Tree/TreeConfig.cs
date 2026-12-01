using Item.Configs;
using UnityEngine;

namespace World.Configs.Tree
{
    [CreateAssetMenu(menuName = "Owaribound/World/Tree/Tree Configs", fileName = "New Tree Configs")]
    public sealed class TreeConfig : ScriptableObject
    {
        [field: Header("樹的外觀")]
        [field: SerializeField] private Trunk[] trunks;
                                public Trunk[] Trunks => trunks;
        [field: SerializeField] private Sprite[] canopies;
                                public Sprite[] Canopies => canopies;
                                
        // ================================
        
        [field: Header("破壞參數")]
        [field: Tooltip("砍倒樹需要花多少秒")]
        [field: SerializeField] private float miningTime = 3;
                                public float MiningTime => miningTime;

        // ================================
        
        [field: Header("掉落物")]
        [field: Tooltip("要掉落的物品資料")]
        [field: SerializeField] private ItemConfig dropItem;
                                public  ItemConfig DropItem => dropItem;
        [field: Tooltip("要掉落的物品會在多大的範圍內生成")]
        [field: SerializeField] private Vector2Int dropAmountRange = new(5, 10);
                                public Vector2Int DropAmountRange => dropAmountRange;
    }

    [System.Serializable]
    public struct Trunk
    {
        [field: Tooltip("樹幹的貼圖")]
        public Sprite sprite;
        
        [field: Min(1)]
        [field: Tooltip("樹幹總共幾格高")]
        public int height;

        [field: Min(1)]
        [field: Tooltip("樹根站幾格寬（限用奇數）")] public int rootWidth;
        
        [field: Tooltip("樹冠的連接位置")]
        public Vector2 canopyAnchor;
        
        [field: Tooltip("樹幹根部寬度的一半")]
        public const float TrunkHalfWidth = .4f;

        /// <summary>
        /// 從樹根中心獲取樹幹的左右範圍（單位：格）
        /// </summary>
        /// <param name="currentHeight"> 樹幹現在的寬度 </param>
        /// <param name="flip"> 是否有翻轉 </param>
        /// <returns></returns>
        public (float min, float max) GetHorizontalRange(int currentHeight, bool flip)
        {
            var t = (float)currentHeight / height;
            var topX = canopyAnchor.x * t * t;
            if (flip) topX = -topX;

            return (Mathf.Min(0, topX) - TrunkHalfWidth,
                    Mathf.Max(0, topX) + TrunkHalfWidth);
        }
    }
}