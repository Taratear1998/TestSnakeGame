using System;
using UnityEngine;

namespace Script
{
    public class GameStateController : MonoBehaviour
    {
        [SerializeField] private MenuStateController menuStateController;
        [SerializeField] private GameplayStateController gameplayStateController;
        [SerializeField] private GameOverStateController gameOverStateController;
        
        private IGameState _currentGameState;

        private void Awake()
        {
            menuStateController.Setup(this);
            gameplayStateController.Setup(this);
            gameOverStateController.Setup(this);
            
            SaveController.LoadHighScore();
        }

        private void Start()
        {
            OnChangeGameState(GameStateEnum.MenuState);
        }

        public void OnChangeGameState(GameStateEnum targetGameState)
        {
            if(_currentGameState != null)
                _currentGameState.Teardown();
            
            switch (targetGameState)
            {
                case GameStateEnum.MenuState:
                    _currentGameState = menuStateController;
                    break;
                case GameStateEnum.GameplayState:
                    _currentGameState = gameplayStateController;
                    break;
                case GameStateEnum.GameOverState:
                    _currentGameState = gameOverStateController;
                    break;
            }

            if(_currentGameState != null)
                _currentGameState.Init();
            
            ConstantData.CurrentGameState = targetGameState;

            Debug.Log("Changed State to: " + ConstantData.CurrentGameState);
        }
    }
}