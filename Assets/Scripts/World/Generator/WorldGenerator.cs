using UnityEngine;

namespace World.Generator
{
    [RequireComponent(typeof(WorldSystem))]
    public sealed partial class WorldGenerator : MonoBehaviour
    {
        private WorldSystem worldSystem;

        private void Awake()
        {
            worldSystem = GetComponent<WorldSystem>();
        }

        public void Generator()
        {
            RegisterBlockConfigs();
            
            GenerateSurface(new System.Random(worldSystem.WorldSeed));
            
            FillLayers(new System.Random(worldSystem.WorldSeed + 4));
            
            CarveCaves(new System.Random(worldSystem.WorldSeed + 1));
            
            CarveCaveEntrances(new System.Random(worldSystem.WorldSeed + 2));
            
            GrowGrass();
            
            PlaceOres(new System.Random(worldSystem.WorldSeed + 3));
            
            PlaceTrees(new System.Random(worldSystem.WorldSeed + 5));

            Render();
            
            worldSystem.WorldTreeSystem.SpawnAll();
            
            worldSystem.WorldLightSystem.CalculateAll();
            
            var spawnX = worldSystem.WorldConfig.Width / 2;
            SpawnPlayer(spawnX);

            worldSystem.WorldBackgroundSystem.Build(worldSystem.WorldData.Surface[spawnX]);
        }
    }
}