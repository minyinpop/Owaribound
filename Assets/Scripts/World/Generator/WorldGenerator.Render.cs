using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace World.Generator
{
    public sealed partial class WorldGenerator
    {
        private void Render()
        {
            var w = worldSystem.WorldConfig.Width;
            var h = worldSystem.WorldConfig.Height;
            var blockTiles = new TileBase[w * h];
            var wallTiles  = new TileBase[w * h];

            for (var x = 0; x < w; x++)
            for (var y = 0; y < h; y++)
            {
                blockTiles[x + y * w] = worldSystem.BlockConfigs.GetValueOrDefault(worldSystem.WorldData.Blocks[x, y])?.BlockTile;
                wallTiles[x + y * w]  = worldSystem.WallConfigs.GetValueOrDefault(worldSystem.WorldData.Walls[x, y])?.WallTile;
            }

            var bounds = new BoundsInt(0, 0, 0, w, h, 1);

            worldSystem.BlockTilemap.ClearAllTiles();
            worldSystem.BlockTilemap.SetTilesBlock(bounds, blockTiles);

            worldSystem.WallTilemap.ClearAllTiles();
            worldSystem.WallTilemap.SetTilesBlock(bounds, wallTiles);
        }
    }
}