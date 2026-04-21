using Blade.Effects;
using Code.Combat;
using DG.Tweening;
using PmLib.ObjectPool.Runtime;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Enemies.Boss
{
    public class MeteoriteBullet : MonoBehaviour, IPoolable
    {
        public UnityEvent OnMeteoriteHit;
        public UnityEvent OnMeteoriteWarning;

        [field: SerializeField] public PoolingItemSO PoolingType { get; private set; }

        [SerializeField] private PoolingItemSO effectPoolItem;
        [SerializeField] private PoolManagerSO poolM;

        [SerializeField] private float meteoriteRadius;
        [SerializeField] private Transform warningChecker;
        [SerializeField] LayerMask wantEnemyLayer;
        [SerializeField] private AttackDataSO attackData;

        [SerializeField] private float coolTime = 2f;

        public GameObject GameObject => gameObject;

        private Pool _myPool;
        private Collider[] _colliders;

        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
        }

        public void ResetItem()
        {
            _colliders = new Collider[1];
        }

        public void MeteoriteAttack()
        {
            warningChecker.localScale = Vector3.zero;

            OnMeteoriteWarning?.Invoke();
            warningChecker.DOScale(meteoriteRadius * 2, coolTime).OnComplete(() =>
            {
                var col = Physics.OverlapSphereNonAlloc(transform.position, meteoriteRadius, _colliders,
                    wantEnemyLayer);
                OnMeteoriteHit?.Invoke();

                var item = poolM.Pop(effectPoolItem) as PoolingEffect;
                item.PlayVFX(transform.position, Quaternion.identity);

                if (col > 0)
                {
                    if (_colliders[0].TryGetComponent(out IDamageable damageable))
                    {
                        DamageData damageData = new DamageData() { damage = 1, isCritical = false };

                        Vector3 point = _colliders[0].transform.position;
                        Vector3 normal = _colliders[0].transform.position - transform.position;
                        damageable.ApplyDamage(damageData, point, normal, attackData, null);
                    }
                }

                warningChecker.localScale = Vector3.zero;


                DOVirtual.DelayedCall(1, () =>
                {
                    poolM.Push(item);
                    _myPool.Push(this);
                });
            });
        }
    }
}