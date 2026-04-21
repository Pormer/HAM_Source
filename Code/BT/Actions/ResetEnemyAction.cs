using Code.Enemies;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ResetEnemy", story: "[Self] reset to [WayPoints]", category: "Action", id: "7a4caa1fcf0e7c25358c44758d0d67ad")]
public partial class ResetEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<Enemy> Self;
    [SerializeReference] public BlackboardVariable<WayPoints> WayPoints;

    protected override Status OnStart()
    {
        WayPoints.Value.transform.SetParent(Self.Value.transform);
        WayPoints.Value.transform.position = Self.Value.transform.position;
        return Status.Success;
    }
}

