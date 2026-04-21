using Code.Core.EventSystems;
using DG.Tweening;
using UnityEngine;

namespace Code.Feedbacks
{
    public class GameClearFeedback : Feedback
    {
        [SerializeField] GameEventChannelSO gameChannel;
        
        public override void CreateFeedback()
        {
            gameChannel.RaiseEvent(GameEvents.GameClearEvent);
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