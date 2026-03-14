using UnityEngine;
using System.Collections.Generic;

public class GameBootstrapper : MonoBehaviour
{
    [SerializeField] private GameController gameController;
    [SerializeField] private UIGame uiGame;

    private void Awake()
    {
        var gameService = new GameService();

        var states = new Dictionary<GameStateType, IGameState>
        {
            { GameStateType.Playing,  new PlayingState(gameService)  },
            { GameStateType.GameOver, new GameOverState(gameService) }
        };

        var stateMachine = new GameStateMachine(states);
        gameService.SetStateMachine(stateMachine);

        gameController.Initialize(gameService, uiGame);

        stateMachine.ChangeState(GameStateType.Playing);

        gameController.SpawnPieces();
    }
}
