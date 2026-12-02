using UnityEngine;

namespace World.Data
{
    public struct TreeData
    {
        /// <summary>
        /// 樹根所在的格子
        /// </summary>
        public Vector2Int root;
        
        /// <summary>
        /// 樹幹貼圖的索引
        /// </summary>
        public int trunkIndex;
        
        /// <summary>
        /// 樹冠貼圖的索引
        /// </summary>
        public int canopyIndex;
        
        /// <summary>
        /// 是否有翻轉
        /// </summary>
        public bool flip;
        
        /// <summary>
        /// 樹的總高度
        /// </summary>
        public int height;

        /// <summary>
        /// 樹木在列表裡的索引
        /// </summary>
        public int speciesIndex;
    }
}