using UnityEngine;
using UnityEngine.Events;

namespace Code.Enemies.Boss
{
    public class GolemBoss : Enemy
    {
        public UnityEvent OnPattern1AttackEvent;
        public UnityEvent OnPattern2AttackEvent;
        public UnityEvent OnPattern3AttackEvent;
        public UnityEvent OnWarpEvent;
        
        BossStateChange _bossStateChannel;
        
        protected override void Start()
        {
            base.Start();
            _bossStateChannel = GetBlackboardVariable<BossStateChange>("BossStateChannel").Value;
        }

        public void HandleDeathEvent()
        {
            if(IsDead) return;

            IsDead = true;
            _bossStateChannel.SendEventMessage((BossStateType.Dead));
        }
    }
}