using Code.Combat;
using Code.Combat.DamageCasters;
using Code.Core.StatSystem;
using UnityEngine;

namespace Code.Entities
{
    public abstract class EntityAttackCompo : MonoBehaviour, IEntityComponent, IAfterInitialize
    {
        protected Entity _entity;
        protected EntityAnimatorTrigger _animatorTrigger;
        protected DamageCompo _damageCompo;
        
        [SerializeField] protected StatSO physicalDamageStat;
        
        [SerializeField] protected DamageCaster damageCaster;
        
        public virtual void Initialize(Entity entity)
        {
            _entity = entity;
            
            _animatorTrigger = entity.GetCompo<EntityAnimatorTrigger>();  
            _damageCompo = entity.GetCompo<DamageCompo>();
        }

        public virtual void AfterInitialize()
        {
            _animatorTrigger.OnDamageCastTrigger += HandleDamageCasterTrigger;
        }

        protected virtual void OnDisable()
        {
            _animatorTrigger.OnDamageCastTrigger -= HandleDamageCasterTrigger;
        }

        protected virtual void HandleDamageCasterTrigger()
        {
            AttackDataSO attackData = GetCurrentAttackData();
            DamageData damageData = _damageCompo.CalculateDamage(physicalDamageStat, attackData);
            Vector3 position = damageCaster.transform.position;
            
            damageCaster.CastDamage(damageData, position, _entity.transform.forward, attackData);
        }

        public abstract AttackDataSO GetCurrentAttackData();
    }
}