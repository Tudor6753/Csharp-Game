using System.Drawing;
using System.Numerics;

namespace GalacticOdyssey.Game.UI
{
    public abstract class UIElement
    {
        public Vector2 Position { get; set; }
        public bool IsVisible { get; set; } = true;

        public abstract void Render(Graphics g);
        public virtual void Update(float deltaTime) { }
    }
}
