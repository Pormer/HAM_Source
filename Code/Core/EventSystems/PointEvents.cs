namespace Code.Core.EventSystems
{
    public class PointEvents
    {
        public static readonly AddCoinEvent AddCoinEvent = new AddCoinEvent();
        public static readonly BuyEvent BuyEvent = new BuyEvent();
        public static readonly FailBuyEvent FailBuyEvent = new FailBuyEvent();
        public static readonly SuccessBuyEvent SuccessBuyEvent = new SuccessBuyEvent();
        public static readonly ClickBuyEvent ClickBuyEvent = new ClickBuyEvent();
    }

    public class AddCoinEvent : GameEvent
    {
        public int coinCount;
    }

    public class BuyEvent : GameEvent
    {
        public int wantCoin;
    }
    
    public class ClickBuyEvent : GameEvent
    {
    }
    
    public class SuccessBuyEvent : GameEvent
    {
    }
    public class FailBuyEvent : GameEvent
    {
    }
}