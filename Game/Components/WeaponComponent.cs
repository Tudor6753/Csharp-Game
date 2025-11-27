using GalacticOdyssey.Engine.ECS;

namespace GalacticOdyssey.Game.Components
{
    public class WeaponComponent : Component
    {
        public float FireRate { get; set; } = 0.2f; // Seconds between shots
        public float Cooldown { get; set; } = 0f;
        public float Damage { get; set; } = 10f;
        public float ProjectileSpeed { get; set; } = 800f;
        public float Range { get; set; } = 1000f;
    }
}
