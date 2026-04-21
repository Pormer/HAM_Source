using System;
using System.Collections;
using Code.Enemies;
using Code.Enemies.Boss;
using PmLib.ObjectPool.Runtime;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BossPattern3Attack", story: "[Self] Attack to [Target] Pattern3", category: "Action",
    id: "e4f906070da3d3ab065c4237eb4a36d0")]
public partial class BossPattern3AttackAction : Action
{
    [SerializeReference] public BlackboardVariable<Enemy> Self;
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [SerializeReference] public BlackboardVariable<PoolManagerSO> PoolM;
    [SerializeReference] public BlackboardVariable<PoolingItemSO> MeteoritePoolItem;

    Coroutine _attackCoroutine;
    
    private float coolTime = 2.5f;
    private int attackCount = 3;

    private bool _isTriggered;

    protected override Status OnStart()
    {
        _isTriggered = false;
        _attackCoroutine = Self.Value.StartCoroutine(AttackFire());
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (_isTriggered)
            return Status.Success;
        
        return Status.Running;
    }

    IEnumerator AttackFire()
    {
        for (int i = 0; i < attackCount; i++)
        {
            Vector3 targetPos = Target.Value.position;
            var item = PoolM.Value.Pop(MeteoritePoolItem.Value) as MeteoriteBullet;
            item.transform.position = targetPos;
            item.MeteoriteAttack();

            yield return new WaitForSeconds(coolTime);
        }

        _isTriggered = true;
    }

    protected override void OnEnd()
    {
        if(_attackCoroutine != null)
            Self.Value.StopCoroutine(_attackCoroutine);
    }
}