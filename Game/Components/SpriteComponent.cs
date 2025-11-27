using System.Drawing;
using GalacticOdyssey.Engine.ECS;

namespace GalacticOdyssey.Game.Components
{
    public class SpriteComponent : Component
    {
        public Color Color { get; set; } = Color.White;
        public Size Size { get; set; } = new Size(32, 32);
        // In a real game, this would reference a texture/bitmap
        public string Shape { get; set; } = "Rectangle"; // "Rectangle", "Circle", "Triangle"
    }
}
