using System;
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
        /// 
        /// </summary>
        /// <param name="changed"></param>
        /// <returns></returns>
        public RectInt Recalculate(Vector2Int changed)
        {
            var radius = maxLight / airFalloff + 1;
            
            #region 往下找陽光光照住可能延伸到的最低點
                var bottom = changed.y;
                while (bottom - 1 >= 0 && IsOpenSky(changed.x, bottom - 1))
                    bottom--;
            #endregion

            var xMin = Mathf.Max(0, changed.x - radius);
            var xMax = Mathf.Min(data.Width - 1, changed.x + radius);
            var yMin = Mathf.Max(0, bottom - radius);
            var yMax = Mathf.Min(data.Height - 1, changed.y + radius);
            
            #region 清空範圍內的亮度
                for (var x = xMin; x <= xMax; x++)
                for (var y = yMin; y <= yMax; y++)
                    Levels[x, y] = 0;

                queue.Clear();
            #endregion
            
            #region 範圍內的露天格子重新照上陽光
                for (var x = xMin; x <= xMax; x++)
                for (var y = data.Height - 1; y >= yMin; y--)
                {
                    if (!IsOpenSky(x, y)) break;
                    if (y > yMax) continue;

                    Levels[x, y] = maxLight;
                    queue.Enqueue(new Vector2Int(x, y));
                }
            #endregion
            
            #region 外圍一圈的光當作外面流進來的來源
                for (var x = xMin - 1; x <= xMax + 1; x++)
                {
                    EnqueueIfLit(x, yMin - 1);
                    EnqueueIfLit(x, yMax + 1);
                }
                
                for (var y = xMin - 1; y <= xMax + 1; y++)
                {
                    EnqueueIfLit(xMin - 1, y);
                    EnqueueIfLit(xMax + 1, y);
                }
            #endregion

            Spread();

            return new RectInt(xMin, yMin, xMax - xMin + 1, yMax - yMin + 1);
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

        /// <summary>
        /// 如果這格有亮度，就加入倒擴散光亮的佇列
        /// </summary>
        /// <param name="x"> 要被判斷的格子的 X </param>
        /// <param name="y"> 要被判斷的格子的 Y </param>
        private void EnqueueIfLit(int x, int y)
        {
            if (!data.InBounds(x, y)) return;
            if (Levels[x, y] == 0) return;
            
            queue.Enqueue(new Vector2Int(x, y));
        }
    }
}