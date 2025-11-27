using GalacticOdyssey.Engine.ECS;

namespace GalacticOdyssey.Game.Components
{
    public class HealthComponent : Component
    {
        public float CurrentHealth { get; set; }
        public float MaxHealth { get; set; }

        public HealthComponent(float maxHealth)
        {
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(float amount)
        {
            CurrentHealth -= amount;
            if (CurrentHealth <= 0)
            {
                Owner.IsActive = false;
                // Trigger death event/particles
            }
        }
    }
}
