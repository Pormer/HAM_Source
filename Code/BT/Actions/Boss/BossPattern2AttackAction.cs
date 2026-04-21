using Code.Enemies;
using System;
using Code.Enemies.Boss;
using Code.Entities;
using PmLib.ObjectPool.Runtime;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BossPattern2Attack", story: "Attack to [Trigger] pattern2", category: "Action", id: "310df0bfc73853bdce50dd423a98f776")]
public partial class BossPattern2AttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GolemBoss> Self;
    [SerializeReference] public BlackboardVariable<EntityAnimatorTrigger> Trigger;
    [SerializeReference] public BlackboardVariable<PoolManagerSO> PoolM;
    [SerializeReference] public BlackboardVariable<PoolingItemSO> ShockWavePoolItem;
    [SerializeReference] public BlackboardVariable<Transform> AttackPointTrm;
    
    bool _isTriggered;
    
    protected override Status OnStart()
    {
        _isTriggered = false;
        Trigger.Value.OnDamageCastTrigger += HandleShockWaveAttack;
        Trigger.Value.OnAnimationEndTrigger += HandleAnimationEnd;
        return Status.Running;
    }

    private void HandleShockWaveAttack()
    {
        Self.Value.OnPattern2AttackEvent?.Invoke();
        
        var item = PoolM.Value.Pop(ShockWavePoolItem.Value) as ShockWave;
        item.transform.position = AttackPointTrm.Value.position;
    }
    
    private void HandleAnimationEnd()
    {
        _isTriggered = true;
    }

    protected override Status OnUpdate()
    {
        if (_isTriggered)
            return Status.Success;
        
        return Status.Running;
    }

    protected override void OnEnd()
    {
        Trigger.Value.OnDamageCastTrigger -= HandleShockWaveAttack;
        Trigger.Value.OnAnimationEndTrigger -= HandleAnimationEnd;
        base.OnEnd();
    }
}

