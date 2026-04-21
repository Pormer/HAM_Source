using System;
using Code.Core.EventSystems;
using UnityEngine;

namespace Code.Core.CoinSystem
{
    public class CoinManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO pointChannel;
        [SerializeField] private GameEventChannelSO saveChannel;

        [SerializeField] private int _coinPoint = 100;

        public int CoinPoint
        {
            get => _coinPoint;
            set {
                _coinPoint = value;
                
                var evt = SaveEvents.SavePlayerCoinCountEvent;
                evt.playerCoinCount = value;
                saveChannel.RaiseEvent(evt);
            }
        }
        
        private void Awake()
        {
            pointChannel.AddListener<AddCoinEvent>(HandleAddCoin);
            pointChannel.AddListener<BuyEvent>(HandleBuyEvent);
            saveChannel.AddListener<LoadTempDataEvent>(HandleLoadTempData);
        }

        private void OnDestroy()
        {
            pointChannel.RemoveListener<AddCoinEvent>(HandleAddCoin);
            pointChannel.RemoveListener<BuyEvent>(HandleBuyEvent);
        }

        private void HandleAddCoin(AddCoinEvent evt)
        {
            CoinPoint += evt.coinCount;
        }
        
        private void HandleBuyEvent(BuyEvent evt)
        {
            if (CoinPoint - evt.wantCoin < 0)
            {
                var failBuyEvt = PointEvents.FailBuyEvent;
                pointChannel.RaiseEvent(failBuyEvt);
                return;
            }

            CoinPoint -= evt.wantCoin;
            var successBuyEvt = PointEvents.SuccessBuyEvent;
            pointChannel.RaiseEvent(successBuyEvt);
        }
        
        private void HandleLoadTempData(LoadTempDataEvent evt)
        {
            CoinPoint = evt.playerCoinCount;
        }

        public void ResetCoin()
        {
            CoinPoint = 0;
        }
    }
}