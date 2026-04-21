using Code.Enemies;
using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsInAttack", story: "[Self] check [target] in attack range", category: "Conditions", id: "13359b2a025ffa3fcc0eb24eb7b77950")]
public partial class IsInAttackCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Enemy> Self;
    [SerializeReference] public BlackboardVariable<Transform> Target;

    public override bool IsTrue()
    {
        float distance = Vector3.Distance(Self.Value.transform.position, Target.Value.position);
        return distance < Self.Value.AttackRange;
    }
}
