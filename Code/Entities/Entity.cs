using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Entities
{
    public abstract class Entity : MonoBehaviour
    {
        public UnityEvent OnDeathEvent;
        public UnityEvent OnHitEvent;
        public bool IsDead { get; protected set; }
        
        private Dictionary<Type, IEntityComponent> _components;
        
        protected virtual void Awake()
        {
            _components = new Dictionary<Type, IEntityComponent>();

            AddComponent();
            InitializeCompo();
            AfterInitializeCompo();
        }

        public T GetCompo<T>(bool isDerived = false) where T : IEntityComponent
        {
            if (_components.TryGetValue(typeof(T), out var compo))
            {
                return (T)compo;
            }
            
            if (!isDerived)
                return default;

            Type findType = _components.Keys.FirstOrDefault(type => type.IsSubclassOf(typeof(T)));
            if (findType != null)
                return (T)_components[findType];
            
            return default;
        }
        
        public IEntityComponent GetCompo(Type type) => _components.GetValueOrDefault(type);

        protected virtual void AddComponent()
        {
            GetComponentsInChildren<IEntityComponent>().ToList()
                .ForEach(compo => _components.Add(compo.GetType(), compo));
        }
        
        protected virtual void InitializeCompo()
        {
            _components.Values.ToList().ForEach(compo => compo.Initialize(this));
        }
        
        protected virtual void AfterInitializeCompo()
        {
            _components.Values.OfType<IAfterInitialize>().ToList().ForEach(compo => compo.AfterInitialize());
        }
        
        public virtual void OnDead()
        {
            OnDeathEvent?.Invoke();
        }
    }
}