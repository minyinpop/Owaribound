using System.Collections.Generic;
using UnityEngine;

namespace World.Configs.Backgrounds
{
    [CreateAssetMenu(menuName = "Owaribound/World/Background/Background Config", fileName = "New Background Config")]
    public sealed class BackgroundConfig : ScriptableObject
    {
        [field: Tooltip("背景圖層，由遠到近排列")]
        [field: SerializeField] private List<BackgroundLayerData> layers = new();
                                public IReadOnlyList<BackgroundLayerData> Layers => layers;
    }

    [System.Serializable]
    public sealed class BackgroundLayerData
    {
        [field: Tooltip("圖層的圖片")]
        [field: SerializeField] private Sprite sprite;
                                public Sprite Sprite => sprite;

        [field: Tooltip("視差係數：1 = 完全跟著相機（看起來不動），0 = 固定在世界上")]
        [field: SerializeField] private Vector2 parallax = new(.8f, .8f);
                                public Vector2 Parallax => parallax;

        [field: Tooltip("圖層底部相對於地表基準線的高度（格）")]
        [field: SerializeField] private float offsetY;
                                public float OffsetY => offsetY;

        [field: Tooltip("自動往左右飄的速度（格 / 秒），雲可以用")]
        [field: SerializeField] private float scrollSpeed;
                                public float ScrollSpeed => scrollSpeed;
    }
}