using System;
using System.Drawing;
using System.Windows.Forms;
using GalacticOdyssey.Engine;

namespace GalacticOdyssey
{
    public class GameForm : Form
    {
        private GameLoop _gameLoop;
        private Renderer _renderer;

        public GameForm()
        {
            this.Text = "Galactic Odyssey";
            this.Size = new Size(1280, 720);
            this.DoubleBuffered = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            _renderer = new Renderer(this);
            _gameLoop = new GameLoop(this, _renderer);
            
            this.Load += (s, e) => _gameLoop.Start();
            this.FormClosing += (s, e) => _gameLoop.Stop();
            
            // Input handling
            this.KeyDown += (s, e) => InputManager.OnKeyDown(e.KeyCode);
            this.KeyUp += (s, e) => InputManager.OnKeyUp(e.KeyCode);
            this.MouseMove += (s, e) => InputManager.OnMouseMove(e.Location);
            this.MouseDown += (s, e) => InputManager.OnMouseDown(e.Button);
            this.MouseUp += (s, e) => InputManager.OnMouseUp(e.Button);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            _renderer.Render(e.Graphics);
        }

        public void ToggleFullScreen()
        {
            if (this.FormBorderStyle == FormBorderStyle.None)
            {
                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
            }
        }
    }
}
