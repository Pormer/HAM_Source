using Code.Combat;
using Code.Combat.DamageCasters;
using PmLib.ObjectPool.Runtime;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Enemies.Boss
{
    public class BossBullet : MonoBehaviour, IPoolable
    {
        public UnityEvent OnHitEvent;
        
        [field: SerializeField] public PoolingItemSO PoolingType { get; private set; }

        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private float moveSpeed = 10f;
        [SerializeField] private AttackDataSO attackData;
        public GameObject GameObject => gameObject;

        private Vector3 moveDirection;
        private Pool _myPool;

        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
        }

        public void ResetItem()
        {
            transform.position = Vector3.zero;
            moveDirection = Vector3.zero;
        }

        public void Initialize(Vector3 direction)
        {
            moveDirection = direction.normalized;
        }

        void Update()
        {
            transform.position += moveDirection * (moveSpeed * Time.deltaTime);
        }
        
        private void OnCollisionEnter(Collision other)
        {
            if (other.collider.TryGetComponent(out IDamageable damageable))
            {
                DamageData damageData = new DamageData { damage = 1f, isCritical = false };
                
                //데미지 주기
                Vector3 position = transform.position;
                Vector3 direction = transform.forward;
                damageCaster.CastDamage(damageData, position, direction, attackData);

                OnHitEvent?.Invoke();
                
                //풀에 넣기
                _myPool.Push(this);
            }

            if (other.gameObject.layer == LayerMask.NameToLayer("Wall"))
            {
                _myPool.Push(this);
            }
        }
    }
}