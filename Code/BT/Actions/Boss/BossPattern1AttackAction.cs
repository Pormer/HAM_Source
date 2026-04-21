using Code.Enemies;
using System;
using Code.Combat;
using Code.Enemies.Boss;
using Code.Entities;
using PmLib.ObjectPool.Runtime;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BossPattern1Attack", story: "[Self] attack [Target] [Trigger] to pattern1", category: "Action",
    id: "73e21c1d7ac8c61cf33c635d180abf5b")]
public partial class BossPattern1AttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GolemBoss> Self;
    [SerializeReference] public BlackboardVariable<EntityAnimatorTrigger> Trigger;
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [SerializeReference] public BlackboardVariable<PoolManagerSO> PoolM;
    [SerializeReference] public BlackboardVariable<PoolingItemSO> BulletPoolItem;
    [SerializeReference] public BlackboardVariable<Transform> ShootPointTrm;

    private DamageCompo _damageCompo;

    private bool _isTriggered;
    private float spreadAngle = 60f;
    private int bulletCount = 10;

    protected override Status OnStart()
    {
        if (_damageCompo == null)
        {
            _damageCompo = Self.Value.GetCompo<DamageCompo>();
        }

        _isTriggered = false;

        Trigger.Value.OnDamageCastTrigger += HandleFireTrigger;
        Trigger.Value.OnAnimationEndTrigger += HandleAnimationEnd;
        return Status.Running;
    }

    private void HandleFireTrigger()
    {
        Vector3 targetDir = (Target.Value.position - Self.Value.transform.position).normalized;

        float targetAngle = Mathf.Atan2(targetDir.z, targetDir.x) * Mathf.Rad2Deg;

        Self.Value.OnPattern1AttackEvent?.Invoke();

        // 시작 각도 (탄막 퍼짐 범위 시작)
        float startAngle = (spreadAngle / 2f);
        float angleStep = spreadAngle / (bulletCount - 1);

        for (int i = 0; i < bulletCount; i++)
        {
            float currentAngle = targetAngle - startAngle + angleStep * i;
            float radian = currentAngle * Mathf.Deg2Rad;

            float x = Mathf.Cos(radian);
            float z = Mathf.Sin(radian);
            Vector3 bulletDir = new Vector3(x, 0, z).normalized;

            var item = PoolM.Value.Pop(BulletPoolItem.Value) as BossBullet;
            item.transform.position = ShootPointTrm.Value.position;
            item.transform.rotation = Quaternion.LookRotation(bulletDir);
            item.Initialize(bulletDir);
        }
    }

    protected override Status OnUpdate()
    {
        if (_isTriggered)
            return Status.Success;
        return Status.Running;
    }

    protected override void OnEnd()
    {
        Trigger.Value.OnDamageCastTrigger -= HandleFireTrigger;
        Trigger.Value.OnAnimationEndTrigger -= HandleAnimationEnd;
    }

    private void HandleAnimationEnd()
    {
        _isTriggered = true;
    }
}