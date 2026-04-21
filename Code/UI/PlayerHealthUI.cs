using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Core.EventSystems;
using Code.Players;
using PmLib.Dependencies;
using UnityEngine;

namespace Code.UI
{
    public class PlayerHealthUI : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO gameChannel;
        [SerializeField] private GameEventChannelSO saveChannel;
        [SerializeField] private PlayerHealthIconUI healthPrefab;
        [SerializeField] private Transform spawnPointTrm;

        [Inject] private Player _player;
        private EntityHealth _healthCompo;

        private List<PlayerHealthIconUI> _healthIconList;
        private int _maxHealth;
        private int _prevHealth;

        private void Awake()
        {
            gameChannel.AddListener<GameStartEvent>(HandleInitStartGameEvent);
            saveChannel.AddListener<LoadTempDataEvent>(HandleLoadTempDataEvent);
        }

        private void OnDestroy()
        {
            gameChannel.RemoveListener<GameStartEvent>(HandleInitStartGameEvent);
            gameChannel.RemoveListener<PlayerHealthChangedEvent>(HandlePlayerHealthChangedEvent);
        }

        private void Initialize()
        {
            _maxHealth = (int)_healthCompo.MaxHealth;
            _prevHealth = _maxHealth;
            
            for (int i = 0; i < _maxHealth; i++)
            {
                var item = Instantiate(healthPrefab, spawnPointTrm);
                _healthIconList.Add(item);
                
                item.Active(true, 0);
            }
        }
        
        private void HandlePlayerHealthChangedEvent(PlayerHealthChangedEvent evt)
        {
            if (evt.currentHealth == _prevHealth) return;
            
            bool isAddHealth = evt.currentHealth > _prevHealth;
            
            int index = Mathf.Clamp(isAddHealth ? evt.currentHealth-1 : evt.currentHealth, 0, _maxHealth-1);
            _healthIconList[index].Active(isAddHealth);
            _prevHealth = evt.currentHealth;
        }
        
        private void HandleInitStartGameEvent(GameStartEvent evt)
        {
            _healthIconList = new List<PlayerHealthIconUI>();
            _healthCompo = _player.GetCompo<EntityHealth>(true);
            
            gameChannel.AddListener<PlayerHealthChangedEvent>(HandlePlayerHealthChangedEvent);
            
            Initialize();
        }
        
        private void HandleLoadTempDataEvent(LoadTempDataEvent evt)
        {
            for (int i = evt.playerHealth; i < _maxHealth; i++)
            {
                _healthIconList[i].Active(false, 0);
            }
            
            _prevHealth = evt.playerHealth;
        }
    }
}