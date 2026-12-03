using System.Collections.Generic;
using UnityEngine;
using World.Configs.Tree;
using World.Data;
using World.Tree;

namespace World
{
    public sealed class WorldTreeSystem : MonoBehaviour
    {
        [field: Header("預置件")]
        [field: Tooltip("樹的預置件")]
        [field: SerializeField] private TreeView treePrefab;
        [field: Tooltip("倒下中的樹的預置件")]
        [field: SerializeField] private FallingTree fallingTreePrefab;
        
        // ================================
        
        [field: Tooltip("樹所在的圖層")]
        [field: SerializeField] private LayerMask treeLayer;
        
        private WorldSystem worldSystem;
        private readonly Dictionary<Vector2Int, TreeView> views = new();
        private readonly Dictionary<Vector2Int, Vector2Int> groundToRoot = new();
        private readonly Dictionary<Vector2Int, float> damages = new();

        private void Awake()
        {
            worldSystem = GetComponent<WorldSystem>();
        }

        /// <summary>
        /// 依照規則生成樹木
        /// </summary>
        public void SpawnAll()
        {
            var collection = worldSystem.WorldConfig.TreeCollection;

            foreach (var view in views.Values)
                Destroy(view.gameObject);
            
            views.Clear();
            groundToRoot.Clear();
            damages.Clear();

            foreach (var data in worldSystem.WorldData.Trees)
            {
                var species = collection.GetTreeConfig(data.speciesIndex);
                var trunk = species.Trunks[data.trunkIndex];
                var position = new Vector3(data.root.x + .5f, data.root.y, 0);
                var view = Instantiate(treePrefab, position, Quaternion.identity, transform);
                
                view.Setup(data.root, trunk, species.Canopies[data.canopyIndex], data.flip, data.height);
                views.Add(data.root, view);

                var half = trunk.rootWidth / 2;
                for (var dx = -half; dx <= half; dx++)
                    groundToRoot[new Vector2Int(data.root.x + dx, data.root.y - 1)] = data.root;
            }
        }

        /// <summary>
        /// 檢測這格是否為樹的偵測範圍
        /// </summary>
        /// <param name="worldPos"> 游標的世界座標 </param>
        /// <param name="cell"> 當前的格子位置 </param>
        /// <param name="root"> 返回樹根的位置 </param>
        /// <returns> 是否可以砍到樹 </returns>
        public bool TryGetTree(Vector2 worldPos, Vector3Int cell, out Vector2Int root)
        {
            var hit = Physics2D.OverlapPoint(worldPos, treeLayer);
            if (hit && hit.TryGetComponent<TreeView>(out var view))
            {
                root = view.Root;
                return true;
            }

            return groundToRoot.TryGetValue((Vector2Int)cell, out root);
        }

        /// <summary>
        /// 對樹造成傷害
        /// </summary>
        /// <param name="root"> 樹的根部的位置 </param>
        /// <param name="cellY"> 砍的是樹的第幾格 Y </param>
        /// <param name="amount"> 傷害量 </param>
        public void ApplyDamage(Vector2Int root, int cellY, float playerX, float amount)
        {
            if (!TryGetData(root, out _, out _, out var species)) return;
            
            damages.TryGetValue(root, out var damage);
            damage += amount;

            if (damage >= species.MiningTime)
            {
                Cut(root, cellY, playerX);
                return;
            }

            damages[root] = damage;

            if (views.TryGetValue(root, out var view))
                view.Hit(damage / species.MiningTime);
        }

        /// <summary>
        /// 從點擊的那一格開始往上砍斷，剩下的留作樹樁
        /// </summary>
        /// <param name="root"> 樹的根部位置 </param>
        /// <param name="cellY"> 玩家砍到的位置 </param>
        /// <param name="playerX"> 玩家的 X 座標 </param>
        private void Cut(Vector2Int root, int cellY, float playerX)
        {
            if (!TryGetData(root, out var index, out var data, out var species)) return;

            var trunk = species.Trunks[data.trunkIndex];
            var keep = Mathf.Clamp(cellY - root.y, 0, data.height - 1);
            var removed = data.height - keep;
            var hasCanopy = data.height >= trunk.height;
            var direction = root.x + .5f >= playerX ? 1 : -1;
            
            #region 生成倒下的樹
                var pivot = new Vector3(root.x + .5f, root.y + keep, 0);
                var falling = Instantiate(fallingTreePrefab, pivot, Quaternion.identity, transform);
                falling.Setup(trunk, species.Canopies[data.canopyIndex], hasCanopy, data.flip, keep, removed, direction, species, worldSystem.WorldItemDropSystem);
            #endregion

            if (keep == 0)
            {
                Fell(root);
                return;
            }
            
            #region 更新資料
                data.height = keep;
                worldSystem.WorldData.Trees[index] = data;
                damages.Remove(root);
            #endregion
            
            #region 更新外觀
                views[root].Setup(root, trunk, species.Canopies[data.canopyIndex], data.flip, keep);
            #endregion
        }

        /// <summary>
        /// 執行砍掉樹的方法
        /// </summary>
        /// <param name="root"> 樹根部的位置 </param>
        private void Fell(Vector2Int root)
        {
            if (!TryGetData(root, out var index, out var data, out var species)) return;

            var trunk = species.Trunks[data.trunkIndex];
            
            # region 移除資料
                worldSystem.WorldData.Trees.RemoveAt(index);
                damages.Remove(root);

                var half = trunk.rootWidth / 2;
                for (var dx = -half; dx <= half; dx++)
                    groundToRoot.Remove(new Vector2Int(root.x + dx, root.y - 1));
            #endregion

            #region 移除外觀
                if (views.Remove(root, out var view))
                    Destroy(view.gameObject);
            #endregion

            #region 生成樹木的掉落物
                var amount = species.RollDropAmount(data.height);
                var dropPosition = new Vector3(root.x + .5f, root.y + .5f, 0);
                worldSystem.WorldItemDropSystem.Spawn(species.DropItem, amount, dropPosition);
            #endregion
        }

        /// <summary>
        /// 用樹根找到這棵樹的資料
        /// </summary>
        /// <param name="root"> 要找尋的樹根 </param>
        /// <param name="index"> 在列表裡的索引 </param>
        /// <param name="data"> 樹木的資料 </param>
        /// <param name="species"> 樹木的類型 </param>
        /// <returns> 回傳是否獲取成功 </returns>
        private bool TryGetData(Vector2Int root, out int index, out TreeData data, out TreeConfig species)
        {
            var trees = worldSystem.WorldData.Trees;
            index = trees.FindIndex(t => t.root == root);

            if (index < 0)
            {
                data = default;
                species = null;
                return false;
            }

            data = trees[index];
            species = worldSystem.WorldConfig.TreeCollection.GetTreeConfig(data.speciesIndex);
            return true;
        }
    }
}