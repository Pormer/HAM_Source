using Code.Core.EventSystems;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Code.NPC.UI
{
    public class UpgradePopupUI : NpcPopupUI
    {
        [SerializeField] private TextMeshProUGUI attackText;
        
        protected override void Awake()
        {
            base.Awake();
            npcChannel.AddListener<OpenUpgradePopupEvent>(HandleOpenPopupUI);
            npcChannel.AddListener<UpdateUpgradeValueEvent>(HandleUpdateUpgradeValue);
            
            npcPopupPanel.gameObject.SetActive(false);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            npcChannel.RemoveListener<OpenUpgradePopupEvent>(HandleOpenPopupUI);
            npcChannel.RemoveListener<UpdateUpgradeValueEvent>(HandleUpdateUpgradeValue);
        }
        
        private void HandleOpenPopupUI(OpenUpgradePopupEvent evt)
        {
            wantCoinText.text = $"{evt.wantCoin} Coin";
            attackText.text = $"데미지 {evt.curAttackStatValue} + 10";
            npcPopupPanel.gameObject.SetActive(true);
            npcPopupPanel.transform.DOScale(1, 0.5f);
        }
        
        private void HandleUpdateUpgradeValue(UpdateUpgradeValueEvent evt)
        {
            wantCoinText.text = $"{evt.wantCoin} Coin";
            attackText.text = $"데미지 {evt.curAttackStatValue} + 10";
        }
    }
}