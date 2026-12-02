using UnityEngine;
using World.Data;

namespace World.Generator
{
    public sealed partial class WorldGenerator
    {
        /// <summary>
        /// 在地圖上找尋合法的位置並生成樹木
        /// </summary>
        /// <param name="random"> 隨機的位置 </param>
        private void PlaceTrees(System.Random random)
        {
            var config = worldSystem.WorldConfig;
            var collection = config.TreeCollection;
            
            if (collection == null) return;
            if (collection.Entries.Count == 0) return;

            var occupiedMaxX = float.MinValue;

            for (var x = 1; x < config.Width - 1; x++)
            {
                if (random.NextDouble() > config.TreeChance) continue;
                if (!TryGetGrassTop(x, out var groundY)) continue;

                var speciesIndex = collection.PickIndex(random);
                if (speciesIndex < 0) continue;

                var species = collection.GetTreeConfig(speciesIndex);
                var trunkIndex = random.Next(species.Trunks.Length);
                var trunk = species.Trunks[trunkIndex];
                
                if (!IsFlatGround(x, groundY, trunk.rootWidth)) continue;
                
                var flip = random.Next(2) == 1;

                var (min, max) = trunk.GetHorizontalRange(trunk.height, flip);
                var centerX = x + .5f;
                if (centerX + min <= occupiedMaxX) continue;
                
                worldSystem.WorldData.Trees.Add(new TreeData
                {
                    root = new Vector2Int(x, groundY + 1),
                    speciesIndex = speciesIndex,
                    trunkIndex = trunkIndex,
                    canopyIndex = random.Next(species.Canopies.Length),
                    flip = flip,
                    height = trunk.height
                });

                occupiedMaxX = Mathf.Max(occupiedMaxX, centerX + max);
            }
        }

        /// <summary>
        /// 找尋地表最上面草地的位置
        /// </summary>
        /// <param name="x"> 地圖的 X 軸 </param>
        /// <param name="y"> 當格的 Y 軸 </param>
        /// <returns> 回傳當格是否有草地 </returns>
        private bool TryGetGrassTop(int x, out int y)
        {
            for (y = worldSystem.WorldConfig.Height - 1; y >= 0; y--)
            {
                var block = worldSystem.WorldData.Blocks[x, y];
                if (block == BlockType.Air) continue;
                return block == BlockType.Grass;
            }

            return false;
        }

        /// <summary>
        /// 找尋當前的格子是否是方塊
        /// </summary>
        /// <param name="x"> 地圖的 X 軸 </param>
        /// <param name="y"> 地圖的 Y 軸 </param>
        /// <returns></returns>
        private bool IsSolid(int x, int y)
        {
            return worldSystem.WorldData.InBounds(x, y)
                && worldSystem.WorldData.Blocks[x, y] != BlockType.Air;
        }

        private bool IsFlatGround(int x, int groundY, int rootWidth)
        {
            var half = rootWidth / 2;
            for (var dx = -half; dx <= half; dx++)
            {
                if (!IsSolid(x + dx, groundY)) return false;
                if (IsSolid(x + dx, groundY + 1)) return false;
            }

            return true;
        }
    }
}