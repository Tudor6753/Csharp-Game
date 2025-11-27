using System.Numerics;
using GalacticOdyssey.Engine;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Game.Missions
{
    public class FindBodyMission : Mission
    {
        private Vector2 _targetLocation;
        private float _radius = 100f;

        public FindBodyMission(Vector2 location)
        {
            Title = "Find the Lost Body";
            Description = "Locate the missing astronaut body in the sector.";
            _targetLocation = location;
        }

        public override void Update(float deltaTime)
        {
            var player = GameManager.Instance.Camera.Target;
            if (player != null)
            {
                var transform = player.GetComponent<TransformComponent>();
                if (transform != null)
                {
                    if (Vector2.Distance(transform.Position, _targetLocation) < _radius)
                    {
                        IsCompleted = true;
                        // Give reward
                    }
                }
            }
        }
    }
}
