using Code.Entities;
using UnityEngine;

namespace Code.Combat.DamageCasters
{
    public abstract class DamageCaster : MonoBehaviour, IEntityComponent
    {
        [SerializeField] protected LayerMask whatIsEnemy;
        protected Entity _owner;
        
        public void Initialize(Entity entity)
        {
            _owner = entity;
        }
        
        public abstract void CastDamage(DamageData damageData, Vector3 position, Vector3 direction, AttackDataSO attackData);
    }
}