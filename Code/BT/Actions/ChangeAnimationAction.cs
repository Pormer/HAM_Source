using Code.Entities;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ChangeAnimation", story: "[EntityAnimator] change [oldValue] to [newValue]", category: "Action", id: "e5f4b6c026ce1fc91a5c12946d5ec2b3")]
public partial class ChangeAnimationAction : Action
{
    [SerializeReference] public BlackboardVariable<EntityAnimator> EntityAnimator;
    [SerializeReference] public BlackboardVariable<string> OldValue;
    [SerializeReference] public BlackboardVariable<string> NewValue;

    protected override Status OnStart()
    {
        EntityAnimator.Value.SetParam(Animator.StringToHash(OldValue), false);
        EntityAnimator.Value.SetParam(Animator.StringToHash(NewValue), true);

        OldValue.Value = NewValue.Value;
        return Status.Success;
    }
}

