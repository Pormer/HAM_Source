using Code.Combat;
using Code.Core.EventSystems;
using UnityEngine;

namespace Code.Players
{
    public class PlayerHealth : EntityHealth
    {
        [SerializeField] private GameEventChannelSO gameChannel;
        [SerializeField] public GameEventChannelSO saveChannel;

        public override float CurrentHealth
        {
            get => _currentHealth;
            protected set
            {
                _currentHealth = Mathf.Clamp(value, 0, maxHealth);

                var evt = GameEvents.PlayerHealthChangedEvent;
                evt.currentHealth = (int)_currentHealth;
                gameChannel.RaiseEvent(evt);
            }
        }

        public override void AfterInitialize()
        {
            saveChannel.AddListener<LoadTempDataEvent>(HandleLoadTempData);
            base.AfterInitialize();
        }

        protected override void OnDestroy()
        {
            saveChannel.RemoveListener<LoadTempDataEvent>(HandleLoadTempData);
            
            base.OnDestroy();
        }

        public void AddHealth(int point)
        {
            CurrentHealth = Mathf.Clamp(_currentHealth + point, 0, maxHealth);
            HandleSaveHealthTempData();
        }

        public void SetCurHealth(int health)
        {
            CurrentHealth = Mathf.Clamp(health, 0, maxHealth);
        }
        
        public void HandleSaveHealthTempData()
        {
            var healthEvt = SaveEvents.SavePlayerHealthEvent;
            healthEvt.playerHealth = (int)CurrentHealth;
            saveChannel.RaiseEvent(healthEvt);
        }
        
        private void HandleLoadTempData(LoadTempDataEvent evt)
        {
            SetCurHealth(evt.playerHealth);
        }

        public void ResetHealth()
        {
            CurrentHealth = maxHealth;
            HandleSaveHealthTempData();
        }
    }
}