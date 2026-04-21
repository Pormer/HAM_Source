using Code.Enemies;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "StopMove", story: "[Movement] stop to [newValue]", category: "Action", id: "894e9db66169f7da0c672ab6ae003bd3")]
public partial class StopMoveAction : Action
{
    [SerializeReference] public BlackboardVariable<NavMovement> Movement;
    [SerializeReference] public BlackboardVariable<bool> NewValue;

    protected override Status OnStart()
    {
        Movement.Value.SetStop(NewValue.Value);
        
        return Status.Success;
    }
}

