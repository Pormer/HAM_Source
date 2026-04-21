using Ami.BroAudio;
using Code.Core.SoundSystem;
using PmLib.ObjectPool.Runtime;
using UnityEngine;

namespace Code.Feedbacks
{
    public class SoundFeedback : Feedback
    {
        [SerializeField] private SoundID clip;
        [SerializeField] private PoolingItemSO soundPlayerItem;
        [SerializeField] private PoolManagerSO poolM;
        private SoundPlayer _sound;
        
        public override void CreateFeedback()
        {
            _sound = poolM.Pop(soundPlayerItem) as SoundPlayer;
            
            _sound.PlaySound(clip);
        }

        public override void StopFeedback()
        {
            
        }
    }
}