using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using GalacticOdyssey.Game.Components;
using GalacticOdyssey.Game.Systems;

namespace GalacticOdyssey.Engine.ECS
{
    public class EntityManager
    {
        private List<Entity> _entities = new List<Entity>();
        private int _nextId = 0;

        // Systems
        private MovementSystem _movementSystem;
        private RenderSystem _renderSystem;
        private PhysicsSystem _physicsSystem;
        private CombatSystem _combatSystem;
        private InputSystem _inputSystem;
        private EnemyAISystem _enemyAISystem;
        private ParticleRenderSystem _particleRenderSystem;
        private GameplaySystem _gameplaySystem;

        public EntityManager()
        {
            _movementSystem = new MovementSystem();
            _renderSystem = new RenderSystem();
            _physicsSystem = new PhysicsSystem();
            _combatSystem = new CombatSystem();
            _inputSystem = new InputSystem();
            _enemyAISystem = new EnemyAISystem();
            _particleRenderSystem = new ParticleRenderSystem();
            _gameplaySystem = new GameplaySystem();
        }

        public Entity CreateEntity()
        {
            var entity = new Entity(_nextId++);
            _entities.Add(entity);
            return entity;
        }

        public void Update(float deltaTime)
        {
            // Remove inactive entities
            _entities.RemoveAll(e => !e.IsActive);

            // Update Systems
            _inputSystem.Update(_entities, deltaTime);
            _enemyAISystem.Update(_entities, deltaTime);
            _physicsSystem.Update(_entities, deltaTime);
            _movementSystem.Update(_entities, deltaTime);
            _combatSystem.Update(_entities, deltaTime);
            _gameplaySystem.Update(_entities, deltaTime);
        }

        public void Render(Graphics g)
        {
            _renderSystem.Render(_entities, g);
            _particleRenderSystem.Render(_entities, g);
        }
        
        public List<Entity> GetEntities() => _entities;
    }
}
