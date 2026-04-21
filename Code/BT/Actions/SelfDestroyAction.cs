using Code.Enemies;
using System;
using PmLib.Dependencies;
using PmLib.ObjectPool.Runtime;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SelfDestroy", story: "Destroy from [Self] from pool", category: "Action", id: "245ceee8e18299ddcc689e3ee9259331")]
public partial class SelfDestroyAction : Action
{
    [SerializeReference] public BlackboardVariable<Enemy> Self;
    
    protected override Status OnStart()
    {
        //풀에 넣기
        Self.Value.MyPool.Push(Self.Value);
        
        return Status.Success;
    }
}

