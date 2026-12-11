using System;
using System.Collections.Generic;
using UnityEngine;
using World.Data;

namespace World.Light
{
    public sealed class LightCalculator
    {
        /// <summary>
        /// 每一格的光的顏色（使用 RGB 配色）
        /// </summary>
        public Color32[,] Colors { get; }

        private readonly WorldData data;
        private readonly byte maxLight;
        private readonly byte airFalloff;
        private readonly byte solidFalloff;
        private readonly Queue<Vector2Int> queue = new();
        private readonly Dictionary<Vector2Int, Color32> sources = new();

        public LightCalculator(WorldData data, byte maxLight, byte airFalloff, byte solidFalloff)
        {
            this.data = data;
            this.maxLight = maxLight;
            this.airFalloff = airFalloff;
            this.solidFalloff = solidFalloff;
            Colors = new Color32[data.Width, data.Height];
        }
        
        // ================================

        /// <summary>
        /// 用於重新計算整個世界的光照
        /// </summary>
        public void CalculateAll()
        {
            Array.Clear(Colors, 0, Colors.Length);
            queue.Clear();
            
            #region 陽光：從天空往下照，碰到方塊或背景牆就停止
                for (var x = 0; x < data.Width; x++)
                for (var y = data.Height - 1; y >= 0; y--)
                {
                    if (!IsOpenSky(x, y)) break;

                    Colors[x, y] = new Color32(0, 0, 0, maxLight);
                    queue.Enqueue(new Vector2Int(x, y));
                }
            #endregion
            
            #region 點光源
            foreach (var (cell, color) in sources)
                ApplySource(cell, color);
            #endregion

            Spread();
        }

        /// <summary>
        /// 用於重新計算一定範圍內的光照
        /// </summary>
        /// <param name="changed"> 要處裡的範圍 </param>
        /// <returns> 回傳新的光照參數 </returns>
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
                    Colors[x, y] = default;

                queue.Clear();
            #endregion
            
            #region 範圍內的露天格子重新照上陽光
                for (var x = xMin; x <= xMax; x++)
                for (var y = data.Height - 1; y >= yMin; y--)
                {
                    if (!IsOpenSky(x, y)) break;
                    if (y > yMax) continue;

                    Colors[x, y] = new Color32(0, 0, 0, maxLight);
                    queue.Enqueue(new Vector2Int(x, y));
                }
            #endregion
            
            #region 範圍內的點光源
                foreach (var (cell, color) in sources)
                {
                    if (cell.x < xMin || cell.x > xMax) continue;
                    if (cell.y < yMin || cell.y > yMax) continue;
                    
                    ApplySource(cell, color);
                }
            #endregion
            
            #region 外圍一圈的光當作外面流進來的來源
                for (var x = xMin - 1; x <= xMax + 1; x++)
                {
                    EnqueueIfLit(x, yMin - 1);
                    EnqueueIfLit(x, yMax + 1);
                }
                
                for (var y = yMin; y <= yMax; y++)
                {
                    EnqueueIfLit(xMin - 1, y);
                    EnqueueIfLit(xMax + 1, y);
                }
            #endregion

            Spread();

            return new RectInt(xMin, yMin, xMax - xMin + 1, yMax - yMin + 1);
        }

        /// <summary>
        /// 設定一個點光源（使用 Recalculate 做更新）
        /// </summary>
        /// <param name="cell"> 光源所在的格子 </param>
        /// <param name="color"> 光的顏色與強度 </param>
        public void SetSource(Vector2Int cell, Color32 color)
        {
            sources[cell] = color;
        }

        /// <summary>
        /// 移除一個點光源（使用 Recalculate 做更新）
        /// </summary>
        /// <param name="cell"> 光源所在的格子 </param>
        public void RemoveSource(Vector2Int cell)
        {
            sources.Remove(cell);
        }

        // ================================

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
                var color = Colors[cell.x, cell.y];

                TrySpread(cell.x + 1, cell.y, color);
                TrySpread(cell.x - 1, cell.y, color);
                TrySpread(cell.x, cell.y + 1, color);
                TrySpread(cell.x, cell.y - 1, color);
            }
        }

        /// <summary>
        /// 用於嘗試把光傳到這一格（比原本亮才會更新）
        /// </summary>
        /// <param name="x"> 要更新的 X 格 </param>
        /// <param name="y"> 要更新的 Y 格 </param>
        /// <param name="from"> 原本的亮度參數 </param>
        private void TrySpread(int x, int y, Color32 from)
        {
            if (!data.InBounds(x, y)) return;

            var falloff = data.Blocks[x, y] == BlockType.Air ? airFalloff : solidFalloff;
            var r = Fade(from.r, falloff);
            var g = Fade(from.g, falloff);
            var b = Fade(from.b, falloff);
            var a = Fade(from.a, falloff);

            var current = Colors[x, y];
            if (r <= current.r && g <= current.g && b <= current.b && a <= current.a) return;
            
            Colors[x, y] = new Color32(
                (byte)Mathf.Max(r, current.r),
                (byte)Mathf.Max(g, current.g),
                (byte)Mathf.Max(b, current.b),
                (byte)Mathf.Max(a, current.a));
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
            
            var c = Colors[x, y];
            if (c is { r: 0, g: 0, b: 0, a: 0 }) return;
            
            queue.Enqueue(new Vector2Int(x, y));
        }

        /// <summary>
        /// 用於計算這個通道的顏色
        /// </summary>
        /// <param name="value"> 當前通道的參數 </param>
        /// <param name="falloff"> 衰減的數值 </param>
        /// <returns> 回傳計算結果 </returns>
        private byte Fade(byte value, byte falloff)
        {
            return value > falloff ? (byte)(value - falloff) : (byte)0;
        }

        /// <summary>
        /// 把光源給套用到這一格，並加入到擴散的佇列
        /// </summary>
        /// <param name="cell"> 要被改動的格子 </param>
        /// <param name="color"> 該格子的光照顏色 </param>
        private void ApplySource(Vector2Int cell, Color32 color)
        {
            var current = Colors[cell.x, cell.y];
            Colors[cell.x, cell.y] = new Color32(
                (byte)Mathf.Max(color.r, current.r),
                (byte)Mathf.Max(color.g, current.g),
                (byte)Mathf.Max(color.b, current.b),
                current.a);
            queue.Enqueue(cell);
        }
    }
}