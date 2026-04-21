using Code.Entities;
using Code.Items;

namespace Code.Players.States
{
    public class PlayerUseItemState : PlayerCanActionState
    {
        public PlayerUseItemState(Entity entity, int animHash) : base(entity, animHash)
        {
        }

        public override void Enter()
        {
            base.Enter();
            _itemCol.OnCompleteEvent.AddListener(HandleCompleteUseItem);
            
            _mover.CanMovement = false;
            _itemCol.UseItem();
        }

        public override void Update()
        {
            base.Update();
            if(_isTriggerCall)
                _player.ChangeState("IDLE");
        }

        private void HandleCompleteUseItem()
        {
            _isTriggerCall = true;
        }

        public override void Exit()
        {
            _itemCol.BreakUseItem();
            _mover.CanMovement = true;
            
            _itemCol.OnCompleteEvent.RemoveListener(HandleCompleteUseItem);
            base.Exit();
        }
    }
}