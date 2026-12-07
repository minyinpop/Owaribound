using System.Collections.Generic;
using UnityEngine;
using World.Configs.Blocks;
using World.Configs.Objects;
using World.Data;
using World.Object;

namespace World
{
    public sealed class WorldObjectSystem : MonoBehaviour
    {
        [field: Tooltip("物件的預置件")]
        [field: SerializeField] private WorldObjectView viewPrefab;
        
        [field: Tooltip("所有物件的設定，存檔時會用來索引紀錄")]
        [field: SerializeField] private List<WorldObjectConfig> configs = new ();
        
        [field: Tooltip("會擋住物件放置的圖層")]
        [field: SerializeField] private LayerMask blockingLayer;

        private WorldSystem worldSystem;
        private readonly Dictionary<Vector2Int, WorldObjectView> views = new();
        private readonly Dictionary<Vector2Int, Vector2Int> cellToOrigin = new();
        private readonly Dictionary<Vector2Int, float> damages = new();
        
        // ================================

        private void Awake()
        {
            worldSystem = GetComponent<WorldSystem>();
        }

        private void Start()
        {
            worldSystem.OnBlockBroken += HandleBlockBroken;
            worldSystem.OnWallBroken += HandleWallBroken;
        }

        private void OnDestroy()
        {
            if (worldSystem)
            {
                worldSystem.OnBlockBroken -= HandleBlockBroken;
                worldSystem.OnWallBroken -= HandleWallBroken;
            }
        }
        
        // ================================

        /// <summary>
        /// 用於嘗試放置物件
        /// </summary>
        /// <param name="cell"> 游標所指到的格子 </param>
        /// <param name="config"> 要被放置的物件的資料 </param>
        /// <returns> 回傳是否放置成功 </returns>
        public bool TryPlace(Vector3Int cell, WorldObjectConfig config)
        {
            var index = configs.IndexOf(config);
            if (index < 0) return false;

            var origin = new Vector2Int(cell.x, cell.y);
            if (!CanPlace(origin, config)) return false;

            var data = new WorldObjectData
            {
                origin = origin,
                configIndex = index
            };
            worldSystem.WorldData.Objects.Add(data);
            Spawn(data);
            return true;
        }
        
        /// <summary>
        /// 用於檢查這一格是否有物件
        /// </summary>
        /// <param name="cell"> 要檢查的格子 </param>
        /// <param name="origin"> 回傳物件左下的格子 </param>
        /// <returns> 是否有物件 </returns>
        public bool TryGetObject(Vector3Int cell, out Vector2Int origin)
        {
            return cellToOrigin.TryGetValue((Vector2Int)cell, out origin);
        }

        /// <summary>
        /// 用於計算挖掘物件的方法
        /// </summary>
        /// <param name="origin"> 物件左下角的格子 </param>
        /// <param name="amount"> 挖掘時長 </param>
        public void ApplyDamage(Vector2Int origin, float amount)
        {
            if (!TryGetData(origin, out _, out _, out var config)) return;
            
            damages.TryGetValue(origin, out var damage);
            damage += amount;

            if (damage >= config.MiningTime)
            {
                Remove(origin);
                return;
            }

            damages[origin] = damage;
        }
        
        // ================================

        /// <summary>
        /// 用於偵測是否有條件可以擺下這個物件
        /// </summary>
        /// <param name="origin"> 物件每一格的位置 </param>
        /// <param name="config"> 要被放置的物件的資料 </param>
        /// <returns> 回傳是否可以放置 </returns>
        private bool CanPlace(Vector2Int origin, WorldObjectConfig config)
        {
            var data = worldSystem.WorldData;
            
            #region 物件占用到的每一格都要是空的
                for (var x = 0; x < config.Size.x; x++)
                for (var y = 0; y < config.Size.y; y++)
                {
                    var cx = origin.x + x;
                    var cy = origin.y + y;
                    if (!data.InBounds(cx, cy)) return false;
                    if (data.Blocks[cx, cy] != BlockType.Air) return false;
                }
            #endregion
            
            #region 檢查物件的支撐屬性
                if (!HasSupport(origin, config)) return false;
            #endregion

            #region 不能跟樹或是其它物件重疊
                var center = (Vector2)origin + (Vector2)config.Size / 2;
                var boxSize = (Vector2)config.Size - Vector2.one * .1f;
                if (Physics2D.OverlapBox(center, boxSize, 0, blockingLayer)) return false;
            #endregion

            return true;
        }

        /// <summary>
        /// 用於檢查這個物件是否需要支撐
        /// </summary>
        /// <param name="origin"> 放置物件的原點 </param>
        /// <param name="config"> 物件的設定 </param>
        /// <returns> 返回是否需要支撐 </returns>
        private bool HasSupport(Vector2Int origin, WorldObjectConfig config)
        {
            if (!config.CanPlaceOnGround && !config.CanAttachToWall) return true;
            if (config.CanPlaceOnGround && HasGround(origin, config.Size)) return true;
            if (config.CanAttachToWall && HasWall(origin, config.Size)) return true;
            return false;
        }

