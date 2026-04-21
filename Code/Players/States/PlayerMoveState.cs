using System.Collections;
using Code.Entities;
using Unity.Burst.Intrinsics;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerMoveState : PlayerCanActionState
    {
        private int _movePosXAnimHash;
        private int _movePosYAnimHash;
        
        public PlayerMoveState(Entity entity, int animHash) : base(entity, animHash)
        {
            _movePosXAnimHash = Animator.StringToHash("MoveX");
            _movePosYAnimHash = Animator.StringToHash("MoveY");
        }

        public override void Enter()
        {
            base.Enter();
        }

        public override void Update()
        {
            Vector2 direction = _player.InputReader.MovementDir;
            _mover.SetMovementDirection(direction);
            
            _entityAnim.SetParam(_movePosXAnimHash, direction.x);
            _entityAnim.SetParam(_movePosYAnimHash, direction.y);
            
            if (direction.magnitude < 0.1f)
            {
                _player.ChangeState("IDLE");
            }
        }

        public override void Exit()
        {
            base.Exit();
        }
    }
}