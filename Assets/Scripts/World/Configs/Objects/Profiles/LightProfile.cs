using UnityEngine;

namespace World.Configs.Objects.Profiles
{
    [CreateAssetMenu(menuName = "Owaribound/World/Object/Profiles/Light Profile", fileName = "New Light Profile")]
    public sealed class LightProfile : ScriptableObject
    {
        [field: Tooltip("光源位在物件的哪一格（基準點為 (0, 0)）")]
        [field: SerializeField] private Vector2Int lightOffset;
                                public Vector2Int LightOffset => lightOffset;
        
        [field: Tooltip("物件發出光的顏色，顏色越暗亮度越低，黑色代表不發光")]
        [field: SerializeField] private Color32 lightColor = new(0, 0, 0, 255);
                                public Color32 LightColor => lightColor;

        [field: Tooltip("光暈的大小倍率")]
        [field: SerializeField] private float glowScale = 1;
                                public float GlowScale => glowScale;

        public bool EmitsLight => lightColor.r > 0 || lightColor.g > 0 || lightColor.b > 0;
    }
}