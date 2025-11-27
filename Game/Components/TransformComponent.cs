using System.Numerics;
using GalacticOdyssey.Engine.ECS;

namespace GalacticOdyssey.Game.Components
{
    public class TransformComponent : Component
    {
        public Vector2 Position { get; set; }
        public float Rotation { get; set; } // In degrees
        public Vector2 Scale { get; set; } = Vector2.One;
    }
}
