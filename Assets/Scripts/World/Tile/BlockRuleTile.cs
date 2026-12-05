using UnityEngine;
using UnityEngine.Tilemaps;

namespace World.Tile
{
    [CreateAssetMenu(menuName = "Owaribound/World/Tile/Ground Rule Tile")]
    public sealed class BlockRuleTile : RuleTile
    {
        public override bool RuleMatch(int neighbor, TileBase other)
        {
            return neighbor switch
            {
                TilingRuleOutput.Neighbor.This    => other is BlockRuleTile,
                TilingRuleOutput.Neighbor.NotThis => other is not BlockRuleTile,
                _ => base.RuleMatch(neighbor, other)
            };
        }
    }
}