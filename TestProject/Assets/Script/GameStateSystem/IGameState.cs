namespace Script
{
    public interface IGameState
    {
        public void Setup(GameStateController gameStateController);
        public void Init();
        public void Teardown();
    }
}