namespace Code.Core.EventSystems
{
    public class ItemEvents
    {
        public static readonly AddItemEvent AddItemEvent = new AddItemEvent();
        public static readonly AddHealthEvent AddHealthEvent = new AddHealthEvent();
    }

    public class AddItemEvent : GameEvent
    {
        public int itemCount;
    }
    public class AddHealthEvent : GameEvent
    {
        public int addHeathPoint;
    }
}