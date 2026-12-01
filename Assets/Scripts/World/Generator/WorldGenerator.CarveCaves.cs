using UnityEngine;
using World.Data;

namespace World.Generator
{
    public sealed partial class WorldGenerator
    {
        private void CarveCaves(System.Random rng)
        {
            var offsetX = (float)(rng.NextDouble() * 10000);
            var offsetY = (float)(rng.NextDouble() * 10000);

            for (var x = 0; x < worldSystem.WorldConfig.Width; x++)
            for (var y = 0; y < worldSystem.WorldData.Surface[x]; y++)
            {
                var depth = worldSystem.WorldData.Surface[x] - 1 - y;
                if (depth < worldSystem.WorldConfig.CaveStartDepth)
                    continue; // 太靠近地表，不挖

                var noise = Mathf.PerlinNoise(offsetX + x * worldSystem.WorldConfig.CaveScale,
                    offsetY + y * worldSystem.WorldConfig.CaveScale);

                if (noise > worldSystem.WorldConfig.CaveThreshold)
                    worldSystem.WorldData.Blocks[x, y] = BlockType.Air;
            }
        }
    }
}