using System;
using Code.Entities;
using DG.Tweening;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Players
{
    public class PlayerDashCompo : MonoBehaviour, IEntityComponent
    {
        public UnityEvent OnDashEvent;
        
        [Header("Dash settings")] 
        [SerializeField] private float dashDistance;

        [SerializeField] private float dashTime;

        [Header("Obstacle check settings")] 
        [SerializeField] private Transform obstacleCheckerTrm;
        [SerializeField] private Vector2 obstacleCheckerSize;
        [SerializeField] private LayerMask whatIsObstacle;

        private Player _player;
        private Action _onCompleteAction;
        public bool CanUseDash { get; private set; } = true;

        public void Initialize(Entity entity)
        {
            _player = entity as Player;
        }

        public PlayerDashCompo Dash(Vector3 direction)
        {
            CanUseDash = false;
            
            Vector3 addRotationDirection = direction;
            
            Vector3 destination = _player.transform.position + addRotationDirection.normalized * dashDistance;
            float time = dashTime;

            if (CheckObstacleInFront(addRotationDirection, dashDistance, out float distance))
            {
                destination = _player.transform.position + addRotationDirection * distance;
                time = distance * dashTime / dashDistance;
            }

            _player.transform.DOMove(destination, time).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                _onCompleteAction?.Invoke();
                _onCompleteAction = null;

                CanUseDash = true;
            });
            
            OnDashEvent?.Invoke();

            return this;
        }

        private bool CheckObstacleInFront(Vector3 direction, float maxDistance, out float distance)
        {
            Vector3 center = obstacleCheckerTrm.position;
            Vector2 size = obstacleCheckerSize;

            bool isHit = Physics.BoxCast(center, size, direction,
                out RaycastHit hitInfo,
                Quaternion.LookRotation(direction),
                maxDistance,
                whatIsObstacle);
            
            distance = (isHit ? (hitInfo.distance > 0.5f ? hitInfo.distance - 0.5f : 0) : maxDistance);
            
            return isHit;
        }

        public PlayerDashCompo OnComplete(Action action)
        {
            _onCompleteAction = action;
            return this;
        }
    }
}