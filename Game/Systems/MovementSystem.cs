using System.Collections.Generic;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Game.Systems
{
    public class MovementSystem
    {
        public void Update(List<Entity> entities, float deltaTime)
        {
            foreach (var entity in entities)
            {
                if (!entity.IsActive) continue;

                var transform = entity.GetComponent<TransformComponent>();
                var velocity = entity.GetComponent<VelocityComponent>();

                if (transform != null && velocity != null)
                {
                    // Apply inertia/friction if no input (simplified)
                    // In a real physics engine, we'd apply forces.
                    // Here, we just let velocity persist but decay slightly if we wanted "space friction"
                    // But for "drift", we just don't zero it out instantly in InputSystem.
                    
                    transform.Position += velocity.Velocity * deltaTime;
                    transform.Rotation += velocity.AngularVelocity * deltaTime;
                }
            }
        }
    }
}
