using DG.Tweening;
using UnityEngine;

namespace Code.Feedbacks
{
    public class EffectPlayFeedback : Feedback
    {
        [SerializeField] ParticleSystem _particle;

        public override void CreateFeedback()
        {
            _particle.Play(true);
            DOVirtual.DelayedCall(2.5f, StopFeedback);
        }

        public override void StopFeedback()
        {
            _particle.Stop();
        }
    }
}