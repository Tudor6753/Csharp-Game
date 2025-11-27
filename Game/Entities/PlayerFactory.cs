using System.Drawing;
using System.Numerics;
using GalacticOdyssey.Engine;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Game.Entities
{
    public static class PlayerFactory
    {
        public static Entity CreatePlayer(Vector2 position)
        {
            var entity = GameManager.Instance.EntityManager.CreateEntity();

            entity.AddComponent(new TransformComponent { Position = position });
            entity.AddComponent(new VelocityComponent { MaxSpeed = 300f });
            entity.AddComponent(new SpriteComponent { Color = Color.Blue, Size = new Size(40, 40), Shape = "PlayerShip" });
            entity.AddComponent(new ColliderComponent { Size = new Size(30, 30), Tag = "Player" });
            entity.AddComponent(new HealthComponent(100f));
            entity.AddComponent(new ResourceComponent());
            entity.AddComponent(new WeaponComponent());
            entity.AddComponent(new PlayerControlComponent());
            entity.AddComponent(new InventoryComponent());

            GameManager.Instance.Camera.Target = entity;

            return entity;
        }
    }
}
