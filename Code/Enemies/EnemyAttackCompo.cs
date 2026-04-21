using Code.Combat;
using Code.Entities;
using UnityEngine;

namespace Code.Enemies
{
    public class EnemyAttackCompo : EntityAttackCompo
    {
        [SerializeField] protected AttackDataSO attackData;
        
        public override AttackDataSO GetCurrentAttackData()
        {
            return attackData;
        }
    }
}