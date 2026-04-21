using System;
using System.Runtime.CompilerServices;
using Code.Core.EventSystems;
using UnityEngine;
using UnityEngine.Scripting;

namespace Code.Core.SaveSystem
{
    [DefaultExecutionOrder(-1)]
    public class PlayerDataSaveManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO saveChannel;
        [SerializeField] private TemporaryDataStorageSO tempData;

        private void Awake()
        {
            saveChannel.AddListener<SavePlayerCoinCountEvent>(HandleSaveCoinCountData);
            saveChannel.AddListener<SavePlayerAttackPowerEvent>(HandleSaveAttackPowerData);
            saveChannel.AddListener<SavePlayerHealthEvent>(HandleSaveHealthData);
            saveChannel.AddListener<SavePlayerItemCountEvent>(HandleSaveItemCountData);
        }

        private void OnDestroy()
        {
            saveChannel.RemoveListener<SavePlayerCoinCountEvent>(HandleSaveCoinCountData);
            saveChannel.RemoveListener<SavePlayerAttackPowerEvent>(HandleSaveAttackPowerData);
            saveChannel.RemoveListener<SavePlayerHealthEvent>(HandleSaveHealthData);
            saveChannel.RemoveListener<SavePlayerItemCountEvent>(HandleSaveItemCountData);
        }

        public void LoadTempData()
        {
            var evt = SaveEvents.LoadTempDataEvent;
            evt.playerCoinCount = tempData.PlayerCoinCount;
            evt.playerAttackPower = tempData.PlayerAttackPower;
            evt.playerHealth = tempData.PlayerHealth;
            evt.playerItemCount = tempData.PlayerItemCount;
            saveChannel.RaiseEvent(evt);
        }

        #region Player section

        public void HandleSaveCoinCountData(SavePlayerCoinCountEvent evt)
        {
            tempData.PlayerCoinCount = evt.playerCoinCount;
        }

        public void HandleSaveAttackPowerData(SavePlayerAttackPowerEvent evt)
        {
            tempData.PlayerAttackPower = evt.playerAttackPower;
        }

        public void HandleSaveHealthData(SavePlayerHealthEvent evt)
        {
            tempData.PlayerHealth = evt.playerHealth;
        }

        public void HandleSaveItemCountData(SavePlayerItemCountEvent evt)
        {
            tempData.PlayerItemCount = evt.playerItemCount;
        }

        #endregion
        
        public void ClearTempData()
        {
            tempData.PlayerHealth = 0;
            tempData.PlayerCoinCount = 0;
            tempData.PlayerAttackPower = 0;
            tempData.PlayerItemCount = 0;
        }
    }
}