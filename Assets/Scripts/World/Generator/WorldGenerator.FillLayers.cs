using UnityEngine;
using World.Data;

namespace World.Generator
{
    public sealed partial class WorldGenerator
    {
        private void FillLayers(System.Random random)
        {
            var offset = (float)(random.NextDouble() * 10000);

            for (var x = 0; x < worldSystem.WorldConfig.Width; x++)
            {
                var noise = Mathf.PerlinNoise(offset + x * worldSystem.WorldConfig.DirtFrequency, 0);
                var dirtDepth = Mathf.RoundToInt(Mathf.Lerp(worldSystem.WorldConfig.DirtDepthRange.x,
                                                                 worldSystem.WorldConfig.DirtDepthRange.y, noise));
                
                for (var y = 0; y < worldSystem.WorldData.Surface[x]; y++)
                {
                    var depth = worldSystem.WorldData.Surface[x] - 1 - y;
                    var isSoil = depth < dirtDepth;
                    
                    worldSystem.WorldData.Blocks[x, y] = isSoil ? BlockType.Dirt : BlockType.Stone;
                    if (depth == 0)
                    {
                        worldSystem.WorldData.Walls[x, y] = WallType.Grass;
                    }
                    else
                    {
                        if (isSoil)
                            worldSystem.WorldData.Walls[x, y] = WallType.Dirt;
                        else
                            worldSystem.WorldData.Walls[x, y] = WallType.Stone;
                    }
                }
            }
        }
    }
}