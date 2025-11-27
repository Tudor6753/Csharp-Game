using GalacticOdyssey.Engine;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Game.Missions
{
    public class RetrieveTechMission : Mission
    {
        private string _techName;

        public RetrieveTechMission(string techName)
        {
            Title = "Retrieve Alien Tech";
            Description = $"Find and retrieve the {_techName}.";
            _techName = techName;
        }

        public override void Update(float deltaTime)
        {
            var player = GameManager.Instance.Camera.Target;
            if (player != null)
            {
                var inventory = player.GetComponent<InventoryComponent>();
                if (inventory != null)
                {
                    foreach (var item in inventory.Items)
                    {
                        if (item.Name == _techName)
                        {
                            IsCompleted = true;
                            break;
                        }
                    }
                }
            }
        }
    }
}
