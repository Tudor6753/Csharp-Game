using System.Numerics;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Engine
{
    public class Camera
    {
        public Vector2 Position { get; set; }
        public Entity Target { get; set; }

        public void Update(float deltaTime)
        {
            if (Target != null)
            {
                // Simple follow
                Position = Vector2.Lerp(Position, Target.GetComponent<TransformComponent>().Position, 5f * deltaTime);
            }
        }
    }
}
