using System.Collections.Generic;
using System.Drawing;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Game.Systems
{
    public class ParticleRenderSystem
    {
        public void Render(List<Entity> entities, Graphics g)
        {
            foreach (var entity in entities)
            {
                if (!entity.IsActive) continue;

                var particle = entity.GetComponent<ParticleComponent>();
                var transform = entity.GetComponent<TransformComponent>();

                if (particle != null && transform != null)
                {
                    // Interpolate alpha based on lifetime
                    int alpha = (int)((particle.LifeTime / particle.MaxLifeTime) * 255);
                    alpha = System.Math.Clamp(alpha, 0, 255);
                    Color drawColor = Color.FromArgb(alpha, particle.StartColor);

                    using (var brush = new SolidBrush(drawColor))
                    {
                        g.FillEllipse(brush, transform.Position.X - particle.Size / 2, transform.Position.Y - particle.Size / 2, particle.Size, particle.Size);
                    }
                }
            }
        }
    }
}
