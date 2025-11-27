using System;
using System.Collections.Generic;
using System.Drawing;

namespace GalacticOdyssey.Game.World
{
    public class SolarSystem
    {
        public string Name { get; set; }
        public Point GlobalPosition { get; set; }
        public Star Star { get; set; }
        public List<Planet> Planets { get; set; } = new List<Planet>();

        public SolarSystem(string name, Point position)
        {
            Name = name;
            GlobalPosition = position;
        }

        public void Generate()
        {
            Star = new Star();
            var random = new Random();
            int planetCount = random.Next(3, 8);
            
            for (int i = 0; i < planetCount; i++)
            {
                var planet = new Planet($"Planet-{i}", (i + 1) * 500); // Distance from star
                Planets.Add(planet);
            }
        }

        public void Render(Graphics g)
        {
            Star.Render(g);
            foreach (var planet in Planets)
            {
                planet.Render(g);
            }
        }
    }
}
