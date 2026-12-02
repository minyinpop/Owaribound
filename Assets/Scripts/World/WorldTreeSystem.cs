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

        private void Awake()
        {
            worldSystem = GetComponent<WorldSystem>();
        }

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
    }
}