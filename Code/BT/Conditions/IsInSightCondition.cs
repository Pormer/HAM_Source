using Code.Enemies;
using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsInSight", story: "[Self] check [target] in detect range", category: "Conditions", id: "8fac734862d8e7c55a02cac8eb2f9671")]
public partial class IsInSightCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Enemy> Self;
    [SerializeReference] public BlackboardVariable<Transform> Target;

    public override bool IsTrue()
    {
        float distance = Vector3.Distance(Self.Value.transform.position, Target.Value.position);
        
        return distance < Self.Value.DetectRange;
    }
}
