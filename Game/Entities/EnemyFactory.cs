using System.Drawing;
using System.Numerics;
using GalacticOdyssey.Engine;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Game.Entities
{
    public static class EnemyFactory
    {
        public static Entity CreateEnemy(Vector2 position)
        {
            var entity = GameManager.Instance.EntityManager.CreateEntity();

            entity.AddComponent(new TransformComponent { Position = position });
            entity.AddComponent(new VelocityComponent { MaxSpeed = 100f });
            entity.AddComponent(new SpriteComponent { Color = Color.Red, Size = new Size(30, 30), Shape = "EnemyShip" });
            entity.AddComponent(new ColliderComponent { Size = new Size(30, 30), Tag = "Enemy" });
            entity.AddComponent(new HealthComponent(50f));
            
            // Simple AI could be added via a component or system
            
            return entity;
        }
    }
}
