using Code.Entities;
using Code.FSM;

namespace Code.Players.States
{
    public abstract class PlayerState : EntityState
    {
        protected Player _player;
        protected PlayerMover _mover;
        
        public PlayerState(Entity entity, int animHash) : base(entity, animHash)
        {
            _player = entity as Player;
            _mover = entity.GetCompo<PlayerMover>();
        }
    }
}