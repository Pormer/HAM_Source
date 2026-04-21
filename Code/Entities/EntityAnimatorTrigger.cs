using System;
using UnityEngine;

namespace Code.Entities
{
    public class EntityAnimatorTrigger : MonoBehaviour, IEntityComponent
    {
        private Entity _entity;
        
        public event Action OnAnimationEndTrigger;
        public event Action OnDamageCastTrigger;
        public event Action<bool> OnManualRotationTrigger;

        public void Initialize(Entity entity)
        {
            _entity = entity;
        }
        
        private void AnimationEnd() => OnAnimationEndTrigger?.Invoke();
        private void AttackDamageTrigger() => OnDamageCastTrigger?.Invoke();
        private void StartManualRotation() => OnManualRotationTrigger?.Invoke(true);
        private void EndManualRotation() => OnManualRotationTrigger?.Invoke(false);
    }
}