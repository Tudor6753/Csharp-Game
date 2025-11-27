using System.Collections.Generic;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.Items;

namespace GalacticOdyssey.Game.Components
{
    public class InventoryComponent : Component
    {
        public List<Item> Items { get; private set; } = new List<Item>();
        public int Capacity { get; set; } = 20;

        public bool AddItem(Item item)
        {
            if (Items.Count < Capacity)
            {
                Items.Add(item);
                return true;
            }
            return false;
        }

        public void RemoveItem(Item item)
        {
            Items.Remove(item);
        }
    }
}
