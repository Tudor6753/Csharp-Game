using System.Drawing;
using System.Windows.Forms;
using GalacticOdyssey.Engine;

namespace GalacticOdyssey.Game.UI
{
    public class MainMenu : UIElement
    {
        private Rectangle _playButton = new Rectangle(540, 250, 200, 50);
        private Rectangle _exitButton = new Rectangle(540, 350, 200, 50);
        private Font _font = new Font("Arial", 16, FontStyle.Bold);
        private Font _titleFont = new Font("Arial", 36, FontStyle.Bold);

        public override void Update(float deltaTime)
        {
            if (InputManager.IsMouseLeftPressed())
            {
                Point mouse = InputManager.MousePosition;
                
                if (_playButton.Contains(mouse))
                {
                    GameManager.Instance.CurrentState = GameState.Playing;
                    IsVisible = false;
                }
                else if (_exitButton.Contains(mouse))
                {
                    Application.Exit();
                }
            }
        }

        public override void Render(Graphics g)
        {
            // Title
            StringFormat format = new StringFormat();
            format.Alignment = StringAlignment.Center;
            g.DrawString("GALACTIC ODYSSEY", _titleFont, Brushes.Cyan, 640, 100, format);

            // Buttons
            DrawButton(g, _playButton, "START MISSION", InputManager.MousePosition);
            DrawButton(g, _exitButton, "EXIT GAME", InputManager.MousePosition);
        }

        private void DrawButton(Graphics g, Rectangle rect, string text, Point mouse)
        {
            bool hover = rect.Contains(mouse);
            Brush bg = hover ? Brushes.DarkCyan : Brushes.Black;
            Pen border = hover ? Pens.Cyan : Pens.DarkCyan;
            Brush textBrush = hover ? Brushes.White : Brushes.Gray;

            g.FillRectangle(bg, rect);
            g.DrawRectangle(border, rect);
            
            StringFormat format = new StringFormat();
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            
            g.DrawString(text, _font, textBrush, rect, format);
        }
    }
}
