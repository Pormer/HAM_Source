using DG.Tweening;
using UnityEngine;

namespace Code.Feedbacks
{
    public class BlinkFeedback : Feedback
    {
        [SerializeField] private SkinnedMeshRenderer meshRenderer;
        [SerializeField] private float blinkDuration = 0.15f;
        [SerializeField] float blinkIntensity = 0.15f;
        
        private static readonly int BlinkValue = Shader.PropertyToID("_BlinkValue");
        
        public override void CreateFeedback()
        {
            meshRenderer.material.SetFloat(BlinkValue, blinkIntensity);
            DOVirtual.DelayedCall(blinkDuration, StopFeedback);
        }

        public override void StopFeedback()
        {
            if (meshRenderer != null) //중간에 캐릭터가 Destroy 되면 이걸 실행할 때 애러가 날 수 있으니 검사함
            {
                meshRenderer.material.SetFloat(BlinkValue, 0);
            }
        }
    }
}