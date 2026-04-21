using Blade.Effects;
using Code.Entities;
using DG.Tweening;
using PmLib.Dependencies;
using PmLib.ObjectPool.Runtime;
using UnityEngine;

namespace Code.Feedbacks
{
    public class HitImpactFeedback : Feedback
    {
        [SerializeField] private PoolingItemSO hitImpactItem;
        [SerializeField] private float playDuration = 0.5f;
        [SerializeField] private ActionData actionData;

        [SerializeField] private PoolManagerSO poolM;

        private PoolingEffect _effect;
        
        public override void CreateFeedback()
        {
            _effect = poolM.Pop(hitImpactItem) as PoolingEffect;
            
            Quaternion rotation = Quaternion.LookRotation(actionData.HitNormal * -1);
            _effect.PlayVFX(actionData.HitPoint, rotation);

            DOVirtual.DelayedCall(playDuration, StopFeedback);
        }

        public override void StopFeedback()
        {
            if (_effect == null) return;
            poolM.Push(_effect);
        }
    }
}