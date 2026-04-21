using Code.Enemies;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetWaypoints", story: "Set [waypoints] into [collector]", category: "Action", id: "9baeaa3386733b78540ea58f7ac2fcd5")]
public partial class SetWaypointsAction : Action
{
    [SerializeReference] public BlackboardVariable<WayPoints> Waypoints;
    [SerializeReference] public BlackboardVariable<Transform> Collector;

    protected override Status OnStart()
    {
        Waypoints.Value.SetWayPoints(Collector.Value);
        
        return Status.Success;
    }
    
}

