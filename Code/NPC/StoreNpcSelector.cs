using Code.Core.EventSystems;

namespace Code.NPC
{
    public class StoreNpcSelector : NPCSelector
    {
        public int DefaultWantCoin
        {
            get => defaultWantCoin;
            set
            {
                defaultWantCoin = value;
                
                var evt = NPCEvents.UpdateStoreWantValueEvent;
                evt.wantCoin = defaultWantCoin;
                npcChannel.RaiseEvent(evt);
            }
        }
        
        protected override void HandleSuccessBuyEvent(SuccessBuyEvent evt)
        {
            if (!_isActiveShop) return;
            
            var addItemEvt = ItemEvents.AddItemEvent;
            addItemEvt.itemCount = 1;
            itemChannel.RaiseEvent(addItemEvt);
            
            DefaultWantCoin *= 2;
            
            OnSuccessBuyEvent?.Invoke();
        }

        protected override void HandleOpenNPCTalkPopup()
        {
            if (!CheckPlayerInRange()) return;
            
            _isActiveShop = true;
            
            ChangePlayerInputEnable(false);

            var evt = NPCEvents.OpenStorePopupEvent;
            evt.wantCoin = defaultWantCoin;
            npcChannel.RaiseEvent(evt);
        }
    }
}