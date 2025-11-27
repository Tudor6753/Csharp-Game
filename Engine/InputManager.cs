using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GalacticOdyssey.Engine
{
    public static class InputManager
    {
        private static HashSet<Keys> _currentKeys = new HashSet<Keys>();
        private static HashSet<Keys> _previousKeys = new HashSet<Keys>();
        
        public static Point MousePosition { get; private set; }
        public static bool IsMouseLeftDown { get; private set; }
        public static bool IsMouseRightDown { get; private set; }
        private static bool _prevMouseLeftDown;
        private static bool _prevMouseRightDown;

        public static void OnKeyDown(Keys key)
        {
            if (!_currentKeys.Contains(key))
            {
                _currentKeys.Add(key);
            }
        }

        public static void OnKeyUp(Keys key)
        {
            if (_currentKeys.Contains(key))
            {
                _currentKeys.Remove(key);
            }
        }

        public static void OnMouseMove(Point position)
        {
            MousePosition = position;
        }

        public static void OnMouseDown(MouseButtons button)
        {
            if (button == MouseButtons.Left) IsMouseLeftDown = true;
            if (button == MouseButtons.Right) IsMouseRightDown = true;
        }

        public static void OnMouseUp(MouseButtons button)
        {
            if (button == MouseButtons.Left) IsMouseLeftDown = false;
            if (button == MouseButtons.Right) IsMouseRightDown = false;
        }

        public static void Update()
        {
            _previousKeys = new HashSet<Keys>(_currentKeys);
            _prevMouseLeftDown = IsMouseLeftDown;
            _prevMouseRightDown = IsMouseRightDown;
        }

        public static bool IsKeyDown(Keys key)
        {
            return _currentKeys.Contains(key);
        }

        public static bool IsKeyPressed(Keys key)
        {
            return _currentKeys.Contains(key) && !_previousKeys.Contains(key);
        }

        public static bool IsMouseLeftPressed()
        {
            return IsMouseLeftDown && !_prevMouseLeftDown;
        }
    }
}
