using Code.Core.EventSystems;
using DG.Tweening;

namespace Code.NPC.UI
{
    public class StorePopupUI : NpcPopupUI
    {
        protected override void Awake()
        {
            base.Awake();
            npcChannel.AddListener<OpenStorePopupEvent>(HandleOpenPopupUI); 
            npcChannel.AddListener<UpdateStoreWantValueEvent>(HandleUpdateStoreValue);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            npcChannel.RemoveListener<OpenStorePopupEvent>(HandleOpenPopupUI);
            npcChannel.RemoveListener<UpdateStoreWantValueEvent>(HandleUpdateStoreValue);
        }
        
        private void HandleOpenPopupUI(OpenStorePopupEvent evt)
        {
            wantCoinText.text = $"{evt.wantCoin} Coin";
            
            npcPopupPanel.gameObject.SetActive(true);
            npcPopupPanel.transform.DOScale(1, 0.5f);
        }
        
        private void HandleUpdateStoreValue(UpdateStoreWantValueEvent evt)
        {
            wantCoinText.text = $"{evt.wantCoin} Coin";
        }
    }
}