        /// <summary>
        /// 用於檢查物件的最底下是否都是可提供支撐的方塊
        /// </summary>
        /// <param name="origin"> 放置物件的原點 </param>
        /// <param name="size"> 物件的大小 </param>
        /// <returns> 返回是否都是可提供支撐的方塊 </returns>
        private bool HasGround(Vector2Int origin, Vector2Int size)
        {
            var data = worldSystem.WorldData;

            for (var x = 0; x < size.x; x++)
            {
                var cx = origin.x + x;
                var cy = origin.y - 1;
                if (!data.InBounds(cx, cy)) return false;
                if (data.Blocks[cx, cy] == BlockType.Air) return false;
            }

            return true;
        }

        /// <summary>
        /// 用於檢查物件的後面是否都是可提供支撐的背景牆
        /// </summary>
        /// <param name="origin"> 放置物件的原點 </param>
        /// <param name="size"> 物件的大小 </param>
        /// <returns> 返回是否都是可提供支撐的背景牆 </returns>
        private bool HasWall(Vector2Int origin, Vector2Int size)
        {
            var data = worldSystem.WorldData;
            
            foreach (var cell in GetCells(origin, size))
                if (data.Walls[cell.x, cell.y] == WallType.Air)
                    return false;

            return true;
        }

        /// <summary>
        /// 用於生成物件的方法
        /// </summary>
        /// <param name="data"> 物件的資料 </param>
        private void Spawn(WorldObjectData data)
        {
            var config = configs[data.configIndex];
            var view = Instantiate(viewPrefab, transform);
            view.Setup(data.origin, config);
            views.Add(data.origin, view);

            foreach (var cell in GetCells(data.origin, config.Size))
                cellToOrigin[cell] = data.origin;
            
            if (config.EmitsLight)
                worldSystem.WorldLightSystem.AddSource(data.origin + config.LightOffset, config.LightColor);
        }

        /// <summary>
        /// 用於檢查游標所指到的位置是否可以放置物件
        /// </summary>
        /// <param name="cell"> 游標指到的位置 </param>
        /// <param name="config"> 要被放置的物件的資料 </param>
        /// <returns> 回傳是否可以放置 </returns>
        public bool CanPlace(Vector3Int cell, WorldObjectConfig config)
        {
            if (configs.IndexOf(config) < 0) return false;
            return CanPlace(new Vector2Int(cell.x, cell.y), config);
        }

        // ================================

        /// <summary>
        /// 用於偵測是否有條件可以擺下這個物件
        /// </summary>
        /// <param name="origin"> 物件每一格的位置 </param>
        /// <param name="config"> 要被放置的物件的資料 </param>
        /// <returns> 回傳是否可以放置 </returns>
        private bool CanPlace(Vector2Int origin, WorldObjectConfig config)
        {
            var data = worldSystem.WorldData;
            
            #region 物件占用到的每一格都要是空的
                for (var x = 0; x < config.Size.x; x++)
                for (var y = 0; y < config.Size.y; y++)
                {
                    var cx = origin.x + x;
                    var cy = origin.y + y;
                    if (!data.InBounds(cx, cy)) return false;
                    if (data.Blocks[cx, cy] != BlockType.Air) return false;
                }
            #endregion
            
            #region 檢查物件的支撐屬性
                if (!HasSupport(origin, config)) return false;
            #endregion

            #region 不能跟樹或是其它物件重疊
                var center = (Vector2)origin + (Vector2)config.Size / 2;
                var boxSize = (Vector2)config.Size - Vector2.one * .1f;
                if (Physics2D.OverlapBox(center, boxSize, 0, blockingLayer)) return false;
            #endregion

            return true;
        }

        /// <summary>
        /// 用於檢查這個物件是否需要支撐
        /// </summary>
        /// <param name="origin"> 放置物件的原點 </param>
        /// <param name="config"> 物件的設定 </param>
        /// <returns> 返回是否需要支撐 </returns>
        private bool HasSupport(Vector2Int origin, WorldObjectConfig config)
        {
            if (!config.CanPlaceOnGround && !config.CanAttachToWall) return true;
            if (config.CanPlaceOnGround && HasGround(origin, config.Size)) return true;
            if (config.CanAttachToWall && HasWall(origin, config.Size)) return true;
            return false;
        }

        /// <summary>
        /// 用於檢查物件的最底下是否都是可提供支撐的方塊
        /// </summary>
        /// <param name="origin"> 放置物件的原點 </param>
        /// <param name="size"> 物件的大小 </param>
        /// <returns> 返回是否都是可提供支撐的方塊 </returns>
        private bool HasGround(Vector2Int origin, Vector2Int size)
        {
            var data = worldSystem.WorldData;

            for (var x = 0; x < size.x; x++)
            {
                var cx = origin.x + x;
                var cy = origin.y - 1;
                if (!data.InBounds(cx, cy)) return false;
                if (data.Blocks[cx, cy] == BlockType.Air) return false;
            }

            return true;
        }

