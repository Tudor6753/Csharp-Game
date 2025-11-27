using System.Drawing;
using System.Windows.Forms;
using GalacticOdyssey.Engine;

namespace GalacticOdyssey.Game.UI
{
    public class IntroSequence : UIElement
    {
        private float _scrollY = 720;
        private string _text = 
@"GALACTIC ODYSSEY

In a galaxy far, far away...
A lone pilot must navigate the treacherous
void of space.

Resources are scarce.
Enemies are everywhere.

Your mission:
Explore the unknown.
Survive the hostility.
Discover the secrets of the cosmos.

Good luck, Commander.";

        private Font _font = new Font("Consolas", 24, FontStyle.Bold);
        private Brush _brush = Brushes.Yellow;

        public override void Update(float deltaTime)
        {
            _scrollY -= 50 * deltaTime;

            if (_scrollY < -400 || InputManager.IsKeyPressed(Keys.Space) || InputManager.IsKeyPressed(Keys.Enter) || InputManager.IsMouseLeftPressed())
            {
                GameManager.Instance.CurrentState = GameState.MainMenu;
                GameManager.Instance.UIManager.AddElement(new MainMenu());
                IsVisible = false;
            }
        }

        public override void Render(Graphics g)
        {
            StringFormat format = new StringFormat();
            format.Alignment = StringAlignment.Center;

            g.DrawString(_text, _font, _brush, 640, _scrollY, format);
            
            g.DrawString("Press SPACE to Skip", new Font("Arial", 10), Brushes.Gray, 10, 700);
        }
    }
}
