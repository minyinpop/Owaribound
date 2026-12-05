using System.Collections.Generic;

namespace World.Data
{
    public sealed class WorldData
    {
        /// <summary>
        /// 這個世界的總寬度
        /// </summary>
        public int Width { get; }
        
        /// <summary>
        /// 這個世界的總高度
        /// </summary>
        public int Height { get; }
        
        /// <summary>
        /// 這個世界所用到的方塊資料
        /// </summary>
        public BlockType[,] Blocks { get; }
        
        /// <summary>
        /// 這個世界所用到的牆壁資料
        /// </summary>
        public WallType[,] Walls { get; }
        
        /// <summary>
        /// 這個世界所用到的樹資料
        /// </summary>
        public List<TreeData> Trees { get; } = new();
        
        /// <summary>
        /// 每一欄的地表高度
        /// </summary>
        public int[] Surface { get; }
        
        /// <summary>
        /// 這個世界所放置的物品資料
        /// </summary>
        public List<WorldObjectData> Objects { get; } = new();

        public WorldData(int width, int height)
        {
            Width = width;
            Height = height;
            Blocks = new BlockType[width, height];
            Walls = new WallType[width, height];
            Surface = new int[width];
        }

        public bool InBounds(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;

        public int DepthOf(int x, int y) => Surface[x] - 1 - y;   // 距離地表幾格
    }
}