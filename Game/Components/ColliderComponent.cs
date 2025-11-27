using System.Drawing;
using System.Numerics;
using GalacticOdyssey.Engine.ECS;

namespace GalacticOdyssey.Game.Components
{
    public class ColliderComponent : Component
    {
        public Size Size { get; set; }
        public bool IsTrigger { get; set; }
        public string Tag { get; set; } = "Default"; // "Player", "Enemy", "Projectile", "Wall"
        
        public Rectangle GetBounds(Vector2 position)
        {
            return new Rectangle((int)position.X, (int)position.Y, Size.Width, Size.Height);
        }
    }
}
