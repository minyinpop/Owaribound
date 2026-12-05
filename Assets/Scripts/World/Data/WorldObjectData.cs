using UnityEngine;

namespace World.Data
{
    public struct WorldObjectData
    {
        /// <summary>
        /// 物件左下角的格子
        /// </summary>
        public Vector2Int origin;

        /// <summary>
        /// 物件在 WorldObjectSystem 列表裡的索引
        /// </summary>
        public int configIndex;
    }
}