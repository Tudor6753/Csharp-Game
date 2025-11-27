using System.Drawing;
using System.Numerics;
using GalacticOdyssey.Engine.ECS;

namespace GalacticOdyssey.Game.Components
{
    public class ParticleComponent : Component
    {
        public Vector2 Velocity { get; set; }
        public float LifeTime { get; set; }
        public float MaxLifeTime { get; set; }
        public Color StartColor { get; set; }
        public Color EndColor { get; set; }
        public float Size { get; set; }
        public float SizeChange { get; set; } // Growth or shrink per second
    }
}
