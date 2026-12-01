using UnityEngine;

namespace World.Generator
{
    public sealed partial class WorldGenerator
    {
        private void GenerateSurface(System.Random rng)
        {
            var offset = (float)(rng.NextDouble() * 10000);

            for (var x = 0; x < worldSystem.WorldConfig.Width; x++)
            {
                var big   = Mathf.PerlinNoise(offset + x * worldSystem.WorldConfig.Frequency, 0f);
                var small = Mathf.PerlinNoise(offset + x * worldSystem.WorldConfig.Frequency * 4f, 100f);
                var noise = big * .8f + small * .2f;

                // 離中間越近，起伏越小
                var dist = Mathf.Abs(x - worldSystem.WorldConfig.Width / 2);
                var t = Mathf.InverseLerp(worldSystem.WorldConfig.SpawnFlatRadius,
                    worldSystem.WorldConfig.SpawnFlatRadius + worldSystem.WorldConfig.SpawnBlendWidth, dist);
                var amp = worldSystem.WorldConfig.Amplitude * Mathf.Lerp(worldSystem.WorldConfig.SpawnFlatness, 1f, t);

                var h = worldSystem.WorldConfig.BaseHeight + Mathf.RoundToInt((noise * 2f - 1f) * amp);
                worldSystem.WorldData.Surface[x] = Mathf.Clamp(h, 1, worldSystem.WorldConfig.Height - 1);
            }
        }
    }
}