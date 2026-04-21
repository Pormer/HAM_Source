using System;
using Unity.Cinemachine;
using UnityEngine;

namespace Code.Feedbacks
{
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public class ImpulseCameraFeedback : Feedback
    {
        [SerializeField] private CinemachineImpulseSource _impulseSource;
        [SerializeField] private float power = 1;
        [SerializeField] private float duration = 1f;
        

        public override void CreateFeedback()
        {
            _impulseSource.ImpulseDefinition.ImpulseDuration = duration;
            _impulseSource.GenerateImpulse(power);
        }

        public override void StopFeedback()
        {
            
        }
    }
}