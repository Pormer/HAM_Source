using Code.Combat;
using Code.Entities;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerAttackState : PlayerState
    {
        private PlayerAttackCompo _attackCompo;
        
        public PlayerAttackState(Entity entity, int animHash) : base(entity, animHash)
        {
            _attackCompo = entity.GetCompo<PlayerAttackCompo>();
        }

        public override void Enter()
        {
            base.Enter();
            _attackCompo.Attack();

            _mover.CanManualMovement = false;
            ApplyAttackData();
        }

        private void ApplyAttackData()
        {
            AttackDataSO currentAtkData = _attackCompo.GetCurrentAttackData();
            
            Vector3 playerDirection = GetPlayerDirection();
            _player.transform.rotation = Quaternion.LookRotation(playerDirection);
            
            Vector3 movementDir = playerDirection * currentAtkData.movementPower;
            _mover.SetAutoMovement(movementDir);
        }
        
        private Vector3 GetPlayerDirection()
        {
            if(!_attackCompo.UseMouseDirection)
                return _player.transform.forward;
            
            Vector3 targetPos = _player.InputReader.GetMouseWorldPosition();
            Vector3 direction = targetPos - _player.transform.position;
            direction.y = 0;
            return direction.normalized;
        }

        public override void Update()
        {
            base.Update();
            if (_isTriggerCall)
            {
                _player.ChangeState("IDLE");
            }
        }

        public override void Exit()
        {
            _attackCompo.EndAttack();
            _mover.CanManualMovement = true;
            _mover.StopImmediately();
            
            base.Exit();
        }
    }
}