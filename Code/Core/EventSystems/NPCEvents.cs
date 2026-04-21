namespace Code.Core.EventSystems
{
    public class NPCEvents
    {
        public static readonly OpenStorePopupEvent OpenStorePopupEvent = new OpenStorePopupEvent();
        public static readonly OpenUpgradePopupEvent OpenUpgradePopupEvent = new OpenUpgradePopupEvent();
        public static readonly ClosePopupEvent ClosePopupEvent = new ClosePopupEvent();
        public static readonly UpdateStoreWantValueEvent UpdateStoreWantValueEvent = new UpdateStoreWantValueEvent();
        public static readonly UpdateUpgradeValueEvent UpdateUpgradeValueEvent = new UpdateUpgradeValueEvent();
        public static readonly SelectInNpcEvent SelectInNpcEvent = new SelectInNpcEvent();
    }

    public class OpenStorePopupEvent : GameEvent
    {
        public int wantCoin;
    }
    
    public class OpenUpgradePopupEvent : GameEvent
    {
        public int wantCoin;
        public int curAttackStatValue;
    }
    
    public class UpdateStoreWantValueEvent : GameEvent
    {
        public int wantCoin;
    }
    
    public class UpdateUpgradeValueEvent : GameEvent
    {
        public int wantCoin;
        public int curAttackStatValue;
    }
    
    public class ClosePopupEvent : GameEvent
    {
    }
    
    public class SelectInNpcEvent : GameEvent
    {
        public bool isSelected;
    }
}