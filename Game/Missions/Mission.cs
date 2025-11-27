namespace GalacticOdyssey.Game.Missions
{
    public abstract class Mission
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; protected set; }

        public abstract void Update(float deltaTime);
    }
}
