using System;
using System.Collections.Generic;
using System.Numerics;
using System.Windows.Forms;
using GalacticOdyssey.Engine;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Components;
using GalacticOdyssey.Game.Entities;

namespace GalacticOdyssey.Game.Systems
{
    public class InputSystem
    {
        public void Update(List<Entity> entities, float deltaTime)
        {
            if (InputManager.IsKeyDown(Keys.Escape))
            {
                Application.Exit();
            }

            for (int i = 0; i < entities.Count; i++)
            {
                var entity = entities[i];
                if (!entity.IsActive) continue;
                if (!entity.HasComponent<PlayerControlComponent>()) continue;

                var velocity = entity.GetComponent<VelocityComponent>();
                var transform = entity.GetComponent<TransformComponent>();
                var weapon = entity.GetComponent<WeaponComponent>();
                var resources = entity.GetComponent<ResourceComponent>();

                if (velocity != null)
                {
                    Vector2 inputDir = Vector2.Zero;

                    if (InputManager.IsKeyDown(Keys.W) || InputManager.IsKeyDown(Keys.Up)) inputDir.Y -= 1;
                    if (InputManager.IsKeyDown(Keys.S) || InputManager.IsKeyDown(Keys.Down)) inputDir.Y += 1;
                    if (InputManager.IsKeyDown(Keys.A) || InputManager.IsKeyDown(Keys.Left)) inputDir.X -= 1;
                    if (InputManager.IsKeyDown(Keys.D) || InputManager.IsKeyDown(Keys.Right)) inputDir.X += 1;

                    if (inputDir != Vector2.Zero && (resources == null || resources.Fuel > 0))
                    {
                        inputDir = Vector2.Normalize(inputDir);
                        
                        // Acceleration based movement (Drift)
                        Vector2 targetVelocity = inputDir * velocity.MaxSpeed;
                        velocity.Velocity = Vector2.Lerp(velocity.Velocity, targetVelocity, 2f * deltaTime);
                        
                        // Rotate towards movement
                        transform.Rotation = (float)(Math.Atan2(inputDir.Y, inputDir.X) * 180 / Math.PI);

                        // Consume fuel
                        if (resources != null)
                        {
                            resources.Fuel -= resources.FuelConsumptionRate * deltaTime;
                        }

                        // Emit engine particles
                        GameManager.Instance.ParticleSystem.Emit(
                            transform.Position - Vector2.Normalize(inputDir) * 15, 
                            2, 
                            Color.Orange, 
                            50f, 
                            30f, 
                            transform.Rotation + 180
                        );
                    }
                    else
                    {
                        // Decelerate (Space friction)
                        velocity.Velocity = Vector2.Lerp(velocity.Velocity, Vector2.Zero, 0.5f * deltaTime);
                    }
                }

                if (weapon != null && InputManager.IsKeyDown(Keys.Space))
                {
                    if (weapon.Cooldown <= 0)
                    {
                        // Fire!
                        ProjectileFactory.CreateProjectile(transform.Position, transform.Rotation, weapon);
                        weapon.Cooldown = weapon.FireRate;
                    }
                }
            }
        }
    }
}
