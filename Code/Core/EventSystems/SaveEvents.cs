namespace Code.Core.EventSystems
{
    public class SaveEvents
    {
        public static readonly SaveGameDataEvent SaveGameDataEvent = new SaveGameDataEvent();
        public static readonly LoadTempDataEvent LoadTempDataEvent = new LoadTempDataEvent();
        public static readonly SavePlayerCoinCountEvent SavePlayerCoinCountEvent = new SavePlayerCoinCountEvent();
        public static readonly SavePlayerAttackPowerEvent SavePlayerAttackPowerEvent = new SavePlayerAttackPowerEvent();
        public static readonly SavePlayerHealthEvent SavePlayerHealthEvent = new SavePlayerHealthEvent();
        public static readonly SavePlayerItemCountEvent SavePlayerItemEvent = new SavePlayerItemCountEvent();
        public static readonly ClearTempDataEvent ClearTempDataEvent = new ClearTempDataEvent();
    }

    public class SaveGameDataEvent : GameEvent
    {
    }

    public class LoadTempDataEvent : GameEvent
    {
        public int playerCoinCount;
        public int playerAttackPower;
        public int playerHealth;
        public int playerItemCount;
    }

    #region Player section

    public class SavePlayerCoinCountEvent : GameEvent
    {
        public int playerCoinCount;
    }
    
    public class SavePlayerAttackPowerEvent : GameEvent
    {
        public int playerAttackPower;
    }
    
    public class SavePlayerHealthEvent : GameEvent
    {
        public int playerHealth;
    }
    
    public class SavePlayerItemCountEvent : GameEvent
    {
        public int playerItemCount;
    }

    #endregion

    public class ClearTempDataEvent : GameEvent
    {
        
    }
}