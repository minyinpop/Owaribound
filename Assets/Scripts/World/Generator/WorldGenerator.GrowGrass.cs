using World.Data;

namespace World.Generator
{
    public sealed partial class WorldGenerator
    {
        private void GrowGrass()
        {
            for (var x = 0; x < worldSystem.WorldConfig.Width; x++)
            for (var y = worldSystem.WorldData.Surface[x] - 1; y >= 0; y--)
            {
                var block = worldSystem.WorldData.Blocks[x, y];
                
                if (block == BlockType.Air) continue;

                if (block == BlockType.Dirt)
                    worldSystem.WorldData.Blocks[x, y] = BlockType.Grass;
                break;
            }
        }
    }
}