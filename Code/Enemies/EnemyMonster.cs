using Code.Combat;
using Code.Entities;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Enemies
{
    public abstract class EnemyMonster : Enemy, IKnockBackable
    {
        public UnityEvent<Vector3, float> OnKnockBackEvent;
        
        protected override void Start()
        {
            base.Start();
            _stateChangeChannel = GetBlackboardVariable<StateChange>("StateChannel").Value;
        }
        
        public void HandleHitEvent()
        {
            _stateChangeChannel.SendEventMessage((EnemyStateType.HIT));
        }

        public void HandleDeathEvent()
        {
            if(IsDead) return;

            IsDead = true;
            _stateChangeChannel.SendEventMessage((EnemyStateType.DEAD));
        }
        
        public void KnockBack(Vector3 force, float duration)
        {
            OnKnockBackEvent?.Invoke(force, duration);
        }
    }
}