using System.Collections.Generic;
using UnityEngine;

namespace World.Configs.Trees
{
    [CreateAssetMenu(menuName = "Owaribound/World/Tree/Tree Collection Configs")]
    public sealed class TreeCollectionConfig : ScriptableObject
    {
        [field: Header("樹木列表")]
        [field: SerializeField] private List<TreeEntry> entries = new();
                                public List<TreeEntry> Entries => entries;

        /// <summary>
        /// 依照權重挑選一顆要生成的樹
        /// </summary>
        /// <param name="random"> 權重的參數 </param>
        /// <returns> 回傳樹木列表裡的索引 </returns>
        public int PickIndex(System.Random random)
        {
            var total = 0f;
            foreach (var entry in entries)
                total += entry.weight;
            if (total <= 0) return -1;

            var roll = random.NextDouble() * total;
            for (var i = 0; i < entries.Count; i++)
            {
                roll -= entries[i].weight;
                if (roll < 0) return i;
            }

            return entries.Count - 1;
        }

        /// <summary>
        /// 透過索引獲取樹木列表中的資料
        /// </summary>
        /// <param name="index"> 列表的索引 </param>
        /// <returns> 樹木的資料 </returns>
        public TreeConfig GetTreeConfig(int index)
        {
            return entries[index].tree;
        }
    }

    [System.Serializable]
    public struct TreeEntry
    {
        [field: Tooltip("樹木的資料")]
        public TreeConfig tree;
        
        [field: Tooltip("出現的權重（權重越大越容易出現）")]
        public float weight;
    }
}