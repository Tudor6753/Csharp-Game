using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using GalacticOdyssey.Engine;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Game.Systems
{
    public class GameplaySystem
    {
        public void Update(List<Entity> entities, float deltaTime)
        {
            var player = GameManager.Instance.Camera.Target;
            if (player == null) return;

            var playerTransform = player.GetComponent<TransformComponent>();
            var playerResources = player.GetComponent<ResourceComponent>();
            var playerHealth = player.GetComponent<HealthComponent>();

            // Game Over Check
            if (playerHealth != null && playerHealth.CurrentHealth <= 0)
            {
                GameManager.Instance.CurrentState = GameState.GameOver;
                return;
            }

            // Refueling Logic
            if (playerTransform != null && playerResources != null)
            {
                foreach (var entity in entities)
                {
                    if (!entity.IsActive) continue;
                    var collider = entity.GetComponent<ColliderComponent>();
                    var transform = entity.GetComponent<TransformComponent>();

                    if (collider != null && collider.Tag == "Station" && transform != null)
                    {
                        float distance = Vector2.Distance(playerTransform.Position, transform.Position);
                        if (distance < 200) // Refuel range
                        {
                            if (playerResources.Fuel < playerResources.MaxFuel)
                            {
                                playerResources.Fuel += 20f * deltaTime;
                                if (playerResources.Fuel > playerResources.MaxFuel) playerResources.Fuel = playerResources.MaxFuel;
                                
                                // Visual feedback
                                GameManager.Instance.ParticleSystem.Emit(playerTransform.Position, 1, Color.Cyan, 20f, 360f, 0f);
                            }
                            
                            if (playerHealth.CurrentHealth < playerHealth.MaxHealth)
                            {
                                playerHealth.CurrentHealth += 10f * deltaTime;
                                if (playerHealth.CurrentHealth > playerHealth.MaxHealth) playerHealth.CurrentHealth = playerHealth.MaxHealth;
                            }
                        }
                    }
                }
            }
        }
    }
}
