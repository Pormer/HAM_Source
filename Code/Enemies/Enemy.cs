using System;
using Code.Entities;
using PmLib.ObjectPool.Runtime;
using Unity.Behavior;
using UnityEngine;

namespace Code.Enemies
{
    public class Enemy : Entity, IPoolable
    {
        [field: SerializeField] public EntityFinderSO PlayerFinder { get; protected set; }

        public BehaviorGraphAgent BtAgent => _btAgent;
        protected BehaviorGraphAgent _btAgent;
        
        protected StateChange _stateChangeChannel;

        #region attack section

        [field: SerializeField] public float DetectRange { get; private set; }
        [field: SerializeField] public float AttackRange { get; private set; }

        #endregion
        
        [field: SerializeField] public PoolingItemSO PoolingType { get; private set; }
        public GameObject GameObject => gameObject;

        public Pool MyPool => _myPool;
        private Pool _myPool;
        
        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
        }

        public void ResetItem()
        {
            IsDead = false;
            AfterInitializeCompo();
        }

        public void AfterResetItem()
        {
            GetCompo<NavMovement>().Agent.enabled = true;
            _btAgent.Restart();
        }

        private void OnDisable()
        {
            GetCompo<NavMovement>().Agent.enabled = false;
        }

        protected virtual void Start()
        {
            BlackboardVariable<Transform> target = GetBlackboardVariable<Transform>("Target");
            
            target.Value = PlayerFinder.target.transform;
        }

        protected override void AddComponent()
        {
            base.AddComponent();
            _btAgent = GetComponent<BehaviorGraphAgent>();
            Debug.Assert(_btAgent != null, $"{gameObject.name} does not have an BehaviorGraphAgent");
        }

        public BlackboardVariable<T> GetBlackboardVariable<T>(string key)
        {
            if (_btAgent.GetVariable(key, out BlackboardVariable<T> result))
                return result;
            return default;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, DetectRange);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, AttackRange);
        }
    }
}