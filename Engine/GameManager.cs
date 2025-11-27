using System.Drawing;
using GalacticOdyssey.Engine.ECS;
using GalacticOdyssey.Game.World;
using GalacticOdyssey.Game.UI;
using GalacticOdyssey.Game.Systems;

namespace GalacticOdyssey.Engine
{
    public enum GameState
    {
        Intro,
        MainMenu,
        Playing,
        GameOver
    }

    public class GameManager
    {
        private static GameManager _instance;
        public static GameManager Instance => _instance ??= new GameManager();

        public EntityManager EntityManager { get; private set; }
        public Galaxy Galaxy { get; private set; }
        public UIManager UIManager { get; private set; }
        public Camera Camera { get; private set; }
        public Starfield Starfield { get; private set; }
        public ParticleSystem ParticleSystem { get; private set; }
        
        public GameState CurrentState { get; set; } = GameState.Intro;

        public void Initialize()
        {
            EntityManager = new EntityManager();
            Camera = new Camera();
            Galaxy = new Galaxy();
            UIManager = new UIManager();
            Starfield = new Starfield();
            ParticleSystem = new ParticleSystem();

            Galaxy.Generate();
            
            // Start with Intro
            UIManager.AddElement(new IntroSequence());
        }

        public void Update(float deltaTime)
        {
            if (InputManager.IsKeyPressed(System.Windows.Forms.Keys.F11))
            {
                // Need reference to form to toggle fullscreen, but for now let's skip or handle via event
                // Actually, GameLoop has the form. We can't easily access it here without passing it down.
                // Let's handle F11 in GameLoop or pass Form to GameManager.
            }

            switch (CurrentState)
            {
                case GameState.Intro:
                    UIManager.Update(deltaTime); // Intro is a UI element
                    break;
                case GameState.MainMenu:
                    UIManager.Update(deltaTime);
                    Starfield.Render(null, new System.Numerics.Vector2(0, 0)); // Just to keep starfield alive if we want background movement
                    break;
                case GameState.Playing:
                    EntityManager.Update(deltaTime);
                    ParticleSystem.Update(EntityManager.GetEntities(), deltaTime);
                    UIManager.Update(deltaTime);
                    Camera.Update(deltaTime);
                    break;
                case GameState.GameOver:
                    UIManager.Update(deltaTime);
                    break;
            }
        }

        public void Render(Graphics g)
        {
            switch (CurrentState)
            {
                case GameState.Intro:
                    g.Clear(Color.Black);
                    UIManager.Render(g);
                    break;
                case GameState.MainMenu:
                    g.Clear(Color.Black);
                    Starfield.Render(g, new System.Numerics.Vector2(0, 0)); // Static background
                    UIManager.Render(g);
                    break;
                case GameState.Playing:
                    g.TranslateTransform(-Camera.Position.X + 640, -Camera.Position.Y + 360); // Center camera
                    
                    Starfield.Render(g, Camera.Position);
                    Galaxy.Render(g);
                    EntityManager.Render(g);
                    
                    g.ResetTransform();
                    UIManager.Render(g);
                    break;
                case GameState.GameOver:
                    // Render game background dimmed
                    g.TranslateTransform(-Camera.Position.X + 640, -Camera.Position.Y + 360);
                    Starfield.Render(g, Camera.Position);
                    Galaxy.Render(g);
                    EntityManager.Render(g);
                    g.ResetTransform();
                    
                    // Overlay
                    using (var brush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
                    {
                        g.FillRectangle(brush, 0, 0, 2000, 2000);
                    }
                    UIManager.Render(g);
                    break;
            }
        }
    }
}
