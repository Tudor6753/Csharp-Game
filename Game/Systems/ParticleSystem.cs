using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using GalacticOdyssey.Engine;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Game.Systems
{
    public class ParticleSystem
    {
        private Random _random = new Random();

        public void Update(List<Entity> entities, float deltaTime)
        {
            // Update existing particles
            for (int i = entities.Count - 1; i >= 0; i--)
            {
                var entity = entities[i];
                if (!entity.IsActive) continue;

                var particle = entity.GetComponent<ParticleComponent>();
                var transform = entity.GetComponent<TransformComponent>();

                if (particle != null && transform != null)
                {
                    particle.LifeTime -= deltaTime;
                    if (particle.LifeTime <= 0)
                    {
                        entity.IsActive = false;
                        continue;
                    }

                    transform.Position += particle.Velocity * deltaTime;
                    particle.Size += particle.SizeChange * deltaTime;
                    if (particle.Size < 0) particle.Size = 0;
                }
            }
        }

        public void Emit(Vector2 position, int count, Color color, float speed, float spreadAngle, float directionAngle)
        {
            for (int i = 0; i < count; i++)
            {
                var entity = GameManager.Instance.EntityManager.CreateEntity();
                
                float angle = directionAngle + (float)(_random.NextDouble() * spreadAngle - spreadAngle / 2);
                float radians = angle * (float)(Math.PI / 180f);
                Vector2 velocity = new Vector2((float)Math.Cos(radians), (float)Math.Sin(radians)) * (speed * (0.5f + (float)_random.NextDouble()));

                entity.AddComponent(new TransformComponent { Position = position });
                entity.AddComponent(new ParticleComponent 
                { 
                    Velocity = velocity,
                    LifeTime = 0.5f + (float)_random.NextDouble() * 0.5f,
                    MaxLifeTime = 1.0f,
                    StartColor = color,
                    EndColor = Color.Transparent,
                    Size = 3 + (float)_random.Next(4),
                    SizeChange = -2.0f
                });
            }
        }
    }
}
