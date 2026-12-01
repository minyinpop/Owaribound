using System.Collections.Generic;
using UnityEngine;
using World.Tree;

namespace World
{
    public sealed class WorldTreeSystem : MonoBehaviour
    {
        [field: Tooltip("樹的預置件")]
        [field: SerializeField] private TreeView treePrefab;
        
        private WorldSystem worldSystem;
        private readonly Dictionary<Vector2Int, TreeView> views = new();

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
                var position = new Vector3(data.root.x +.5f, data.root.y, 0);
                var view = Instantiate(treePrefab, position, Quaternion.identity, transform);

                view.Setup(config.Trunks[data.trunkIndex], config.Canopies[data.canopyIndex], data.flip, data.height);
                views.Add(data.root, view);
            }
        }
    }
}