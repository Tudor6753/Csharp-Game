using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace GalacticOdyssey.Game.World
{
    public class Planet
    {
        public string Name { get; set; }
        public float DistanceFromStar { get; set; }
        public Color Color { get; set; }
        public int Size { get; set; }

        public Planet(string name, float distance)
        {
            Name = name;
            DistanceFromStar = distance;
            var rnd = new Random();
            Color = Color.FromArgb(rnd.Next(50, 200), rnd.Next(50, 200), rnd.Next(50, 200));
            Size = rnd.Next(50, 150);
        }

        public void Render(Graphics g)
        {
            float angle = (float)(DistanceFromStar % 360); // Pseudo random angle
            float x = (float)(Math.Cos(angle) * DistanceFromStar);
            float y = (float)(Math.Sin(angle) * DistanceFromStar);

            // Draw Planet Body with Gradient (3D effect)
            using (var brush = new PathGradientBrush(new PointF[] { 
                new PointF(x - Size/2, y - Size/2), 
                new PointF(x + Size/2, y - Size/2), 
                new PointF(x + Size/2, y + Size/2), 
                new PointF(x - Size/2, y + Size/2) 
            }))
            {
                brush.CenterPoint = new PointF(x - Size/6, y - Size/6);
                brush.CenterColor = Color.FromArgb(255, Math.Min(255, Color.R + 50), Math.Min(255, Color.G + 50), Math.Min(255, Color.B + 50));
                brush.SurroundColors = new Color[] { Color.FromArgb(255, Math.Max(0, Color.R - 50), Math.Max(0, Color.G - 50), Math.Max(0, Color.B - 50)) };
                
                g.FillEllipse(brush, x - Size / 2, y - Size / 2, Size, Size);
            }

            // Draw Atmosphere/Glow
            using (var pen = new Pen(Color.FromArgb(50, Color), 4))
            {
                g.DrawEllipse(pen, x - Size / 2 - 2, y - Size / 2 - 2, Size + 4, Size + 4);
            }
        }
    }
}
