using System;
using System.Collections;
using Code.Combat;
using DG.Tweening;
using PmLib.ObjectPool.Runtime;
using UnityEngine;

namespace Code.Enemies.Boss
{
    public class ShockWave : MonoBehaviour, IPoolable
    {
        private static readonly int RadiusHash = Shader.PropertyToID("_Radius");
        [field: SerializeField] public PoolingItemSO PoolingType { get; private set; }

        [SerializeField] private MeshRenderer waveRenderer;
        [SerializeField] private AttackDataSO attackData;
        [SerializeField] private LayerMask wantEnemyLayer;
        [SerializeField] private float maxRadius = 100;
        [SerializeField] private float duration = 5;

        private float _radius;
        public GameObject GameObject => gameObject;

        private Pool _myPool;

        private Collider[] _colOut;
        private Collider[] _colIn;
        
        private Material _material;

        private bool _isTrigger;

        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
            
            _material = waveRenderer.material;
        }

        public void ResetItem()
        {
            _isTrigger = false;


            _colIn = new Collider[1];
            _colOut = new Collider[1];
            
            StartCoroutine(WaveScaleUpCoroutine(duration));
        }

        IEnumerator WaveScaleUpCoroutine(float duration)
        {
            float curTime = 0f;

            while (curTime < duration)
            {
                curTime += Time.deltaTime;
                float t = Mathf.Clamp01(curTime / duration);

                //OutCubic
                float easeT = 1 - Mathf.Pow(1 - t, 3);
                _radius = Mathf.Lerp(0, maxRadius, easeT);
                yield return null;
            }

            _radius = maxRadius;
            _myPool.Push(this);
        }

        private void LateUpdate()
        {
            Attack();
            Wave();
        }

        private void Wave()
        {
            _material.SetFloat(RadiusHash, (_radius / maxRadius) * 0.5f);
        }

        private void Attack()
        {
            if (_isTrigger) return;
            
            int inShockCnt = Physics.OverlapSphereNonAlloc(transform.position, _radius - 2, _colIn, wantEnemyLayer);
            int outShockCnt = Physics.OverlapSphereNonAlloc(transform.position, _radius, _colOut, wantEnemyLayer);

            if (outShockCnt > 0 && inShockCnt <= 0)
            {
                if (_colOut[0].TryGetComponent(out IDamageable damageable))
                {
                    DamageData damageData = new DamageData() { damage = 1, isCritical = false };

                    Vector3 point = _colOut[0].transform.position;
                    Vector3 normal = _colOut[0].transform.position - transform.position;
                    damageable.ApplyDamage(damageData, point, normal, attackData, null);
                    _isTrigger = true;
                }
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, maxRadius);
            
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, _radius);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _radius - 1);
        }
    }
}