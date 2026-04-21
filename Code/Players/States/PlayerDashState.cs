using Code.Combat;
using Code.Entities;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerDashState : PlayerCanActionState
    {
        public PlayerDashState(Entity entity, int animHash) : base(entity, animHash)
        {
        }

        public override void Enter()
        {
            base.Enter();
            _mover.StopImmediately();
            _mover.CanManualMovement = false;
            _mover.CanMovement = false;
            _player.GetCompo<EntityHealth>(true).IsInvincible = true;
            
            Quaternion rotation = Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0);
            Vector2 inputDir = _player.InputReader.MovementDir;
            Vector3 inputDirTo3 = rotation * new Vector3(inputDir.x, 0, inputDir.y);
            Vector3 forwardDir = _player.transform.forward;
            Vector3 dashDirection = inputDirTo3.magnitude > 0.05f ? inputDirTo3.normalized : forwardDir;
            
            _dashCompo.Dash(dashDirection).OnComplete(EndDash);
        }

        private void EndDash()
        {
            _player.ChangeState("IDLE");
        }

        public override void Exit()
        {
            _player.GetCompo<EntityHealth>(true).IsInvincible = false;
            _mover.CanManualMovement = true;
            _mover.CanMovement = true;

            base.Exit();
        }
    }
}