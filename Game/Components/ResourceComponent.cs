using GalacticOdyssey.Engine.ECS;

namespace GalacticOdyssey.Game.Components
{
    public class ResourceComponent : Component
    {
        public float Fuel { get; set; } = 100f;
        public float MaxFuel { get; set; } = 100f;
        public float Energy { get; set; } = 100f;
        public float MaxEnergy { get; set; } = 100f;
        public float FuelConsumptionRate { get; set; } = 5f;
        public float EnergyRechargeRate { get; set; } = 2f;
    }
}
