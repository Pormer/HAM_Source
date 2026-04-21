using System;
using System.Collections;
using System.Collections.Generic;
using Code.Core.EventSystems;
using Code.Entities;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Items
{
    public class ItemCollector : MonoBehaviour, IEntityComponent
    {
        [SerializeField] private GameEventChannelSO itemChannel;
        [SerializeField] private GameEventChannelSO saveChannel;
        
        public UnityEvent OnCompleteEvent; 
        public UnityEvent OnUseItemStartEvent;
        public UnityEvent OnCancelItemStartEvent;
        
        [SerializeField] private float wantItemUseCoolTime;
        
        public bool CanUseItem => _itemStack.Count > 0;
        
        private Stack<Item> _itemStack;
        private Entity _entity;
        private Coroutine _useItemCoroutine;
        
        public void Initialize(Entity entity)
        {
            _entity = entity;
            _itemStack = new Stack<Item>();
            
            itemChannel.AddListener<AddItemEvent>(HandleAddItem);
            saveChannel.AddListener<LoadTempDataEvent>(HandleLoadTempData);
        }

        private void OnDestroy()
        {
            itemChannel.RemoveListener<AddItemEvent>(HandleAddItem);
            saveChannel.RemoveListener<LoadTempDataEvent>(HandleLoadTempData);
        }

        public void GetItem(Item item)
        {
            item.ItemInit(_entity);
            _itemStack.Push(item);
            
            SaveTempData();
        }

        public void AddItem(int count)
        {
            for (int i = 0; i < count; i++)
            {
                AddHealthItem item = new AddHealthItem();

                GetItem(item);
            }
        }

        public void UseItem()
        {
            if(_itemStack.Count > 0)
                _useItemCoroutine = StartCoroutine(UseItemCoolTimeCoroutine());
        }

        private IEnumerator UseItemCoolTimeCoroutine()
        {
            OnUseItemStartEvent?.Invoke();
            
            yield return new WaitForSeconds(wantItemUseCoolTime);

            var item = _itemStack.Pop();
            item.UseItem();

            SaveTempData();
            
            OnCompleteEvent?.Invoke();
        }

        public void BreakUseItem()
        {
            if (_useItemCoroutine != null)
            {
                StopCoroutine(_useItemCoroutine);
            }
            
            OnCancelItemStartEvent?.Invoke();
        }
        
        private void HandleAddItem(AddItemEvent evt)
        {
            AddItem(evt.itemCount);
        }
        
        private void HandleLoadTempData(LoadTempDataEvent evt)
        {
            AddItem(evt.playerItemCount);
        }
        
        private void SaveTempData()
        {
            var evt = SaveEvents.SavePlayerItemEvent;
            evt.playerItemCount = _itemStack.Count;
            saveChannel.RaiseEvent(evt);
        }

        public void ResetItem()
        {
            SaveTempData();
        }

        [ContextMenu("Test Add Item")]
        private void TestAddHealthItem()
        {
            AddHealthItem item = new AddHealthItem();

            GetItem(item);
        }
    }
}