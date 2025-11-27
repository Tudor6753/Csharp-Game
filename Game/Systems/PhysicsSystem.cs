using System.Collections.Generic;
using System.Drawing;
using GalacticOdyssey.Engine;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Game.Systems
{
    public class PhysicsSystem
    {
        public void Update(List<Entity> entities, float deltaTime)
        {
            // Simple AABB collision detection
            for (int i = 0; i < entities.Count; i++)
            {
                var entityA = entities[i];
                if (!entityA.IsActive) continue;
                var colliderA = entityA.GetComponent<ColliderComponent>();
                var transformA = entityA.GetComponent<TransformComponent>();

                if (colliderA == null || transformA == null) continue;

                for (int j = i + 1; j < entities.Count; j++)
                {
                    var entityB = entities[j];
                    if (!entityB.IsActive) continue;
                    var colliderB = entityB.GetComponent<ColliderComponent>();
                    var transformB = entityB.GetComponent<TransformComponent>();

                    if (colliderB == null || transformB == null) continue;

                    Rectangle rectA = colliderA.GetBounds(transformA.Position);
                    Rectangle rectB = colliderB.GetBounds(transformB.Position);

                    if (rectA.IntersectsWith(rectB))
                    {
                        ResolveCollision(entityA, entityB);
                    }
                }
            }
        }

        private void ResolveCollision(Entity a, Entity b)
        {
            // Handle collision logic (e.g., projectile hits enemy)
            var colliderA = a.GetComponent<ColliderComponent>();
            var colliderB = b.GetComponent<ColliderComponent>();

            if (colliderA.Tag == "Projectile" && colliderB.Tag == "Enemy")
            {
                ApplyDamage(b, 10f);
                a.IsActive = false; // Destroy projectile
                CreateImpactEffect(a.GetComponent<TransformComponent>().Position);
            }
            else if (colliderB.Tag == "Projectile" && colliderA.Tag == "Enemy")
            {
                ApplyDamage(a, 10f);
                b.IsActive = false;
                CreateImpactEffect(b.GetComponent<TransformComponent>().Position);
            }
        }

        private void ApplyDamage(Entity entity, float damage)
        {
            var health = entity.GetComponent<HealthComponent>();
            if (health != null)
            {
                health.TakeDamage(damage);
                if (health.CurrentHealth <= 0)
                {
                    CreateExplosion(entity.GetComponent<TransformComponent>().Position);
                }
            }
        }

        private void CreateImpactEffect(System.Numerics.Vector2 position)
        {
            GameManager.Instance.ParticleSystem.Emit(position, 5, Color.Yellow, 100f, 360f, 0f);
        }

        private void CreateExplosion(System.Numerics.Vector2 position)
        {
            GameManager.Instance.ParticleSystem.Emit(position, 20, Color.Orange, 150f, 360f, 0f);
            GameManager.Instance.ParticleSystem.Emit(position, 10, Color.Red, 100f, 360f, 0f);
            GameManager.Instance.ParticleSystem.Emit(position, 5, Color.Gray, 50f, 360f, 0f);
        }
    }
}
