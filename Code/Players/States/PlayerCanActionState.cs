using Code.Entities;
using Code.Items;
using UnityEngine;

namespace Code.Players.States
{
    public abstract class PlayerCanActionState : PlayerState
    {
        protected PlayerDashCompo _dashCompo;
        protected ItemCollector _itemCol;
        
        public PlayerCanActionState(Entity entity, int animHash) : base(entity, animHash)
        {
            _dashCompo = entity.GetCompo<PlayerDashCompo>();
            _itemCol = entity.GetCompo<ItemCollector>();
        }
        
        public override void Enter()
        {
            base.Enter();

            _player.InputReader.OnDashPressed += HandleDashEvent;
            
            _player.InputReader.OnAttackPressed += HandleAttackEvent;
            _player.InputReader.OnUseItemPressed += HandleUseItemPressed;
            _player.InputReader.OnUseItemReleased += HandleUseItemReleased;
        }

        public override void Exit()
        {
            _player.InputReader.OnDashPressed -= HandleDashEvent;
            _player.InputReader.OnAttackPressed -= HandleAttackEvent;
            _player.InputReader.OnUseItemPressed -= HandleUseItemPressed;
            _player.InputReader.OnUseItemReleased -= HandleUseItemReleased;
            base.Exit();
        }

        private void HandleDashEvent()
        {
            if (_dashCompo.CanUseDash)
            {
                _player.ChangeState("DASH");
            }
        }
        
        private void HandleAttackEvent()
        {
            _player.ChangeState("ATTACK");
        }
        
        private void HandleUseItemPressed()
        {
            if(_itemCol.CanUseItem)
                _player.ChangeState("USE_ITEM");
        }
        
        private void HandleUseItemReleased()
        {
            _player.ChangeState("IDLE");
        }
    }
}