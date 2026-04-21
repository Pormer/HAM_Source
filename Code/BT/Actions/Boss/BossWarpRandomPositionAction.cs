using Code.Enemies;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "BossWarpRandomPosition", story: "[Self] Random to [maxValue] position warp with [mover]", category: "Action", id: "ba9f0d71172e27cc9761a3cc0cc12885")]
public partial class BossWarpRandomPositionAction : Action
{
    [SerializeReference] public BlackboardVariable<Transform> Self;
    [SerializeReference] public BlackboardVariable<float> MaxValue;
    [SerializeReference] public BlackboardVariable<NavMovement> Mover;

    protected override Status OnStart()
    {
        float randX = Random.Range(-MaxValue.Value, MaxValue.Value);
        float randZ = Random.Range(-MaxValue.Value, MaxValue.Value);
        
        Vector3 randomPosition = Self.Value.position + new Vector3(randX, 0, randZ);

        if (NavMesh.SamplePosition(randomPosition, out var hit, 15.0f, NavMesh.AllAreas))
        {
            Mover.Value.Warp(hit.position);
        }
        
        return Status.Success;
    }
}

