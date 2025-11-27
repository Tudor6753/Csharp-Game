using System;
using System.Collections.Generic;
using System.Linq;

namespace GalacticOdyssey.Engine.ECS
{
    public class Entity
    {
        public int Id { get; private set; }
        private List<Component> _components = new List<Component>();
        public bool IsActive { get; set; } = true;

        public Entity(int id)
        {
            Id = id;
        }

        public void AddComponent(Component component)
        {
            component.Owner = this;
            _components.Add(component);
        }

        public T GetComponent<T>() where T : Component
        {
            return _components.OfType<T>().FirstOrDefault();
        }

        public bool HasComponent<T>() where T : Component
        {
            return _components.OfType<T>().Any();
        }
    }
}
