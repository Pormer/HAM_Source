using System;
using System.Collections;
using System.Globalization;
using Code.Core.EventSystems;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Code.UI
{
    public class CoinViewUI : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO saveChannel;
        [SerializeField] TextMeshProUGUI coinCountingText;
        
        private void Awake()
        {
            saveChannel.AddListener<SavePlayerCoinCountEvent>(HandleUpdateCoinCount);
        }

        private void OnDestroy()
        {
            saveChannel.RemoveListener<SavePlayerCoinCountEvent>(HandleUpdateCoinCount);
        }

        private void HandleUpdateCoinCount(SavePlayerCoinCountEvent evt)
        {
            coinCountingText.text = evt.playerCoinCount.ToString();
        }
    }
}