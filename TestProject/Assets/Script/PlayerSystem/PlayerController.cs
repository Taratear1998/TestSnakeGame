using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Script
{
    public class PlayerController : MonoBehaviour
    {
        private PlayerInputController _playerInputController;
        private PlayerHitController _playerHitController;
        private GameplayController _gameplayController;
        
        private DirectionEnum _currentDirection;
        private DirectionEnum _currentNextDirection;

        private bool _isMoving;

        private float _currentTime = 1;

        private Vector2 _startPosition;
        private List<Vector2> _positionList = new  List<Vector2>();
        
        private List<RectTransform> _playerPartList = new List<RectTransform>();

        private void Awake()
        {
            var rectTransform = GetComponent<RectTransform>();
            _playerPartList.Add(rectTransform);

            _playerInputController = GetComponent<PlayerInputController>();
            _playerInputController.Setup(this);

            _playerHitController = GetComponent<PlayerHitController>();
            _playerHitController.Setup(this);
        }

        public void Setup(GameplayController gameplayController, Vector2 startPostion)
        {
            _gameplayController = gameplayController;

            _startPosition = startPostion;
            _positionList.Add(Vector2.zero);
        }
        
        private void FixedUpdate()
        {
            if (!_isMoving) return;
            
            if (_currentTime > 1)
            {
                HandleCheckDirection();
                    
                HandleQueueNewTargetPosition();
                    
                _currentTime = 0;
            }

            _currentTime += Time.deltaTime * ConstantData.MoveSpeed;

            for (var partIndex = 0; partIndex < _playerPartList.Count; partIndex++)
            {
                var targetPosition = _startPosition + (_positionList[_positionList.Count - (partIndex+1)] * Global.DistancePerGrid);
                
                _playerPartList[partIndex].anchoredPosition = Vector2.MoveTowards(_playerPartList[partIndex].anchoredPosition,
                    targetPosition, Global.DistancePerGrid*Time.deltaTime * ConstantData.MoveSpeed);
            }
        }

        private void HandleQueueNewTargetPosition()
        {
            var lastPosition = _positionList[_positionList.Count-1];

            var addX = 0;
            var addY = 0;
            
            switch (_currentDirection)
            {
                case DirectionEnum.Up:
                    addY = 1;
                    break;
                case DirectionEnum.Down:
                    addY = -1;
                    break;
                case DirectionEnum.Left:
                    addX = -1;
                    break;
                case DirectionEnum.Right:
                    addX = 1;
                    break;
            }

            var newPosition = lastPosition + new Vector2(addX, addY);

            _positionList.Add(newPosition);

            if (_positionList.Count > _playerPartList.Count+1)
            {
                _positionList.RemoveAt(0);
            }
        }

        public void SetNextDirection(DirectionEnum directionEnum)
        {
            if (!_isMoving)
            {
                _isMoving = true;
            }

            _currentNextDirection = directionEnum;
        }

        private void HandleCheckDirection()
        {
            switch (_currentDirection)
            {
                case DirectionEnum.Up:
                    if(_currentNextDirection == DirectionEnum.Down) return;
                    break;
                case DirectionEnum.Down:
                    if(_currentNextDirection == DirectionEnum.Up) return;
                    break;
                case DirectionEnum.Left:
                    if(_currentNextDirection == DirectionEnum.Right) return;
                    break;
                case DirectionEnum.Right:
                    if(_currentNextDirection == DirectionEnum.Left) return;
                    break;
            }
            
            _currentDirection = _currentNextDirection;
        }

        public void OnHitTarget()
        {
            _gameplayController.OnHitTarget();
        }

        public void OnHitSelf()
        {
            _isMoving = false;
            
            _gameplayController.OnHitSelf();
        }

        public void HandleAddNewPart(GameObject newPart)
        {
            var newPartRectTransform = newPart.GetComponent<RectTransform>();

            _playerPartList.Add(newPartRectTransform);
            
            var targetPosition = _startPosition + (_positionList[_positionList.Count - _playerPartList.Count] * Global.DistancePerGrid);

            newPartRectTransform.anchoredPosition = targetPosition;
        }

        public void ClearPart()
        {
            var tempList = new List<RectTransform>(_playerPartList);

            foreach (var part in tempList)
            {
                if(part.gameObject != gameObject)
                    Destroy(part.gameObject);
            }
            
            _playerPartList.Clear();
        }

        public void OnHitObstacle()
        {
            _isMoving = false;
            
            _gameplayController.OnHitObstacle();
        }
    }
}