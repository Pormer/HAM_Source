using Code.Enemies;
using Code.Entities;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RotateFromTrigger", story: "[Movement] rotate to [Target] with [Trigger]", category: "Action",
    id: "432430ee5f233e2fd3c87bc01b66e25c")]
public partial class RotateFromTriggerAction : Action
{
    [SerializeReference] public BlackboardVariable<NavMovement> Movement;
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [SerializeReference] public BlackboardVariable<EntityAnimatorTrigger> Trigger;

    private bool _isRotate = false;

    protected override Status OnStart()
    {
        _isRotate = true;
        Trigger.Value.OnManualRotationTrigger += HandleManualRotation;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (_isRotate)
        {
            Movement.Value.LookAtTarget(Target.Value.position);
            return Status.Running;
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
        Trigger.Value.OnManualRotationTrigger -= HandleManualRotation;
    }

    private void HandleManualRotation(bool isRotate) => _isRotate = isRotate;
}