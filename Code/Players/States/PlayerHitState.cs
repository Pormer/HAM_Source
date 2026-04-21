using Code.Combat;
using Code.Entities;
using Code.FSM;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerHitState : PlayerState
    {
        private EntityHealth _healthCompo;
        
        public PlayerHitState(Entity entity, int animHash) : base(entity, animHash)
        {
            _healthCompo = _player.GetCompo<EntityHealth>(true);
        }

        public override void Enter()
        {
            base.Enter();
            _entityAnimTrigger.OnAnimationEndTrigger += HandleAnimationEnd;

            _healthCompo.IsInvincible = true;
            _mover.CanManualMovement = false;
        }

        public override void Update()
        {
            base.Update();
            if(_isTriggerCall)
                _player.ChangeState("IDLE");
        }

        public override void Exit()
        {
            _healthCompo.IsInvincible = false;
            _mover.CanManualMovement = true;
            _entityAnimTrigger.OnAnimationEndTrigger -= HandleAnimationEnd;
            base.Exit();
        }
        
        private void HandleAnimationEnd()
        {
            _isTriggerCall = true;
        }
    }
}