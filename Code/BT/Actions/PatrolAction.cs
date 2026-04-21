using Code.Enemies;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Patrol", story: "[Self] patrol with [waypoints]", category: "Action",
    id: "1c515509a04d00331aa01d52c1829a3c")]
public partial class PatrolAction : Action
{
    [SerializeReference] public BlackboardVariable<Enemy> Self;
    [SerializeReference] public BlackboardVariable<WayPoints> Waypoints;

    private int _currentPointIdx;
    private NavMovement _navMovement;

    protected override Status OnStart()
    {
        Initialize();
        _navMovement.SetDestination(Waypoints.Value[_currentPointIdx].position);
        return Status.Running;
    }

    private void Initialize()
    {
        if (_navMovement == null)
        {
            _navMovement = Self.Value.GetCompo<NavMovement>();
        }
    }

    protected override Status OnUpdate()
    {
        if (_navMovement.IsArrived)
        {
            return Status.Success;
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        _currentPointIdx = (_currentPointIdx + 1) % Waypoints.Value.Lenght;
    }
}