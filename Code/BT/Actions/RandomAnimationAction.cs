using Code.Entities;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RandomAnimation", story: "[EntityAnimator] random to [Animation] from range [Min] to [Max]", category: "Action", id: "701e4fdda9e1d32b553a36e05ab8095c")]
public partial class RandomAnimationAction : Action
{
    [SerializeReference] public BlackboardVariable<EntityAnimator> EntityAnimator;
    [SerializeReference] public BlackboardVariable<string> Animation;
    [SerializeReference] public BlackboardVariable<int> Min;
    [SerializeReference] public BlackboardVariable<int> Max;

    protected override Status OnStart()
    {
        int counter = Random.Range(Min.Value, Max.Value + 1);
        
        EntityAnimator.Value.SetParam(Animator.StringToHash(Animation.Value), counter);
        
        return Status.Success;
    }
}