        /// <summary>
        /// 用於檢查物件的後面是否都是可提供支撐的背景牆
        /// </summary>
        /// <param name="origin"> 放置物件的原點 </param>
        /// <param name="size"> 物件的大小 </param>
        /// <returns> 返回是否都是可提供支撐的背景牆 </returns>
        private bool HasWall(Vector2Int origin, Vector2Int size)
        {
            var data = worldSystem.WorldData;
            
            foreach (var cell in GetCells(origin, size))
                if (data.Walls[cell.x, cell.y] == WallType.Air)
                    return false;

            return true;
        }

        /// <summary>
        /// 用於生成物件的方法
        /// </summary>
        /// <param name="data"> 物件的資料 </param>
        private void Spawn(WorldObjectData data)
        {
            var config = configs[data.configIndex];
            var view = Instantiate(viewPrefab, transform);
            view.Setup(data.origin, config);
            views.Add(data.origin, view);

            foreach (var cell in GetCells(data.origin, config.Size))
                cellToOrigin[cell] = data.origin;
            
            if (config.EmitsLight)
                worldSystem.WorldLightSystem.AddSource(data.origin + config.LightOffset, config.LightColor);
        }

        /// <summary>
        /// 用於移除物件，並在物件的中心點生成掉落物
        /// </summary>
        /// <param name="origin"> 物件的左下角格子位置 </param>
        private void Remove(Vector2Int origin)
        {
            if (!TryGetData(origin, out var index, out var data, out var config)) return;
            
            #region 移除資料
                worldSystem.WorldData.Objects.RemoveAt(index);
                damages.Remove(origin);
                
                foreach (var cell in GetCells(origin, config.Size))
                    cellToOrigin.Remove(cell);
            #endregion
            
            #region 移除外觀
                if (views.Remove(origin, out var view))
                    Destroy(view.gameObject);
            #endregion
            
            #region 生成掉落物
                if (config.DropItem)
                {
                    var center = (Vector2)origin + (Vector2)config.Size / 2;
                    worldSystem.WorldItemDropSystem.Spawn(config.DropItem, 1, center);
                }
            #endregion
            
            #region 移除光源
                if (config.EmitsLight)
                    worldSystem.WorldLightSystem.RemoveSource(origin + config.LightOffset);
            #endregion
        }

        /// <summary>
        /// 用於方塊被挖掉時，讓依賴這格地板的物件跟著掉落
        /// </summary>
        /// <param name="cell"> 被挖掉的方塊位置 </param>
        /// <param name="blockConfig"> 被挖掉的方塊設定 </param>
        private void HandleBlockBroken(Vector3Int cell, BlockConfig blockConfig)
        {
            var above = cell + Vector3Int.up;
            
            if (!TryGetObject(above, out var origin)) return;
            if (origin.y != above.y) return;

            if (!TryGetData(origin, out _, out _, out var config)) return;
            if (HasSupport(origin, config)) return;

            Remove(origin);
        }

        /// <summary>
        /// 用於背景牆被挖掉時，讓依賴這格地板的物件跟著掉落
        /// </summary>
        /// <param name="cell"> 被挖掉的背景牆位置 </param>
        /// <param name="blockConfig"> 被挖掉的背景牆設定 </param>
        private void HandleWallBroken(Vector3Int cell, BlockConfig blockConfig)
        {
            if (!TryGetObject(cell, out var origin)) return;
            if (!TryGetData(origin, out _, out _, out var config)) return;
            if (HasSupport(origin, config)) return;
            
            Remove(origin);
        }

        /// <summary>
        /// 用於找尋這個物件的資料
        /// </summary>
        /// <param name="origin"> 用來找尋的格子 </param>
        /// <param name="index"> 輸出這個物件在 WorldObjectData 裡的索引 </param>
        /// <param name="data"> 輸出這個物件的參數 </param>
        /// <param name="config"> 輸出這個物件的資料 </param>
        /// <returns> 回傳是否獲取物件 </returns>
        private bool TryGetData(Vector2Int origin, out int index, out WorldObjectData data, out WorldObjectConfig config)
        {
            var objects = worldSystem.WorldData.Objects;
            index = objects.FindIndex(o => o.origin == origin);

            if (index < 0)
            {
                data = default;
                config = null;
                return false;
            }

            data = objects[index];
            config = configs[data.configIndex];
            return true;
        }

        /// <summary>
        /// 用於列出物件所占用的格子
        /// </summary>
        /// <param name="origin"> 該物件的左下角位置 </param>
        /// <param name="size"> 該物件的大小 </param>
        /// <returns> 回傳這個物件所占的格數 </returns>
        private static IEnumerable<Vector2Int> GetCells(Vector2Int origin, Vector2Int size)
        {
            for (var x = 0; x < size.x; x++)
            for (var y = 0; y < size.y; y++)
                yield return new Vector2Int(origin.x + x, origin.y + y);
        }
    }
}