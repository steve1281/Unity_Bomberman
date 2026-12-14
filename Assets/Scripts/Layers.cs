using UnityEngine;

namespace BomberMan 
{
    public static class Layers
    {
        // Built in layers
        public const int Default = 0;
        public const int TransparentFX = 1;
        public const int IgnoreRaycast = 2;
        public const int Water = 4;
        public const int UI = 5;

        // Custom Layers
        public static readonly int Player = LayerMask.NameToLayer("Player");
        public static readonly int Stage = LayerMask.NameToLayer("Stage");
        public static readonly int Bomb = LayerMask.NameToLayer("Bomb");
        public static readonly int Explosion = LayerMask.NameToLayer("Explosion");
        public static readonly int Item = LayerMask.NameToLayer("Item");
    }
}
