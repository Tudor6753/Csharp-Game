using System.Collections.Generic;

namespace GalacticOdyssey.Game.Missions
{
    public class MissionManager
    {
        public List<Mission> ActiveMissions { get; private set; } = new List<Mission>();
        public List<Mission> CompletedMissions { get; private set; } = new List<Mission>();

        public void AddMission(Mission mission)
        {
            ActiveMissions.Add(mission);
        }

        public void Update(float deltaTime)
        {
            for (int i = ActiveMissions.Count - 1; i >= 0; i--)
            {
                var mission = ActiveMissions[i];
                mission.Update(deltaTime);
                if (mission.IsCompleted)
                {
                    ActiveMissions.RemoveAt(i);
                    CompletedMissions.Add(mission);
                }
            }
        }
    }
}
