using System;
using System.Collections.Generic;
using System.Drawing;
using GalacticOdyssey.Engine;

using GalacticOdyssey.Game.Entities;

namespace GalacticOdyssey.Game.World
{
    public class Galaxy
    {
        public List<SolarSystem> SolarSystems { get; private set; } = new List<SolarSystem>();
        public SolarSystem CurrentSystem { get; private set; }

        public void Generate()
        {
            // Generate a few solar systems
            var random = new Random();
            for (int i = 0; i < 5; i++)
            {
                var system = new SolarSystem($"System-{i}", new Point(random.Next(-5000, 5000), random.Next(-5000, 5000)));
                system.Generate();
                SolarSystems.Add(system);
            }
            CurrentSystem = SolarSystems[0];
            
            // Spawn player in the first system
            PlayerFactory.CreatePlayer(new System.Numerics.Vector2(0, 0));

            // Spawn a Space Station nearby
            StationFactory.CreateStation(new System.Numerics.Vector2(300, 300));
        }

        public void Render(Graphics g)
        {
            // Render background stars or current system details
            CurrentSystem?.Render(g);
        }
    }
}
