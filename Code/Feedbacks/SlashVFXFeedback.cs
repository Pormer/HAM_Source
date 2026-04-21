using Blade.Effects;
using Code.Entities;
using DG.Tweening;
using PmLib.Dependencies;
using PmLib.ObjectPool.Runtime;
using UnityEngine;

namespace Code.Feedbacks
{
    public class SlashVFXFeedback : Feedback
    {
        [SerializeField] private PoolingItemSO slashEffectItem;
        [SerializeField] private float playDuration = 0.5f;
        [SerializeField] private ActionData actionData;

        [SerializeField] private PoolManagerSO poolM;

        private PoolingEffect _effect;
        
        public override void CreateFeedback()
        {
            _effect = poolM.Pop(slashEffectItem) as PoolingEffect;
            
            _effect.PlayVFX(actionData.HitPoint, Quaternion.identity);
            DOVirtual.DelayedCall(playDuration, StopFeedback);
        }

        public override void StopFeedback()
        {
            if (!_effect) return;
            _effect.StopVFX();
            poolM.Push(_effect);
        }
    }
}