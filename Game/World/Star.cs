using System.Drawing;

namespace GalacticOdyssey.Game.World
{
    public class Star
    {
        public Color Color { get; set; } = Color.Yellow;
        public int Size { get; set; } = 200;

        public void Render(Graphics g)
        {
            using (var brush = new SolidBrush(Color))
            {
                g.FillEllipse(brush, -Size / 2, -Size / 2, Size, Size);
            }
        }
    }
}
