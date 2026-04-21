using PmLib.ObjectPool.Runtime;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlayEffect", story: "[Point] Play [Effect] to [Pool]", category: "Action", id: "3af4cc5dfb83d07e1bb866e5fb7ccb7c")]
public partial class PlayEffectAction : Action
{
    [SerializeReference] public BlackboardVariable<Transform> Point;
    [SerializeReference] public BlackboardVariable<PoolingItemSO> Effect;
    [SerializeReference] public BlackboardVariable<PoolManagerSO> Pool;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

