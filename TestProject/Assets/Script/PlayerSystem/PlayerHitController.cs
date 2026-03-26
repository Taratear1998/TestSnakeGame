using System;
using UnityEngine;

namespace Script
{
    public class PlayerHitController : MonoBehaviour
    {
        private PlayerController _playerController;
        
        public void Setup(PlayerController playerController)
        {
            _playerController = playerController;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if(other.CompareTag("Target"))
                _playerController.OnHitTarget();
            else if(other.CompareTag("Player"))
                _playerController.OnHitSelf();
            else if(other.CompareTag("Obstacle"))
                _playerController.OnHitObstacle();
        }
    }
}