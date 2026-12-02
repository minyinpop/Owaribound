using System.Collections.Generic;
using UnityEngine;
using World.Tree;

namespace World
{
    public sealed class WorldTreeSystem : MonoBehaviour
    {
        [field: Tooltip("樹的預置件")]
        [field: SerializeField] private TreeView treePrefab;
        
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
            foreach (var view in views.Values)
                Destroy(view.gameObject);
            views.Clear();

            var config = worldSystem.WorldConfig.Tree;

            foreach (var data in worldSystem.WorldData.Trees)
            {
                var trunk = config.Trunks[data.trunkIndex];
                var position = new Vector3(data.root.x +.5f, data.root.y, 0);
                var view = Instantiate(treePrefab, position, Quaternion.identity, transform);

                view.Setup(data.root, trunk, config.Canopies[data.canopyIndex], data.flip, data.height);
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
        /// <param name="amount"> 傷害量 </param>
        public void ApplyDamage(Vector2Int root, float amount)
        {
            damages.TryGetValue(root, out var damage);
            damage += amount;

            if (damage >= worldSystem.WorldConfig.Tree.MiningTime)
            {
                Fell(root);
                return;
            }

            damages[root] = damage;
        }

        /// <summary>
        /// 執行砍掉樹的方法
        /// </summary>
        /// <param name="root"> 樹根部的位置 </param>
        private void Fell(Vector2Int root)
        {
            var trees = worldSystem.WorldData.Trees;
            var index = trees.FindIndex(t => t.root == root);
            if (index < 0) return;

            var data = trees[index];
            var config = worldSystem.WorldConfig.Tree;
            var trunk = config.Trunks[data.trunkIndex];

            # region 移除資料
                trees.RemoveAt(index);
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
                var range = config.DropAmountRange;
                var amount = Random.Range(range.x, range.y + 1);
                var dropPosition = new Vector3(root.x + .5f, root.y + .5f, 0);
                worldSystem.WorldItemDropSystem.Spawn(config.DropItem, amount, dropPosition);
            #endregion
        }
    }
}