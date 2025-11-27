using System.Collections.Generic;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Components;

namespace GalacticOdyssey.Game.Systems
{
    public class CombatSystem
    {
        public void Update(List<Entity> entities, float deltaTime)
        {
            foreach (var entity in entities)
            {
                if (!entity.IsActive) continue;

                var weapon = entity.GetComponent<WeaponComponent>();
                if (weapon != null)
                {
                    if (weapon.Cooldown > 0)
                    {
                        weapon.Cooldown -= deltaTime;
                    }
                }
            }
        }
    }
}
