using Blade.Effects;
using Code.Entities;
using DG.Tweening;
using PmLib.Dependencies;
using PmLib.ObjectPool.Runtime;
using UnityEngine;

namespace Code.Feedbacks
{
    public class PlayHitEffectVFXFeedback : Feedback
    {
        [SerializeField] private PoolingItemSO effectItem;
        [SerializeField] private float playDuration = 0.5f;

        [SerializeField] private Transform targetTrm;

        [SerializeField] private PoolManagerSO poolM;

        private PoolingEffect _effect;

        public override void CreateFeedback()
        {
            _effect = poolM.Pop(effectItem) as PoolingEffect;

            _effect.PlayVFX(targetTrm.position, Quaternion.identity);

            DOVirtual.DelayedCall(playDuration, StopFeedback);
        }

        public override void StopFeedback()
        {
            if (!_effect) return;
            poolM.Push(_effect);
        }
    }
}