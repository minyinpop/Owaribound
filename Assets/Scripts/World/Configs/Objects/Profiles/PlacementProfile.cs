using UnityEngine;

namespace World.Configs.Objects.Profiles
{
    [CreateAssetMenu(menuName = "Owaribound/World/Object/Profiles/Placement Profile", fileName = "New Placement Profile")]
    public sealed class PlacementProfile : ScriptableObject
    {
        [field: Tooltip("這個物件是否可以放置在地板上")]
        [field: SerializeField] private bool canPlaceOnGround = true;
                                public bool CanPlaceOnGround => canPlaceOnGround;

        [field: Tooltip("這個物件是否可以放置在牆壁上")]
        [field: SerializeField] private bool canAttachToWall;
                                public bool CanAttachToWall => canAttachToWall;
    }
}