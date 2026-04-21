using Ami.BroAudio;
using DG.Tweening;
using PmLib.ObjectPool.Runtime;
using UnityEngine;

namespace Code.Core.SoundSystem
{
    public class SoundPlayer : MonoBehaviour, IPoolable
    {
        [field: SerializeField] public PoolingItemSO PoolingType { get; private set; }
        [SerializeField] private float duration = 5f;
        public GameObject GameObject => gameObject;
        private Pool _myPool;


        public void PlaySound(SoundID clip)
        {
            BroAudio.Play(clip);

            DOVirtual.DelayedCall(duration, () => _myPool.Push(this));
        }

        public void StopSound(SoundID clip)
        {
            BroAudio.Stop(clip);
        }

        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
        }

        public void ResetItem()
        {
        }
    }
}