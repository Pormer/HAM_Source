using Code.Entities;

namespace Code.Players.States
{
    public class PlayerIdleState : PlayerCanActionState
    {
        public PlayerIdleState(Entity entity, int animHash) : base(entity, animHash)
        {
        }

        public override void Enter()
        {
            base.Enter();
            _mover.StopImmediately();
        }

        public override void Update()
        {
            base.Update();

            if (_player.InputReader.MovementDir.magnitude > 0.1f) 
                _player.ChangeState("MOVE");
        }
    }
}