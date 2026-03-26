using System;
using UnityEngine;

namespace Script
{
    public class PlayerInputController : MonoBehaviour
    {
        private PlayerController _playerController;

        public void Setup(PlayerController playerController)
        {
            _playerController = playerController;
        }
        
        private void Update()
        {
            if(CheckPressKey(DirectionEnum.Up))
            {
                SetNextDirection(DirectionEnum.Up);
            }
            else if(CheckPressKey(DirectionEnum.Down))
            {
                SetNextDirection(DirectionEnum.Down);
            }
            else if (CheckPressKey(DirectionEnum.Left))
            {
                SetNextDirection(DirectionEnum.Left);
            }
            else if(CheckPressKey(DirectionEnum.Right))
            {
                SetNextDirection(DirectionEnum.Right);
            }
        }

        private bool CheckPressKey(DirectionEnum directionEnum)
        {
            var isPressKey = false;

            foreach (var keyCode in Global.InputDictionary[directionEnum])
            {
                if (!Input.GetKey(keyCode)) continue;
                    
                isPressKey = true;
            }

            return isPressKey;
        }

        private void SetNextDirection(DirectionEnum directionEnum)
        {
            _playerController.SetNextDirection(directionEnum);
        }
    }
}