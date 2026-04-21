using Code.Core.EventSystems;
using Code.Core.StatSystem;
using Code.Entities;
using UnityEngine;

namespace Code.Combat
{
    public class EntityHealth : MonoBehaviour, IEntityComponent, IAfterInitialize, IDamageable
    {
        protected Entity _entity;
        protected ActionData _actionData;
        protected EntityStatCompo _statCompo;

        [SerializeField] protected StatSO healthStat;
        [SerializeField] protected float maxHealth;
        protected float _currentHealth;

        public virtual float CurrentHealth
        {
            get => _currentHealth;
            protected set => _currentHealth = Mathf.Clamp(value, 0, maxHealth);
        }

        public float MaxHealth => maxHealth;
        public bool IsInvincible { get; set; }

        public void Initialize(Entity entity)
        {
            _entity = entity;
            _actionData = entity.GetCompo<ActionData>();
            _statCompo = entity.GetCompo<EntityStatCompo>();
        }

        public virtual void AfterInitialize()
        {
            StatSO targetStat = _statCompo.GetStat(healthStat);
            Debug.Assert(targetStat != null, $"{healthStat.statName} does not exist");
            targetStat.BaseValue = maxHealth;
            targetStat.OnValueChanged += HandleHealthChange;
            CurrentHealth = maxHealth = targetStat.Value;
        }

        protected virtual void OnDestroy()
        {
            StatSO targetStat = _statCompo.GetStat(healthStat);
            Debug.Assert(targetStat != null, $"{healthStat.statName} does not exist");

            targetStat.OnValueChanged -= HandleHealthChange;
        }

        private void HandleHealthChange(StatSO stat, float currentValue, float previousValue)
        {
            float changed = currentValue - previousValue;
            maxHealth = currentValue;

            if (changed > 0)
            {
                CurrentHealth = Mathf.Clamp(_currentHealth + changed, 0, maxHealth);
            }
            else
            {
                CurrentHealth = Mathf.Clamp(currentValue, 0, maxHealth);
            }
        }

        public void ApplyDamage(DamageData damageData, Vector3 hitPoint, Vector3 hitNormal, AttackDataSO attackData,
            Entity dealer)
        {
            if (IsInvincible || _entity.IsDead) return;

            _actionData.HitPoint = hitPoint;
            _actionData.HitNormal = hitNormal;

            CurrentHealth = Mathf.Clamp(_currentHealth - damageData.damage, 0, maxHealth);

            if (_currentHealth <= 0)
            {
                _entity.OnDeathEvent?.Invoke();
                return;
            }

            _entity.OnHitEvent?.Invoke();
        }
    }
}