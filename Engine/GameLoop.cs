using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace GalacticOdyssey.Engine
{
    public class GameLoop
    {
        private GameForm _form;
        private Renderer _renderer;
        private bool _running;
        private System.Windows.Forms.Timer _timer;
        private Stopwatch _stopwatch;

        public static float DeltaTime { get; private set; }

        public GameLoop(GameForm form, Renderer renderer)
        {
            _form = form;
            _renderer = renderer;
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 16; // ~60 FPS
            _timer.Tick += GameLoopTick;
            _stopwatch = new Stopwatch();
        }

        public void Start()
        {
            if (_running) return;
            _running = true;
            _stopwatch.Start();
            _timer.Start();
            GameManager.Instance.Initialize();
        }

        public void Stop()
        {
            _running = false;
            _timer.Stop();
            _stopwatch.Stop();
        }

        private void GameLoopTick(object? sender, EventArgs e)
        {
            if (!_running) return;

            long currentTicks = _stopwatch.ElapsedTicks;
            DeltaTime = (float)_stopwatch.Elapsed.TotalSeconds; // Simplified for this loop style
            _stopwatch.Restart();

            InputManager.Update();
            
            if (InputManager.IsKeyPressed(Keys.F11))
            {
                _form.ToggleFullScreen();
            }

            GameManager.Instance.Update(DeltaTime);
            _form.Invalidate(); // Trigger render
        }
    }
}
