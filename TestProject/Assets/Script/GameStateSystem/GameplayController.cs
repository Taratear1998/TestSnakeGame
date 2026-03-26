using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Script
{
    public class GameplayController : MonoBehaviour
    {
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private GameObject playerPartPrefab;
        [SerializeField] private GameObject targetPrefab;

        [SerializeField] private GameObject playerHolderGameObject;
        [SerializeField] private GameObject targetHolderGameObject;
        
        [SerializeField] private Button increaseSpeedButton;
        [SerializeField] private Button decreaseSpeedButton;
        
        private GameplayStateController _gameplayStateController;

        private Vector2 _defaultPositionRef = new Vector2(-337.5f,-337.5f);

        private bool _isPlaying;

        private PlayerController _currentPlayer;
        private GameObject _currentTarget;
        
        private Vector2 _startGrid;

        private void Awake()
        {
            increaseSpeedButton.onClick.AddListener(() => OnChangeMoveSpeed(1));
            decreaseSpeedButton.onClick.AddListener(() => OnChangeMoveSpeed(-1));
        }

        private void OnChangeMoveSpeed(int value)
        {
            ConstantData.MoveSpeedIndex += value;
            if (ConstantData.MoveSpeedIndex < 0)
                ConstantData.MoveSpeedIndex = 0;
            
            ConstantData.MoveSpeed = Global.DefaultMoveSpeed + (ConstantData.MoveSpeedIndex * Global.MoveSpeedPerIndex);

            Debug.LogError(ConstantData.MoveSpeed);
        }

        public void Setup(GameplayStateController gameplayStateController)
        {
            _gameplayStateController = gameplayStateController;
        }

        public void SetupGameplay()
        {
            SpawnPlayer();
            SpawnTarget();

            _isPlaying = true;
        }

        private void SpawnPlayer()
        {
            var newPlayer = Instantiate(playerPrefab, playerHolderGameObject.transform);
            var playerRect = newPlayer.GetComponent<RectTransform>();

            var randomX = Random.Range(0, Global.BoardSize);
            var randomY = Random.Range(0, Global.BoardSize);
            
            _startGrid = new Vector2(randomX, randomY);

            var startPosition= _defaultPositionRef + (new Vector2(randomX,randomY) * Global.DistancePerGrid);

            playerRect.anchoredPosition = startPosition;
            
            _currentPlayer = newPlayer.GetComponent<PlayerController>();
            _currentPlayer.Setup(this, startPosition);
        }

        private void SpawnTarget()
        {
            var newTarget = Instantiate(targetPrefab, targetHolderGameObject.transform);
            var targetRect = newTarget.GetComponent<RectTransform>();

            var randomX = Random.Range(0, Global.BoardSize);
            var randomY = Random.Range(0, Global.BoardSize);

            while (new Vector2(randomX,randomY) == _startGrid)
            {
                randomX = Random.Range(0, Global.BoardSize);
                randomY = Random.Range(0, Global.BoardSize);
            }
            
            targetRect.anchoredPosition =  _defaultPositionRef + (new Vector2(randomX,randomY) * Global.DistancePerGrid);

            _currentTarget = newTarget;
        }

        public void OnHitTarget()
        {
            ConstantData.CurrentScore++;
            _gameplayStateController.UpdateScore();
            
            ClearTarget();

            SpawnNewPlayerPart();
            
            SpawnTarget();
        }

        private void SpawnNewPlayerPart()
        {
            var newPlayerPart = Instantiate(playerPartPrefab, playerHolderGameObject.transform);

            _currentPlayer.HandleAddNewPart(newPlayerPart);
        }

        public void OnHitSelf()
        {
            OnFinishGameplay();
        }

        public void OnHitObstacle()
        {
            OnFinishGameplay();
        }
        
        private void OnFinishGameplay()
        {
            _isPlaying = false;

            if (ConstantData.CurrentScore > ConstantData.CurrentHighScore)
            {
                ConstantData.CurrentHighScore = ConstantData.CurrentScore;
                SaveController.SaveHighScore();
            }
            
            _gameplayStateController.OnFinishGameplay();
        }

        public void ClearScene()
        {
            ClearPlayer();
            ClearTarget();
        }

        private void ClearPlayer()
        {
            if (_currentPlayer == null) return;
            
            _currentPlayer.ClearPart();
            
            Destroy(_currentPlayer.gameObject);
            _currentPlayer = null;
        }

        private void ClearTarget()
        {
            if (_currentTarget == null) return;
            
            Destroy(_currentTarget);
            _currentTarget = null;
        }
    }
}