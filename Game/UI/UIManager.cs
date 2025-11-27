using System.Collections.Generic;
using System.Drawing;

namespace GalacticOdyssey.Game.UI
{
    public class UIManager
    {
        private List<UIElement> _elements = new List<UIElement>();

        public UIManager()
        {
            // Add default HUD
            _elements.Add(new HUD());
        }

        public void AddElement(UIElement element)
        {
            _elements.Add(element);
        }

        public void Update(float deltaTime)
        {
            int count = _elements.Count;
            for (int i = 0; i < count; i++)
            {
                if (_elements[i].IsVisible)
                    _elements[i].Update(deltaTime);
            }
        }

        public void Render(Graphics g)
        {
            int count = _elements.Count;
            for (int i = 0; i < count; i++)
            {
                if (_elements[i].IsVisible)
                    _elements[i].Render(g);
            }
        }
    }
}
