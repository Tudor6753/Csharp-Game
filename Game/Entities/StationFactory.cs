using System.Drawing;
using System.Numerics;
using GalacticOdyssey.Engine;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Game.Entities
{
    public static class StationFactory
    {
        public static Entity CreateStation(Vector2 position)
        {
            var entity = GameManager.Instance.EntityManager.CreateEntity();

            entity.AddComponent(new TransformComponent { Position = position });
            entity.AddComponent(new SpriteComponent { Color = Color.Gray, Size = new Size(100, 100), Shape = "Station" });
            entity.AddComponent(new ColliderComponent { Size = new Size(150, 150), Tag = "Station", IsTrigger = true });
            
            return entity;
        }
    }
}
