using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Game.Systems
{
    public class RenderSystem
    {
        public void Render(List<Entity> entities, Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            foreach (var entity in entities)
            {
                if (!entity.IsActive) continue;

                var transform = entity.GetComponent<TransformComponent>();
                var sprite = entity.GetComponent<SpriteComponent>();

                if (transform != null && sprite != null)
                {
                    // Save state
                    var state = g.Save();

                    // Apply transform
                    g.TranslateTransform(transform.Position.X, transform.Position.Y);
                    g.RotateTransform(transform.Rotation);

                    // Draw sprite (centered)
                    if (sprite.Shape == "PlayerShip")
                    {
                        DrawPlayerShip(g, sprite.Color, sprite.Size);
                    }
                    else if (sprite.Shape == "EnemyShip")
                    {
                        DrawEnemyShip(g, sprite.Color, sprite.Size);
                    }
                    else if (sprite.Shape == "Station")
                    {
                        DrawStation(g, sprite.Color, sprite.Size);
                    }
                    else if (sprite.Shape == "Circle")
                    {
                        using (var brush = new SolidBrush(sprite.Color))
                            g.FillEllipse(brush, -sprite.Size.Width / 2, -sprite.Size.Height / 2, sprite.Size.Width, sprite.Size.Height);
                    }
                    else
                    {
                        using (var brush = new SolidBrush(sprite.Color))
                            g.FillRectangle(brush, -sprite.Size.Width / 2, -sprite.Size.Height / 2, sprite.Size.Width, sprite.Size.Height);
                    }

                    // Restore state
                    g.Restore(state);
                }
            }
        }

        private void DrawPlayerShip(Graphics g, Color color, Size size)
        {
            // Complex ship drawing
            Point[] points = {
                new Point(15, 0),
                new Point(-10, 10),
                new Point(-5, 0),
                new Point(-10, -10)
            };
            
            // Main body
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(points);
                using (var brush = new LinearGradientBrush(new Point(-10, 0), new Point(15, 0), Color.DarkBlue, Color.Cyan))
                {
                    g.FillPath(brush, path);
                }
                using (var pen = new Pen(Color.White, 1))
                {
                    g.DrawPath(pen, path);
                }
            }

            // Engine glow
            using (var brush = new PathGradientBrush(new Point[] { new Point(-15, -5), new Point(-5, 0), new Point(-15, 5) }))
            {
                brush.CenterColor = Color.Orange;
                brush.SurroundColors = new Color[] { Color.Transparent };
                g.FillEllipse(brush, -20, -5, 15, 10);
            }
        }

        private void DrawEnemyShip(Graphics g, Color color, Size size)
        {
            Point[] points = {
                new Point(10, 0),
                new Point(-5, 10),
                new Point(0, 0),
                new Point(-5, -10)
            };

            using (var path = new GraphicsPath())
            {
                path.AddPolygon(points);
                using (var brush = new LinearGradientBrush(new Point(-5, 0), new Point(10, 0), Color.DarkRed, Color.Red))
                {
                    g.FillPath(brush, path);
                }
                using (var pen = new Pen(Color.Yellow, 1))
                {
                    g.DrawPath(pen, path);
                }
            }
        }
        private void DrawStation(Graphics g, Color color, Size size)
        {
            // Draw a space station structure
            using (var brush = new SolidBrush(Color.FromArgb(50, 50, 60)))
            {
                g.FillEllipse(brush, -40, -40, 80, 80); // Core
            }
            
            using (var pen = new Pen(Color.Cyan, 3))
            {
                g.DrawEllipse(pen, -60, -60, 120, 120); // Outer Ring
                g.DrawLine(pen, -60, 0, 60, 0); // Cross beams
                g.DrawLine(pen, 0, -60, 0, 60);
            }

            // Docking lights
            using (var brush = new SolidBrush(Color.Red))
            {
                g.FillEllipse(brush, -65, -5, 10, 10);
                g.FillEllipse(brush, 55, -5, 10, 10);
                g.FillEllipse(brush, -5, -65, 10, 10);
                g.FillEllipse(brush, -5, 55, 10, 10);
            }
        }
    }
}
