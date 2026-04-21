using Code.Enemies;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RunAway", story: "[Movement] run away from [Target]", category: "Action",
    id: "14adec75e299d0007bb4f9c7c36b4298")]
public partial class RunAwayAction : Action
{
    [SerializeReference] public BlackboardVariable<NavMovement> Movement;
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [SerializeReference] public BlackboardVariable<Enemy> Self;


    protected override Status OnStart()
    {
        Vector3 fleeDir = Self.Value.transform.position - Target.Value.position;
        Vector3 movePos = Self.Value.transform.position + fleeDir * (Self.Value.AttackRange / 2);

        if (Movement.Value.CalculatePath(movePos))
        {
            Movement.Value.SetDestination(movePos);
        }
        else
        {
            return Status.Failure;
        }

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Movement.Value.IsArrived)
            return Status.Success;
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}