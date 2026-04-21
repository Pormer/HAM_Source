using System;
using Code.Combat;
using Code.Combat.DamageCasters;
using PmLib.ObjectPool.Runtime;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Enemies.EvilMages
{
    public class EvilMageBullet : MonoBehaviour, IPoolable
    {
        public UnityEvent OnHitEvent;
        
        [field: SerializeField] public PoolingItemSO PoolingType { get; private set; }
        public GameObject GameObject => gameObject;
        private Pool _myPool;

        private float _reversalValue;
        
        private float _timeElapsed;
        [SerializeField] private float _speed = 5f;
        [SerializeField] private float _waveFrequency = 5f;
        [SerializeField] private float _amplitude = 1.5f;

        [SerializeField] private DamageCaster damageCaster;

        private AttackDataSO _attackData;
        private DamageData _damageData;
        
        private Vector3 _startPosition;
        private Vector3 _forwardDirection;
        private Vector3 _waveAxis;

        public void InitBullet(float reversal, AttackDataSO attackData, DamageData damageData)
        {
            _attackData = attackData;
            _damageData = damageData;
            
            _reversalValue = reversal;
            _startPosition = transform.position;

            _forwardDirection = transform.forward.normalized;
            _waveAxis = transform.right.normalized;
        }

        private void Update()
        {
            _timeElapsed += Time.deltaTime;

            float waveOffset = Mathf.Sin(_timeElapsed * _waveFrequency * _reversalValue) * _amplitude;
            Vector3 forwardMovement = _forwardDirection * (_timeElapsed * _speed);
            Vector3 sideMovement = _waveAxis * waveOffset;

            transform.position = _startPosition + forwardMovement + sideMovement;
        }

        private void OnCollisionEnter(Collision other)
        {
            if (other.collider.TryGetComponent(out IDamageable damageable))
            {
                //데미지 주기
                Vector3 position = transform.position;
                Vector3 direction = transform.forward;
                damageCaster.CastDamage(_damageData, position, direction, _attackData);
                
                OnHitEvent?.Invoke();
                
                //풀에 넣기
                _myPool.Push(this);
            }

            if (other.gameObject.layer == LayerMask.NameToLayer("Wall"))
            {
                OnHitEvent?.Invoke();
                
                _myPool.Push(this);
            }
        }

        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
        }

        public void ResetItem()
        {
            _timeElapsed = 0;
        }
    }
}