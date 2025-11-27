using System;
using System.Collections.Generic;
using System.Numerics;
using GalacticOdyssey.Engine;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Components;
using GalacticOdyssey.Game.Entities;

namespace GalacticOdyssey.Game.Systems
{
    public class EnemyAISystem
    {
        private Random _random = new Random();

        public void Update(List<Entity> entities, float deltaTime)
        {
            var player = GameManager.Instance.Camera.Target;
            if (player == null) return;

            var playerPos = player.GetComponent<TransformComponent>().Position;

            foreach (var entity in entities)
            {
                if (!entity.IsActive) continue;
                if (entity.GetComponent<ColliderComponent>()?.Tag != "Enemy") continue;

                var transform = entity.GetComponent<TransformComponent>();
                var velocity = entity.GetComponent<VelocityComponent>();
                var weapon = entity.GetComponent<WeaponComponent>();

                if (transform != null && velocity != null)
                {
                    float distanceToPlayer = Vector2.Distance(transform.Position, playerPos);

                    // Simple State Machine
                    if (distanceToPlayer < 600) // Chase Range
                    {
                        // Chase
                        Vector2 direction = Vector2.Normalize(playerPos - transform.Position);
                        
                        // Smooth turn
                        float targetAngle = (float)(Math.Atan2(direction.Y, direction.X) * 180 / Math.PI);
                        transform.Rotation = LerpAngle(transform.Rotation, targetAngle, 5f * deltaTime);

                        // Move forward based on rotation
                        float radians = transform.Rotation * (float)(Math.PI / 180f);
                        Vector2 moveDir = new Vector2((float)Math.Cos(radians), (float)Math.Sin(radians));
                        
                        velocity.Velocity = Vector2.Lerp(velocity.Velocity, moveDir * velocity.MaxSpeed, 2f * deltaTime);

                        // Attack
                        if (distanceToPlayer < 400 && weapon != null)
                        {
                            if (weapon.Cooldown <= 0)
                            {
                                ProjectileFactory.CreateProjectile(transform.Position, transform.Rotation, weapon);
                                weapon.Cooldown = weapon.FireRate;
                            }
                        }
                    }
                    else
                    {
                        // Idle / Patrol (Slow down)
                        velocity.Velocity = Vector2.Lerp(velocity.Velocity, Vector2.Zero, 1f * deltaTime);
                    }
                }
            }
        }

        private float LerpAngle(float a, float b, float t)
        {
            float diff = b - a;
            while (diff > 180) diff -= 360;
            while (diff < -180) diff += 360;
            return a + diff * t;
        }
    }
}
