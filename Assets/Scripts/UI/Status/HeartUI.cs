using UnityEngine;
using UnityEngine.UI;

namespace UI.Status
{
    public sealed class HeartUI : MonoBehaviour
    {
        [field: Header("圖片設定")]
        [field: Tooltip("滿血的愛心圖片")]
        [field: SerializeField] private Image fillImage;
        
        // ================================

        /// <summary>
        /// 設定這顆愛心的填滿程度
        /// </summary>
        /// <param name="amount"></param>
        public void SetFill(float amount)
        {
            fillImage.fillAmount = Mathf.Clamp01(amount);
        }
    }
}