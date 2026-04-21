using System.Collections;
using Code.Combat;
using PmLib.Dependencies;
using PmLib.ObjectPool.Runtime;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Enemies.EvilMages
{
    public class EvilMageAttackCompo : EnemyAttackCompo
    {
        public UnityEvent OnShoot;
        
        [SerializeField] private PoolManagerSO poolM;
        [SerializeField] private PoolingItemSO evilMageBulletItem;
        [SerializeField] private float shootDuration;

        [SerializeField] private Transform muzzleTrm;
        
        private DamageData _damageData;
        private Coroutine _shootCoroutine;

        protected override void HandleDamageCasterTrigger()
        {
            _damageData = _damageCompo.CalculateDamage(physicalDamageStat, attackData);
            
            _animatorTrigger.OnManualRotationTrigger += HandleShootEnd;
            _animatorTrigger.OnAnimationEndTrigger += HandleAnimationEnd;

            _shootCoroutine = StartCoroutine(ShootBulletCoroutine());
        }

        private void HandleShootEnd(bool isActive)
        {
            if (!isActive)
            {
                StopShooting();
            }
        }

        private IEnumerator ShootBulletCoroutine()
        {
            Vector3 pos = muzzleTrm.position;
            Quaternion rot = _entity.transform.rotation;
            int cnt = 0;
            int dir = 1;
            
            while (cnt < 2)
            {
                var bullet = poolM.Pop(evilMageBulletItem) as EvilMageBullet;
                bullet.transform.position = pos;
                bullet.transform.rotation = rot;
                bullet.InitBullet(dir, attackData, _damageData);
                yield return new WaitForSeconds(0.1f);

                cnt++;
                dir *= -1;
            }
                
            OnShoot?.Invoke();
        }

        public void StopShooting()
        {
            if(_shootCoroutine != null)
                StopCoroutine(_shootCoroutine);
        }

        private void HandleAnimationEnd()
        {
            _animatorTrigger.OnManualRotationTrigger -= HandleShootEnd;
            _animatorTrigger.OnAnimationEndTrigger -= HandleAnimationEnd;
        }
    }
}