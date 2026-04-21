using Code.Core.EventSystems;
using DG.Tweening;
using UnityEngine;

namespace Code.Feedbacks
{
    public class GameOverFeedback : Feedback
    {
        [SerializeField] GameEventChannelSO gameChannel;
        
        public override void CreateFeedback()
        {
            gameChannel.RaiseEvent(GameEvents.GameOverEvent);
            DOVirtual.DelayedCall(2f, () =>
            {
                Time.timeScale = 0;
            });
        }

        public override void StopFeedback()
        {
            
        }
    }
}