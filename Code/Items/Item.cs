using Code.Entities;
using UnityEngine;

namespace Code.Items
{
    public abstract class Item
    {
        protected Entity _target;

        public virtual void ItemInit(Entity entity)
        {
            _target = entity;
        }
        
        public abstract void UseItem();
    }
}