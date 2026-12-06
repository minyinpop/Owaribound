using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using World.Data;

namespace World.Light
{
    public sealed class LightCalculator
    {
        /// <summary>
        /// 每一格的亮度（0 = 全黑，255 = 全亮）
        /// </summary>
        public byte[,] Levels { get; }

        private readonly WorldData data;
        private readonly byte maxLight;
        private readonly byte airFalloff;
        private readonly byte solidFalloff;
        private readonly Queue<Vector2Int> queue = new();

        public LightCalculator(WorldData data, byte maxLight, byte airFalloff, byte solidFalloff)
        {
            this.data = data;
            this.maxLight = maxLight;
            this.airFalloff = airFalloff;
            this.solidFalloff = solidFalloff;
            Levels = new byte[data.Width, data.Height];
        }

        /// <summary>
        /// 用於重新計算整個世界的光照
        /// </summary>
        public void CalculateAll()
        {
            Array.Clear(Levels, 0, Levels.Length);
            queue.Clear();
            
            // TODO 陽光的計算需要更改
            #region 陽光：從天空往下照，碰到方塊或背景牆就停止
                for (var x = 0; x < data.Width; x++)
                for (var y = data.Height - 1; y >= 0; y--)
                {
                    if (!IsOpenSky(x, y)) break;

                    Levels[x, y] = maxLight;
                    queue.Enqueue(new Vector2Int(x, y));
                }
            #endregion

            Spread();
        }

        /// <summary>
        /// 用於判斷這一格是否為露天（沒有方塊與背景牆）
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        private bool IsOpenSky(int x, int y)
        {
            return data.Blocks[x, y] == BlockType.Air && data.Walls[x, y] == WallType.Air;
        }

        /// <summary>
        /// 用預計算光的擴散，直到沒有格子可以變亮
        /// </summary>
        private void Spread()
        {
            while (queue.Count > 0)
            {
                var cell = queue.Dequeue();
                var level = Levels[cell.x, cell.y];

                TrySpread(cell.x + 1, cell.y, level);
                TrySpread(cell.x - 1, cell.y, level);
                TrySpread(cell.x, cell.y + 1, level);
                TrySpread(cell.x, cell.y - 1, level);
            }
        }

        /// <summary>
        /// 用於嘗試把光傳到這一格（比原本亮才會更新）
        /// </summary>
        /// <param name="x"> 要更新的 X 格 </param>
        /// <param name="y"> 要更新的 Y 格 </param>
        /// <param name="from"> 原本的亮度參數 </param>
        private void TrySpread(int x, int y, byte from)
        {
            if (!data.InBounds(x, y)) return;

            var falloff = data.Blocks[x, y] == BlockType.Air ? airFalloff : solidFalloff;
            if (from <= falloff) return;

            var next = (byte)(from - falloff);
            if (next <= Levels[x, y]) return;

            Levels[x, y] = next;
            queue.Enqueue(new Vector2Int(x, y));
        }
    }
}