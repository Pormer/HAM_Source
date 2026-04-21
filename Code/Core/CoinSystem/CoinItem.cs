using System.Collections;
using Code.Core.EventSystems;
using PmLib.ObjectPool.Runtime;
using UnityEngine;
using UnityEngine.Events;
using IPoolable = PmLib.ObjectPool.Runtime.IPoolable;

namespace Code.Core.CoinSystem
{
    public class CoinItem : MonoBehaviour, IPoolable
    {
        public UnityEvent OnCollectCoin;
        [SerializeField] private GameEventChannelSO pointChannel;
        private Collider _col;
        private Rigidbody _rigid;
        private bool _alreadyCollected;
        
        [field: SerializeField] public PoolingItemSO PoolingType { get; private set; }
        public GameObject GameObject => gameObject;

        private Pool _myPool;
        
        private void Awake()
        {
            _col = GetComponent<Collider>();
            _rigid = GetComponent<Rigidbody>();
        }

        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
        }

        public void ResetItem()
        {
            _rigid.useGravity = true;
            _col.enabled = true;
            _alreadyCollected = false;
            transform.position = new Vector3(0, 0);
        }

        private void AddCoin()
        {
            var evt = PointEvents.AddCoinEvent;
            evt.coinCount = 1;
            pointChannel.RaiseEvent(evt);
        }

        public void Collect(Transform collector, float magneticPower)
        {
            if (_alreadyCollected) return;
            _col.enabled = false;
            _rigid.useGravity = false;
            _alreadyCollected = true;

            StartCoroutine(CollectCoroutine(collector, magneticPower));
        }

        private IEnumerator CollectCoroutine(Transform collector, float magneticPower)
        {
            float distance = Vector3.Distance(transform.position, collector.position);
            float time = distance / magneticPower;
            float currentTime = 0;
            
            Vector3 startPosition = transform.position;

            while (currentTime <= time)
            {
                currentTime += Time.deltaTime;
                float t = currentTime / time;
                transform.position = Vector3.Lerp(startPosition, collector.position, t * t * t);
                yield return null;
            }

            OnCollectCoin?.Invoke();
            AddCoin();
            _myPool.Push(this);
        }

        public void AddForce(Vector3 force)
        {
            _rigid.AddForce(force, ForceMode.Impulse);
        }
    }
}