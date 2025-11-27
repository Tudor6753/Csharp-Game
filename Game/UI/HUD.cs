using System.Drawing;
using System.Drawing.Drawing2D;
using GalacticOdyssey.Engine;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Game.UI
{
    public class HUD : UIElement
    {
        private Font _font = new Font("Segoe UI", 10, FontStyle.Bold);
        private Font _headerFont = new Font("Segoe UI", 14, FontStyle.Bold);
        private Brush _textBrush = Brushes.Cyan;

        public override void Render(Graphics g)
        {
            var player = GameManager.Instance.Camera.Target;
            if (player == null) return;

            var health = player.GetComponent<HealthComponent>();
            var resources = player.GetComponent<ResourceComponent>();
            var transform = player.GetComponent<TransformComponent>();

            // Draw Dashboard Background (Bottom)
            using (var brush = new LinearGradientBrush(new Rectangle(0, 600, 1280, 120), Color.FromArgb(200, 10, 10, 30), Color.Black, 90))
            {
                g.FillRectangle(brush, 0, 600, 1280, 120);
            }
            using (var pen = new Pen(Color.Cyan, 2))
            {
                g.DrawLine(pen, 0, 600, 1280, 600);
            }

            // Health Bar
            if (health != null)
            {
                DrawBar(g, 50, 630, 200, 20, health.CurrentHealth, health.MaxHealth, Color.Red, "HULL INTEGRITY");
            }

            // Fuel Bar
            if (resources != null)
            {
                DrawBar(g, 50, 670, 200, 20, resources.Fuel, resources.MaxFuel, Color.Orange, "FUEL RESERVES");
            }

            // Coordinates
            if (transform != null)
            {
                g.DrawString($"COORDS: X:{transform.Position.X:F0} Y:{transform.Position.Y:F0}", _font, _textBrush, 1100, 620);
            }

            // System Info
            var system = GameManager.Instance.Galaxy.CurrentSystem;
            if (system != null)
            {
                g.DrawString($"SYSTEM: {system.Name.ToUpper()}", _headerFont, _textBrush, 1100, 650);
            }

            // Minimap (Top Right)
            DrawMinimap(g, player);
        }

        private void DrawBar(Graphics g, int x, int y, int width, int height, float current, float max, Color color, string label)
        {
            // Label
            g.DrawString(label, _font, _textBrush, x, y - 18);

            // Background
            g.FillRectangle(Brushes.DarkGray, x, y, width, height);

            // Fill
            float fillPercent = current / max;
            int fillWidth = (int)(width * fillPercent);
            using (var brush = new SolidBrush(color))
            {
                g.FillRectangle(brush, x, y, fillWidth, height);
            }

            // Border
            g.DrawRectangle(Pens.White, x, y, width, height);
        }

        private void DrawMinimap(Graphics g, Engine.ECS.Entity player)
        {
            int mapSize = 150;
            int mapX = 1100;
            int mapY = 20;
            float scale = 0.05f; // Zoom level

            // Background
            using (var brush = new SolidBrush(Color.FromArgb(150, 0, 0, 20)))
            {
                g.FillRectangle(brush, mapX, mapY, mapSize, mapSize);
            }
            g.DrawRectangle(Pens.Cyan, mapX, mapY, mapSize, mapSize);

            // Center (Player)
            g.FillEllipse(Brushes.Cyan, mapX + mapSize / 2 - 2, mapY + mapSize / 2 - 2, 4, 4);

            // Entities
            var entities = GameManager.Instance.EntityManager.GetEntities();
            var playerPos = player.GetComponent<TransformComponent>().Position;

            foreach (var entity in entities)
            {
                if (entity == player) continue;
                var transform = entity.GetComponent<TransformComponent>();
                var collider = entity.GetComponent<ColliderComponent>();

                if (transform != null && collider != null)
                {
                    // Relative position
                    var relPos = transform.Position - playerPos;
                    var mapRelX = relPos.X * scale;
                    var mapRelY = relPos.Y * scale;

                    // Clip to map
                    if (mapRelX > -mapSize / 2 && mapRelX < mapSize / 2 && mapRelY > -mapSize / 2 && mapRelY < mapSize / 2)
                    {
                        Brush dotBrush = Brushes.White;
                        if (collider.Tag == "Enemy") dotBrush = Brushes.Red;
                        else if (collider.Tag == "Planet") dotBrush = Brushes.Green;

                        g.FillRectangle(dotBrush, mapX + mapSize / 2 + mapRelX, mapY + mapSize / 2 + mapRelY, 2, 2);
                    }
                }
            }
        }
    }
}
