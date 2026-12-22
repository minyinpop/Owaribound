using Combat;
using UnityEngine;

namespace Enemy
{
    [RequireComponent(typeof(Health))]
    public sealed class EnemyHurtController : MonoBehaviour
    {
        [field: Header("擊退參數")]
        [field: Tooltip("被擊退時往上彈的速度")]
        [field: SerializeField] private float knockbackUp = 4;
        
        [field: Tooltip("擊退抗性，0 = 完全擊退，1 = 完全不會被擊退")]
        [field: Range(0, 1)]
        [field: SerializeField] private float knockbackResist;
        
        [field: Tooltip("被擊退後多久不能行動")]
        [field: SerializeField] private float stunDuration = .3f;
        
        // ================================
        
        [field: Header("受傷顯示參數")]
        [field: Tooltip("受傷時要變色的圖片")]
        [field: SerializeField] private SpriteRenderer[] renderers;
        
        [field: Tooltip("受傷時的顏色")]
        [field: SerializeField] private Color flashColor = new(1f, .35f, .35f);
        
        // ================================
    }
}