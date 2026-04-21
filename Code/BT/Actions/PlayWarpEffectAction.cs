using System;
using Code.Enemies.Boss;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlayWarpEffect", story: "[Self] Play warp effect", category: "Action", id: "c833f3eff3cd4f205438b247d7423200")]
public partial class PlayWarpEffectAction : Action
{
    [SerializeReference] public BlackboardVariable<GolemBoss> Self;

    protected override Status OnStart()
    {
        Self.Value.OnWarpEvent?.Invoke();
        return Status.Success;
    }
}

