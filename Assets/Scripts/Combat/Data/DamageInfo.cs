using UnityEngine;

namespace Combat
{
    public readonly struct DamageInfo
    {
        public readonly int Amount;
        public readonly DamageSource Source;
        public readonly Vector2 SourcePosition;
        public readonly float Knockback;
        
        public DamageInfo(int amount, DamageSource source, Vector2 sourcePosition = default, float knockback = 0)
        {
            Amount = amount;
            Source = source;
            SourcePosition = sourcePosition;
            Knockback = knockback;
        }
    }
}