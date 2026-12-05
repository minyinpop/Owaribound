using System.Collections.Generic;
using UnityEngine;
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

        private void Awake()
        {
            worldSystem = GetComponent<WorldSystem>();
        }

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

            var origin = new Vector2Int(cell.x - (config.Size.x - 1) / 2, cell.y);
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
            
            #region 物件的最底下需要是地板，或是可以支撐的方塊
                if (config.RequiresGround)
                {
                    for (var x = 0; x < config.Size.x; x++)
                    {
                        var cx = origin.x + x;
                        var cy = origin.y - 1;
                        if (!data.InBounds(cx, cy)) return false;
                        if (data.Blocks[cx, cy] == BlockType.Air) return false;
                    }
                }
            #endregion

            #region 不能跟樹或是其它物件重疊
                var center = (Vector2)origin + (Vector2)config.Size / 2;
                var boxSize = (Vector2)config.Size - Vector2.one * .1f;
                if (Physics2D.OverlapBox(center, boxSize, 0, blockingLayer)) return false;
            #endregion

            return true;
        }

        /// <summary>
        /// 用於生成物件的方法
        /// </summary>
        /// <param name="data"> 物件的資料 </param>
        private void Spawn(WorldObjectData data)
        {
            var view = Instantiate(viewPrefab, transform);
            view.Setup(data.origin, configs[data.configIndex]);
            views.Add(data.origin, view);
        }
    }
}