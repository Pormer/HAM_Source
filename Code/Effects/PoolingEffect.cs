using System;
using DG.Tweening;
using PmLib.ObjectPool.Runtime;
using UnityEngine;

namespace Blade.Effects
{
    public class PoolingEffect : MonoBehaviour, IPoolable
    {
        [field: SerializeField] public PoolingItemSO PoolingType { get; private set; }
        public GameObject GameObject => gameObject;

        private Pool _myPool;
        [SerializeField] private GameObject effectObject;
        private IPlayableVFX _playableVFX;
        
        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
            _playableVFX = effectObject.GetComponent<IPlayableVFX>();
        }

        public void ResetItem()
        {
            DOVirtual.DelayedCall(4, () => _myPool.Push(this));
        }

        private void OnDisable()
        {
            DOTween.Kill(this);
        }

        private void OnValidate()
        {
            if(effectObject == null) return;
            _playableVFX = effectObject.GetComponent<IPlayableVFX>();
            if (_playableVFX == null)
            {
                Debug.LogError($"The effect object {effectObject.name} does not implement IPlayableVFX.");
                effectObject = null;
            }
        }

        public void PlayVFX(Vector3 hitPoint, Quaternion rotation)
        {
            _playableVFX.PlayVfx(hitPoint, rotation);
        }

        public void StopVFX()
        {
            _playableVFX.StopVfx();
        }
    }
}