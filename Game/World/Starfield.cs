using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using GalacticOdyssey.Engine;

namespace GalacticOdyssey.Game.World
{
    public class Starfield
    {
        private struct Star
        {
            public Vector2 Position;
            public float Depth; // 0.1 (far) to 1.0 (near)
            public float Size;
            public int Brightness;
        }

        private List<Star> _stars = new List<Star>();
        private Random _random = new Random();
        private int _starCount = 500;
        private Size _screenSize = new Size(2000, 2000); // Virtual canvas size

        public Starfield()
        {
            for (int i = 0; i < _starCount; i++)
            {
                _stars.Add(new Star
                {
                    Position = new Vector2(_random.Next(-_screenSize.Width, _screenSize.Width), _random.Next(-_screenSize.Height, _screenSize.Height)),
                    Depth = (float)(_random.NextDouble() * 0.9 + 0.1),
                    Size = (float)(_random.NextDouble() * 2 + 0.5),
                    Brightness = _random.Next(100, 255)
                });
            }
        }

        public void Render(Graphics g, Vector2 cameraPosition)
        {
            foreach (var star in _stars)
            {
                // Parallax effect: Move stars opposite to camera based on depth
                float parallaxX = (star.Position.X - cameraPosition.X * star.Depth);
                float parallaxY = (star.Position.Y - cameraPosition.Y * star.Depth);

                // Wrap around logic for infinite field illusion
                // This is a simplified version; for a true infinite field, we'd need more complex tiling
                // But for now, let's just draw them relative to camera
                
                // Simple optimization: only draw if on screen (approximate)
                // We need to map the parallax coordinates to screen coordinates
                // The camera center is (640, 360)
                
                // Let's just draw them in world space but modified by depth
                // Actually, standard parallax works by drawing at (StarPos - CamPos * Depth)
                // But we are already translating the Graphics context by -CamPos in GameManager.
                // So we need to counteract that translation for the background layers to make them move slower.
                
                // To do this properly with the existing camera transform:
                // The Graphics object is already translated by -CameraPos.
                // If we draw at StarPos, it moves 1:1.
                // We want it to move slower.
                // So we need to add (CameraPos * (1 - Depth)) to the position.
                
                float drawX = star.Position.X + cameraPosition.X * (1 - star.Depth);
                float drawY = star.Position.Y + cameraPosition.Y * (1 - star.Depth);

                // Wrap logic relative to camera to keep stars around
                float wrapWidth = 2000;
                float wrapHeight = 2000;
                
                while (drawX - cameraPosition.X < -wrapWidth/2) drawX += wrapWidth;
                while (drawX - cameraPosition.X > wrapWidth/2) drawX -= wrapWidth;
                while (drawY - cameraPosition.Y < -wrapHeight/2) drawY += wrapHeight;
                while (drawY - cameraPosition.Y > wrapHeight/2) drawY -= wrapHeight;

                using (var brush = new SolidBrush(Color.FromArgb(star.Brightness, Color.White)))
                {
                    g.FillEllipse(brush, drawX, drawY, star.Size, star.Size);
                }
            }
        }
    }
}
