using System.Collections.Generic;
using UnityEngine;

namespace Craft.Configs.Stations
{
    [CreateAssetMenu(menuName = "Owaribound/Craft/Station Config", fileName = "New Craft Config")]
    public sealed class StationConfig : ScriptableObject
    {
        [field: Tooltip("工作站的顯示名稱")]
        [field: SerializeField] private string displayName;
                                public string DisplayName => displayName;
        [field: Tooltip("這個工作站可以當成哪些工作站所使用")]
        [field: SerializeField] private List<StationConfig> includes = new();
                                public IReadOnlyList<StationConfig> Includes => includes;
    }
}