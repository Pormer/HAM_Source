using System;
using Code.Core.EventSystems;
using Code.Entities;
using UnityEngine;

namespace Code.Players
{
    public class PlayerMover : MonoBehaviour, IEntityComponent
    {
        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private float rotationSpeed = 12f;
        [SerializeField] private CharacterController characterController;

        public bool CanManualMovement { get; set; } = true;
        private bool _canMovement = true;

        public bool CanMovement
        {
            get => _canMovement;
            set
            {
                characterController.enabled = value;
                _canMovement = value;
            }
        }
        
        [SerializeField] private float _moveSpeed = 8f;
        private Vector3 _autoMovement;
        public bool IsGround => characterController.isGrounded;

        private Vector3 _velocity;
        public Vector3 Velocity => _velocity;
        
        private float _verticalVelocity;
        private Vector3 _movementDirection;

        private Entity _player;
        private Camera _camera;

        private void Start()
        {
            _camera = Camera.main;
        }

        public void Initialize(Entity entity)
        {
            _player = entity;
        }

        public void SetMovementDirection(Vector2 movementInput)
        {
            _movementDirection = new Vector3(movementInput.x, 0, movementInput.y).normalized; 
        }

        private void FixedUpdate()
        {
            if (!CanMovement) return;
            CalculateMovement();
            ApplyGravity();
            Move();
        }

        private void CalculateMovement()
        {
            if (CanManualMovement)
            {
                float yaw = _camera.transform.eulerAngles.y;
                _velocity = Quaternion.Euler(0, yaw, 0) * _movementDirection;
                _velocity *= _moveSpeed * Time.fixedDeltaTime;    
            }
            else
            {
                _velocity = _autoMovement * Time.fixedDeltaTime;
            }

            if (_velocity.magnitude > 0)
            {
                Quaternion look = Quaternion.LookRotation(_velocity);
                SmoothRotation(look);
            }
        }
        
        private void ApplyGravity()
        {
            if (IsGround && _verticalVelocity < 0)
                _verticalVelocity = -0.03f; //살짝 아래로 당겨주는 힘
            else
                _verticalVelocity += gravity * Time.fixedDeltaTime;
            
            _velocity.y = _verticalVelocity;
        }
        
        private void Move()
        {
            characterController.Move(_velocity);
        }
        
        public void StopImmediately()
        {
            _movementDirection = Vector3.zero;
        }

        public void SetAutoMovement(Vector3 autoMovement) => _autoMovement = autoMovement;

        private void SmoothRotation(Quaternion targetRotation)
        {
            Transform parent = _player.transform;
            parent.rotation = Quaternion.Lerp(parent.rotation, targetRotation, Time.fixedDeltaTime * rotationSpeed);
        }
    }
}