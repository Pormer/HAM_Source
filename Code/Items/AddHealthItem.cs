using Code.Players;
using UnityEngine;

namespace Code.Items
{
    public class AddHealthItem : Item
    {
        [SerializeField] private int pointCount = 1;
        public override void UseItem()
        {
            _target.GetCompo<PlayerHealth>().AddHealth(pointCount);
        }
    }
}