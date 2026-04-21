using Code.Entities;
using Code.FSM;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerDeathState : PlayerState
    {
        public PlayerDeathState(Entity entity, int animHash) : base(entity, animHash)
        {
        }

        public override void Enter()
        {
            base.Enter();

            _player.InputReader.EnablePlayerInput(false);
            _mover.CanMovement = false;
        }
    }
}