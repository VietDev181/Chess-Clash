public class GameOverState : IGameState
{
    private readonly GameService gameService;

    public GameOverState(GameService service)
    {
        gameService = service;
    }

    public void Enter() { }

    public void Exit() { }

    public void Update() { }
}
