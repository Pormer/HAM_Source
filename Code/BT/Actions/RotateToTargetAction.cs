using Code.Enemies;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RotateToTarget", story: "[Movement] rotate to [target]", category: "Action", id: "5950e8bb8f52ce086fd3b7c85a49dd9d")]
public partial class RotateToTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<NavMovement> Movement;
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [SerializeReference] public BlackboardVariable<Transform> Self;
    
    protected override Status OnUpdate()
    {
        if (LookTargetSmoothly())
            return Status.Success;
        
        return Status.Running;
    }

    private bool LookTargetSmoothly()
    {
        Quaternion targetRotate = Movement.Value.LookAtTarget(Target.Value.position);
        const float angleThreshold = 5f;
        return Quaternion.Angle(targetRotate, Self.Value.rotation) < angleThreshold;
    }
}

