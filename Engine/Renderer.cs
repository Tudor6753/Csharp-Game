using System.Drawing;
using System.Windows.Forms;

namespace GalacticOdyssey.Engine
{
    public class Renderer
    {
        private GameForm _form;

        public Renderer(GameForm form)
        {
            _form = form;
        }

        public void Render(Graphics g)
        {
            g.Clear(Color.Black);
            GameManager.Instance.Render(g);
        }
    }
}
