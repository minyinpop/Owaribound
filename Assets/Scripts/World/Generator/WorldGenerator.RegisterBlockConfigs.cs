using World.Configs.Blocks;

namespace World.Generator
{
    public sealed partial class WorldGenerator
    {
        private void RegisterBlockConfigs()
        {
            worldSystem.BlockConfigs.Clear();
            worldSystem.WallConfigs.Clear();

            Register(worldSystem.WorldConfig.Grass);
            Register(worldSystem.WorldConfig.Dirt);
            Register(worldSystem.WorldConfig.Stone);
            foreach (var ore in worldSystem.WorldConfig.Ores)
                Register(ore);
        }

        private void Register(BlockConfig blockConfig)
        {
            // 用索引子 [] 而不是 Add，重複登記時會覆蓋，不會報錯
            worldSystem.BlockConfigs[blockConfig.BlockType] = blockConfig;
            worldSystem.WallConfigs[blockConfig.WallType]   = blockConfig;
        }
    }
}