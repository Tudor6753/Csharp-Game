using System.Numerics;
using GalacticOdyssey.Engine.ECS;

namespace GalacticOdyssey.Game.Components
{
    public class VelocityComponent : Component
    {
        public Vector2 Velocity { get; set; }
        public float AngularVelocity { get; set; }
        public float MaxSpeed { get; set; } = 500f;
        public float Acceleration { get; set; } = 1000f;
        public float Deceleration { get; set; } = 500f;
    }
}
