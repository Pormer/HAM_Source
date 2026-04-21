using Code.Combat;
using Code.Combat.DamageCasters;
using Code.Core.EventSystems;
using Code.Core.StatSystem;
using Code.Entities;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Players
{
    public class PlayerAttackCompo : EntityAttackCompo
    {
        public UnityEvent OnAttackEvent;

        [SerializeField] private GameEventChannelSO saveChannel;

        [Header("attack datas"), SerializeField]
        private AttackDataSO[] attackDataList;

        [SerializeField] private StatSO attackSpeedStat;
        [SerializeField] private StatSO attackPowerStat;

        [SerializeField] private float comboWindow;

        private EntityAnimator _entityAnimator;
        private EntityStatCompo _statCompo;

        private readonly int _attackSpeedHash = Animator.StringToHash("ATTACK_SPEED");
        private readonly int _comboCounterHash = Animator.StringToHash("COMBO_COUNTER");

        private float _attackSpeed = 1f;
        private float _attackPower;
        private float _lastAttackTime;

        public int ComboCounter { get; set; } = 0;

        public float AttackSpeed
        {
            get => _attackSpeed;
            set
            {
                _attackSpeed = value;
                _entityAnimator.SetParam(_attackSpeedHash, _attackSpeed);
            }
        }

        public float AttackPower
        {
            get => _attackPower;
            set
            {
                _attackPower = value;

                var evt = SaveEvents.SavePlayerAttackPowerEvent;
                evt.playerAttackPower = (int)value;
                saveChannel.RaiseEvent(evt);
            }
        }

        public bool UseMouseDirection
        {
            get => !Application.isMobilePlatform;
        }

        public override void Initialize(Entity entity)
        {
            base.Initialize(entity);

            _entityAnimator = entity.GetCompo<EntityAnimator>();
            _statCompo = entity.GetCompo<EntityStatCompo>();
        }

        public override void AfterInitialize()
        {
            base.AfterInitialize();

            saveChannel.AddListener<LoadTempDataEvent>(HandleLoadTempData);

            StatSO speedStat = _statCompo.GetStat(attackSpeedStat);
            Debug.Assert(speedStat != null, $"{attackSpeedStat.statName} does not exist");
            speedStat.OnValueChanged += HandleAttackSpeedChange;
            AttackSpeed = speedStat.Value;

            StatSO powerStat = _statCompo.GetStat(attackPowerStat);
            Debug.Assert(powerStat != null, $"{attackSpeedStat.statName} does not exist");
            powerStat.OnValueChanged += HandleAttackPowerChange;
            _attackPower = powerStat.Value;
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            saveChannel.RemoveListener<LoadTempDataEvent>(HandleLoadTempData);

            StatSO target = _statCompo.GetStat(attackSpeedStat);
            Debug.Assert(target != null, $"{attackSpeedStat.statName} does not exist");
            target.OnValueChanged -= HandleAttackSpeedChange;

            StatSO powerStat = _statCompo.GetStat(attackPowerStat);
            Debug.Assert(powerStat != null, $"{attackSpeedStat.statName} does not exist");
            powerStat.OnValueChanged -= HandleAttackPowerChange;
        }

        private void HandleAttackSpeedChange(StatSO stat, float currentValue, float previousValue)
        {
            AttackSpeed = currentValue;
        }

        private void HandleAttackPowerChange(StatSO stat, float currentValue, float previousValue)
        {
            AttackPower = currentValue;
        }

        private void HandleLoadTempData(LoadTempDataEvent evt)
        {
            StatSO powerStat = _statCompo.GetStat(attackPowerStat);
            powerStat.BaseValue = evt.playerAttackPower;
        }

        public void Attack()
        {
            bool comboCounterOver = ComboCounter > 2;
            bool comboWindowExhaust = Time.time >= _lastAttackTime + comboWindow;
            if (comboCounterOver || comboWindowExhaust)
            {
                ComboCounter = 0;
            }

            _entityAnimator.SetParam(_comboCounterHash, ComboCounter);

            OnAttackEvent?.Invoke();
        }

        public void EndAttack()
        {
            ComboCounter++;
            _lastAttackTime = Time.time;
        }

        public override AttackDataSO GetCurrentAttackData()
        {
            Debug.Assert(attackDataList.Length > ComboCounter, "Combo counter is out of range");
            return attackDataList[ComboCounter];
        }

        public void ResetAttackPower()
        {
            StatSO powerStat = _statCompo.GetStat(attackPowerStat);
            AttackPower = powerStat.Value;
        }
    }
}