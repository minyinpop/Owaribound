using Item.Configs;
using UnityEngine;

namespace World.Configs.Trees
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
        [field: Tooltip("每 1 格樹幹掉落的數量範圍")]
        [field: SerializeField] private Vector2Int dropPerHeight = new(5, 10);
                                public Vector2Int DropPerHeight => dropPerHeight;

        /// <summary>
        /// 依照所砍到的格數，下去獲得每格所掉落物品的數量
        /// </summary>
        /// <param name="removedHeight"> 砍掉的格數 </param>
        /// <returns> 回傳掉落的數量 </returns>
        public int RollDropAmount(int removedHeight)
        {
            var total = 0;
            for (var i = 0; i < removedHeight; i++)
                total += Random.Range(dropPerHeight.x, dropPerHeight.y + 1);
            return total;
        }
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
        public const float TrunkHalfWidth = .8f;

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