using UnityEngine;

namespace World.Configs.Objects.Profiles
{
    [CreateAssetMenu(menuName = "Owaribound/World/Object/Profiles/Animation Profile", fileName = "New Animation Profile")]
    public sealed class AnimationProfile : ScriptableObject
    {
        [field: Tooltip("物件的動畫影格")]
        [field: SerializeField] private Sprite[] frames;
                                public Sprite[] Frames => frames;
        
        [field: Tooltip("每秒播放幾格動畫")]
        [field: SerializeField] private float frameRate = 8;
                                public float FrameRate => frameRate;
    }
}